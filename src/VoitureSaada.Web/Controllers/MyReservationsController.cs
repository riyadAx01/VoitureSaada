using Microsoft.AspNetCore.Mvc;
using VoitureSaada.Web.Services;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VoitureSaada.Web.Controllers;

public class MyReservationsController : Controller
{
    private readonly DatabaseHelper _dbHelper;

    public MyReservationsController(DatabaseHelper dbHelper)
    {
        _dbHelper = dbHelper ?? throw new ArgumentNullException(nameof(dbHelper));
    }

    public async Task<IActionResult> Index()
    {
        // Check if user is logged in
        var userIdStr = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdStr))
        {
            TempData["Error"] = "Please login to view your reservations";
            return RedirectToAction("Login", "Account");
        }

        int userId = int.Parse(userIdStr);

        // Fetch user's reservations with car details
        string query = @"
            SELECT 
                r.Id as ReservationId,
                r.StartDate,
                r.EndDate,
                r.Status as ReservationStatus,
                r.PdfPath,
                c.Id as CarId,
                c.Brand,
                c.Model,
                c.PricePerDay,
                c.Status as CarStatus,
                c.ImagePath,
                col.Name as CollectionName
            FROM Reservations r
            INNER JOIN Cars c ON r.CarId = c.Id
            LEFT JOIN Collections col ON c.CollectionId = col.Id
            WHERE r.UserId = @userId
            ORDER BY r.StartDate DESC";

        DataTable dt = await _dbHelper.ExecuteQueryAsync(query, new SqlParameter[] { 
            new SqlParameter("@userId", userId) 
        });

        return View(dt);
    }
}
