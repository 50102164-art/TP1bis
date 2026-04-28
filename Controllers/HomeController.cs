using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TP1bis.Models;

namespace TP1bis.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        Complejo complejo = new Complejo();
        ViewBag.complejo = complejo.GetCabañas();
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult infoCabaña(int id)
    {
        Complejo complejo = new Complejo();
        ViewBag.cabaña = complejo.GetCabaña(id);
        ViewBag.id = id;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
