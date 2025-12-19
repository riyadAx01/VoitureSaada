using Microsoft.AspNetCore.Mvc;
using VoitureSaada.Web.Models;
using VoitureSaada.Web.Services;
using System.Data;
using Microsoft.Data.SqlClient;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.IO.Image;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
using QRCoder;
using System.IO;

namespace VoitureSaada.Web.Controllers;

public class ReservationController : Controller
{
    private readonly DatabaseHelper _dbHelper;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<ReservationController> _logger;
    private readonly PasswordHasher _passwordHasher;

    public ReservationController(DatabaseHelper dbHelper, IWebHostEnvironment env, ILogger<ReservationController> logger, PasswordHasher passwordHasher)
    {
        _dbHelper = dbHelper ?? throw new ArgumentNullException(nameof(dbHelper));
        _env = env ?? throw new ArgumentNullException(nameof(env));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
    }

    public async Task<IActionResult> Details(int id)
    {
        string query = "SELECT c.*, col.Name as CollectionName FROM Cars c LEFT JOIN Collections col ON c.CollectionId = col.Id WHERE c.Id = @id";
        DataTable dt = await _dbHelper.ExecuteQueryAsync(query, new SqlParameter[] { new SqlParameter("@id", id) });
        
        if(dt.Rows.Count == 0) return NotFound();

        DataRow row = dt.Rows[0];
        var car = new Car 
        {
            Id = Convert.ToInt32(row["Id"]),
            Brand = row["Brand"].ToString() ?? "",
            Model = row["Model"].ToString() ?? "",
            PricePerDay = Convert.ToDecimal(row["PricePerDay"]),
            Status = row["Status"].ToString() ?? "",
            ImagePath = row["ImagePath"].ToString() ?? "",
            CollectionName = row["CollectionName"].ToString() ?? ""
        };

        return View(car);
    }

    [HttpPost]
    public async Task<IActionResult> Confirm(int carId, string password)
    {
        try
        {
            // 1. Validate User Session
            var userIdStr = HttpContext.Session.GetString("UserId");
            var username = HttpContext.Session.GetString("Username");
            
            if (string.IsNullOrEmpty(userIdStr) || string.IsNullOrEmpty(username))
            {
                TempData["Error"] = "Please login to make a reservation";
                return RedirectToAction("Login", "Account");
            }

            int userId = int.Parse(userIdStr);

            // 2. Password Verification - verify against logged-in user's actual password
            if (string.IsNullOrEmpty(password))
            {
                TempData["Error"] = "Password is required to confirm reservation";
                return RedirectToAction("Details", new { id = carId });
            }

            // Fetch the stored hash and verify using PasswordHasher
            string passwordQuery = "SELECT PasswordHash FROM Users WHERE Id = @userId";
            var storedHashResult = await _dbHelper.ExecuteScalarAsync(passwordQuery, new SqlParameter[] { 
                new SqlParameter("@userId", userId) 
            });
            
            bool isValidPassword = false;
            if (storedHashResult != null && storedHashResult != DBNull.Value)
            {
                string storedHash = storedHashResult.ToString()!.Trim();
                
                // Check if it's plaintext or hashed password
                if (_passwordHasher.IsPlaintextPassword(storedHash))
                {
                    isValidPassword = (storedHash == password);
                }
                else
                {
                    isValidPassword = _passwordHasher.VerifyPassword(password, storedHash);
                }
            }
            
            if (!isValidPassword)
            {
                TempData["Error"] = "Invalid password. Please try again.";
                return RedirectToAction("Details", new { id = carId });
            }

            // 3. Get Car Details
            string carQuery = "SELECT c.*, col.Name as CollectionName FROM Cars c LEFT JOIN Collections col ON c.CollectionId = col.Id WHERE c.Id = @carId";
            DataTable carDt = await _dbHelper.ExecuteQueryAsync(carQuery, new SqlParameter[] { new SqlParameter("@carId", carId) });
            
            if (carDt.Rows.Count == 0)
            {
                TempData["Error"] = "Car not found";
                return RedirectToAction("Index", "Home");
            }

            DataRow carRow = carDt.Rows[0];
            string carStatus = carRow["Status"].ToString() ?? "";
            string carBrand = carRow["Brand"].ToString() ?? "";
            string carModel = carRow["Model"].ToString() ?? "";
            decimal carPrice = Convert.ToDecimal(carRow["PricePerDay"]);

            if (carStatus != "Available")
            {
                TempData["Error"] = "This car is no longer available for reservation";
                return RedirectToAction("Index", "Home");
            }

            // 4. Generate QR Code and Verification Link (Dynamic URL)
            string verificationId = Guid.NewGuid().ToString();
            string baseUrl = $"{Request.Scheme}://{Request.Host}";
            string verificationLink = $"{baseUrl}/verify?id={verificationId}";
            byte[] qrCodeBytes = GenerateQRCode(verificationLink);

            // 5. Generate PDF
            string fileName = $"Reservation_{userId}_{carId}_{DateTime.Now.Ticks}.pdf";
            string documentsFolder = Path.Combine(_env.WebRootPath, "documents");
            Directory.CreateDirectory(documentsFolder);
            string pdfPath = Path.Combine(documentsFolder, fileName);
            string relativePdfPath = $"/documents/{fileName}";

            GeneratePdf(pdfPath, carId, carBrand, carModel, carPrice, username, verificationLink, qrCodeBytes);

            // 6. Execute Reservation and Car Update in Transaction
            await _dbHelper.ExecuteTransactionAsync(async (conn, transaction) =>
            {
                // Insert Reservation
                string insertReservationQuery = @"
                    INSERT INTO Reservations (UserId, CarId, StartDate, EndDate, Status, PdfPath) 
                    VALUES (@userId, @carId, @startDate, @endDate, 'Verified', @pdfPath)";
                
                using (SqlCommand cmd = new SqlCommand(insertReservationQuery, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@carId", carId);
                    cmd.Parameters.AddWithValue("@startDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@endDate", DateTime.Now.AddDays(7));
                    cmd.Parameters.AddWithValue("@pdfPath", relativePdfPath);
                    await cmd.ExecuteNonQueryAsync();
                }

                // Update Car Status
                string updateCarQuery = "UPDATE Cars SET Status = 'Rented' WHERE Id = @carId";
                using (SqlCommand cmd = new SqlCommand(updateCarQuery, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@carId", carId);
                    await cmd.ExecuteNonQueryAsync();
                }
            });

            _logger.LogInformation("Reservation created successfully for user {UserId}, car {CarId}", userId, carId);

            // 8. Return Success View
            ViewBag.PdfUrl = relativePdfPath;
            ViewBag.Username = username;
            ViewBag.CarBrand = carBrand;
            ViewBag.CarModel = carModel;
            ViewBag.CarPrice = carPrice;
            ViewBag.CarId = carId;
            return View("Confirmed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating reservation for car {CarId}", carId);
            TempData["Error"] = "An error occurred while processing your reservation. Please try again.";
            return RedirectToAction("Details", new { id = carId });
        }
    }

    private byte[] GenerateQRCode(string text)
    {
        using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
        {
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
            PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);
            return qrCode.GetGraphic(20);
        }
    }

    private void GeneratePdf(string dest, int carId, string carBrand, string carModel, decimal carPrice, string username, string link, byte[] qrBytes)
    {
        using (PdfWriter writer = new PdfWriter(dest))
        {
            using (PdfDocument pdf = new PdfDocument(writer))
            {
                Document document = new Document(pdf);
                
                // Add title with bold font
                PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
                PdfFont regularFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

                Paragraph title = new Paragraph("VoitureSaada Reservation Confirmation")
                    .SetFont(boldFont)
                    .SetFontSize(20)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(20);
                document.Add(title);

                // Add reservation details
                document.Add(new Paragraph($"Customer: {username}").SetFont(regularFont).SetFontSize(12));
                document.Add(new Paragraph($"Vehicle: {carBrand} {carModel}").SetFont(regularFont).SetFontSize(12));
                document.Add(new Paragraph($"Car ID: {carId}").SetFont(regularFont).SetFontSize(12));
                document.Add(new Paragraph($"Price: {carPrice} DH/day").SetFont(regularFont).SetFontSize(12));
                document.Add(new Paragraph($"Reservation Date: {DateTime.Now:yyyy-MM-dd HH:mm}").SetFont(regularFont).SetFontSize(12));
                document.Add(new Paragraph("Status: Verified & Confirmed").SetFont(boldFont).SetFontSize(12).SetFontColor(iText.Kernel.Colors.ColorConstants.GREEN));
                
                // Add spacing
                document.Add(new Paragraph("\n"));
                
                // Add QR code section
                document.Add(new Paragraph("Scan QR Code for Verification:").SetFont(boldFont).SetFontSize(14).SetMarginBottom(10));
                
                // Add QR code image
                ImageData imageData = ImageDataFactory.Create(qrBytes);
                Image qrImage = new Image(imageData).ScaleAbsolute(150, 150).SetHorizontalAlignment(HorizontalAlignment.LEFT);
                document.Add(qrImage);
                
                // Add verification link
                document.Add(new Paragraph($"\nVerification Link: {link}").SetFont(regularFont).SetFontSize(8).SetMarginTop(10));
                
                // Add footer
                document.Add(new Paragraph("\nThank you for choosing VoitureSaada!").SetFont(boldFont).SetFontSize(12).SetTextAlignment(TextAlignment.CENTER).SetMarginTop(20));
                
                document.Close();
            }
        }
    }
}
