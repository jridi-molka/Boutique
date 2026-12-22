using System.Diagnostics;
using Boutique.Models;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers
{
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

        // Page « À propos »
        public IActionResult APropos()
        {
            ViewBag.Message = "Boutique créée par notre binôme";
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}