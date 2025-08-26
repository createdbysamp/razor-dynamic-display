using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RazorDynamicDisplay.Models;

namespace RazorDynamicDisplay.Controllers;

public class HomeController : Controller
{
    // Controllers/HomeController.cs (inside HomeController class)
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    [HttpGet("products/catalog")] // This action will respond to /welcome
    public IActionResult ProductCatalog()
    {
        return View(); // This will look for ProductCatalog.cshtml
    }

    // pre-existing action methods

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }
}
