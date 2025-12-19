using Microsoft.AspNetCore.Mvc;
using VoitureSaada.Web.Services;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VoitureSaada.Web.Controllers;

public class DocumentsController : Controller
{
    private readonly DatabaseHelper _dbHelper;

    public DocumentsController(DatabaseHelper dbHelper)
    {
        _dbHelper = dbHelper ?? throw new ArgumentNullException(nameof(dbHelper));
    }

    public async Task<IActionResult> Index()
    {
        // Check if user is logged in
        var userIdStr = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdStr))
        {
            TempData["Error"] = "Please login to view your documents";
            return RedirectToAction("Login", "Account");
        }

        int userId = int.Parse(userIdStr);

        // Fetch user's reservation documents
        string query = @"
            SELECT 
                r.Id as ReservationId,
                r.StartDate,
                r.EndDate,
                r.Status as ReservationStatus,
                r.PdfPath,
                c.Brand,
                c.Model,
                c.ImagePath
            FROM Reservations r
            INNER JOIN Cars c ON r.CarId = c.Id
            WHERE r.UserId = @userId AND r.PdfPath IS NOT NULL
            ORDER BY r.StartDate DESC";

        DataTable dt = await _dbHelper.ExecuteQueryAsync(query, new SqlParameter[] { 
            new SqlParameter("@userId", userId) 
        });

        return View(dt);
    }
}
