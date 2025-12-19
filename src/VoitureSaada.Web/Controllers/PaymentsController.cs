using Microsoft.AspNetCore.Mvc;

namespace VoitureSaada.Web.Controllers;

public class PaymentsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
