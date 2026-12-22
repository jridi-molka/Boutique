using System.Diagnostics;
using Boutique.Models;
using Boutique.Services;
using Boutique.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProduitService _produits;
        private readonly ICategorieService _categories;

        public HomeController(IProduitService produits, ICategorieService categories)
        {
            _produits = produits;
            _categories = categories;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new AccueilViewModel
            {
                Nouveautes = await _produits.NouveautesAsync(4),
                Categories = await _categories.ListerAsync()
            };
            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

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