using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TestimonialApp.Models;

namespace TestimonialApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        // Signed-in users go straight to their dashboard (this is also where Identity lands after register/login).
        if (User.Identity?.IsAuthenticated == true) return Redirect("/dashboard");
        return View();
    }

    [Route("status/{code:int}")]
    public IActionResult Status(int code)
    {
        ViewData["Code"] = code;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
