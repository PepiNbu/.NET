using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PFT.Models;

namespace PFT.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");

        return RedirectToAction("Login", "Account");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }

    // Handles 404 — invoked by UseStatusCodePagesWithReExecute
    public new IActionResult NotFound()
    {
        Response.StatusCode = 404;
        return View();
    }
}
