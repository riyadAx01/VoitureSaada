using Microsoft.AspNetCore.Mvc;
using VoitureSaada.Web.Models;
using VoitureSaada.Web.Services;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VoitureSaada.Web.Controllers;

public class AccountController : Controller
{
    private readonly DatabaseHelper _dbHelper;
    private readonly PasswordHasher _passwordHasher;
    private readonly ILogger<AccountController> _logger;

    public AccountController(DatabaseHelper dbHelper, PasswordHasher passwordHasher, ILogger<AccountController> logger)
    {
        _dbHelper = dbHelper ?? throw new ArgumentNullException(nameof(dbHelper));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        try
        {
            // Fetch user from database
            string query = "SELECT * FROM Users WHERE Username = @u"; 
            var paramsList = new SqlParameter[] {
                new SqlParameter("@u", username)
            };

            DataTable dt = await _dbHelper.ExecuteQueryAsync(query, paramsList);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                string storedHash = (row["PasswordHash"].ToString() ?? "").Trim();
                bool isValidPassword = false;

                // Check if it's an old plaintext password or new hashed password
                if (_passwordHasher.IsPlaintextPassword(storedHash))
                {
                    // Legacy plaintext comparison
                    isValidPassword = (storedHash == password);

                    // If valid, upgrade to hashed password
                    if (isValidPassword)
                    {
                        string newHash = _passwordHasher.HashPassword(password);
                        string updateQuery = "UPDATE Users SET PasswordHash = @hash WHERE Id = @id";
                        await _dbHelper.ExecuteNonQueryAsync(updateQuery, new SqlParameter[] {
                            new SqlParameter("@hash", newHash),
                            new SqlParameter("@id", row["Id"])
                        });
                        _logger.LogInformation("Upgraded password to hashed format for user {Username}", username);
                    }
                }
                else
                {
                    // New hashed password verification
                    isValidPassword = _passwordHasher.VerifyPassword(password, storedHash);
                }

                if (isValidPassword)
                {
                    HttpContext.Session.SetString("UserId", row["Id"].ToString() ?? "");
                    HttpContext.Session.SetString("Username", row["Username"].ToString() ?? "");
                    HttpContext.Session.SetString("Role", row["Role"].ToString() ?? "");

                    _logger.LogInformation("User {Username} logged in successfully", username);
                    return RedirectToAction("Index", "Home");
                }
            }

            _logger.LogWarning("Failed login attempt for username: {Username}", username);
            ViewBag.Error = "Invalid username or password";
            return View();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for username: {Username}", username);
            ViewBag.Error = "An error occurred during login. Please try again.";
            return View();
        }
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(string username, string email, string password)
    {
        try
        {
            // 1. Check if user exists
            string checkQuery = "SELECT Count(*) FROM Users WHERE Username = @u";
            var count = await _dbHelper.ExecuteScalarAsync(checkQuery, new SqlParameter[] { new SqlParameter("@u", username) });
            
            if (Convert.ToInt32(count) > 0)
            {
                ViewBag.Error = "User already exists";
                return View();
            }

            // 2. Hash the password
            string hashedPassword = _passwordHasher.HashPassword(password);

            // 3. Register with hashed password
            string insertQuery = "INSERT INTO Users (Username, Email, PasswordHash, Role, CreatedAt) VALUES (@u, @e, @p, 'Client', GETDATE())";
            await _dbHelper.ExecuteNonQueryAsync(insertQuery, new SqlParameter[] {
                new SqlParameter("@u", username),
                new SqlParameter("@e", email),
                new SqlParameter("@p", hashedPassword)
            });

            _logger.LogInformation("New user registered: {Username}", username);
            return RedirectToAction("Login");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration for username: {Username}", username);
            ViewBag.Error = "An error occurred during registration. Please try again.";
            return View();
        }
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
