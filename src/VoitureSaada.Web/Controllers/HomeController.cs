using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VoitureSaada.Web.Models;
using VoitureSaada.Web.Services;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VoitureSaada.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly DatabaseHelper _dbHelper;

    public HomeController(ILogger<HomeController> logger, DatabaseHelper dbHelper)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _dbHelper = dbHelper ?? throw new ArgumentNullException(nameof(dbHelper));
    }

    public async Task<IActionResult> Index(string? collection = null, string? search = null)
    {
        // Enforce Login
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserId")))
        {
            return RedirectToAction("Login", "Account");
        }

        string query = "SELECT c.*, col.Name as CollectionName FROM Cars c LEFT JOIN Collections col ON c.CollectionId = col.Id WHERE 1=1";
        var paramsList = new List<SqlParameter>();

        // Apply collection filter
        if (!string.IsNullOrEmpty(collection))
        {
            query += " AND col.Name = @coll";
            paramsList.Add(new SqlParameter("@coll", collection));
        }

        // Apply search filter (brand or model)
        if (!string.IsNullOrEmpty(search))
        {
            query += " AND (c.Brand LIKE @search OR c.Model LIKE @search)";
            paramsList.Add(new SqlParameter("@search", $"%{search}%"));
        }

        DataTable dt = await _dbHelper.ExecuteQueryAsync(query, paramsList.ToArray());
        var cars = new List<Car>();

        foreach (DataRow row in dt.Rows)
        {
            cars.Add(new Car
            {
                Id = Convert.ToInt32(row["Id"]),
                Brand = row["Brand"].ToString(),
                Model = row["Model"].ToString(),
                PricePerDay = Convert.ToDecimal(row["PricePerDay"]),
                Status = row["Status"].ToString(),
                ImagePath = row["ImagePath"].ToString(),
                CollectionName = row["CollectionName"].ToString()
            });
        }

        ViewBag.Search = search;
        return View(cars);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
