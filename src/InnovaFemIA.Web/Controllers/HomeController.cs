using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using InnovaFemIA.Web.Models;

namespace InnovaFemIA.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        var pathBase = InnovaFemIA.Web.Features.Admin.Controllers.AdminController.ResolvePathBase(HttpContext);
        var target = string.IsNullOrEmpty(pathBase) ? "/biocomercio" : $"{pathBase}/biocomercio";
        return Redirect(target);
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
