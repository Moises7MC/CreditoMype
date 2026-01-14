using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VIT.CREDITOMYPE.PAGOS.Models;

namespace VIT.CREDITOMYPE.PAGOS.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("DetalleOportunidad/{id}")]
    public IActionResult DetalleOportunidad(int id)
    {
        //desencriptar el id enviado
        //consulta el id en el crm
        //retona la data
        return View();
    }

    [HttpGet("DetalleCuota/{id}")]
    public IActionResult DetalleCuota(int id)
    {
        //desencriptar el id enviado
        //consulta el id en el crm
        //retona la data
        return View();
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
