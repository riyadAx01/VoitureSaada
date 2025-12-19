using Microsoft.AspNetCore.Mvc;
using VoitureSaada.Web.Models;
using VoitureSaada.Web.Services;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VoitureSaada.Web.Controllers;

public class CollectionsController : Controller
{
    private readonly DatabaseHelper _dbHelper;

    public CollectionsController(DatabaseHelper dbHelper)
    {
        _dbHelper = dbHelper ?? throw new ArgumentNullException(nameof(dbHelper));
    }

    public async Task<IActionResult> Index()
    {
        string query = "SELECT * FROM Collections";
        DataTable dt = await _dbHelper.ExecuteQueryAsync(query);
        
        var collections = new List<Collection>();
        foreach(DataRow row in dt.Rows)
        {
            collections.Add(new Collection
            {
                Id = Convert.ToInt32(row["Id"]),
                Name = row["Name"].ToString() ?? string.Empty,
                Description = row["Description"].ToString() ?? string.Empty
            });
        }
        return View(collections);
    }
}
