using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Checkpoint_IX___C_lculo_de_IMC___Server_Side_com_ASP_NET_MVC.Models;

namespace Checkpoint_IX___C_lculo_de_IMC___Server_Side_com_ASP_NET_MVC.Controllers;

public class HomeController : Controller
{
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
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
