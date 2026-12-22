using System.Diagnostics;
using Boutique.Models;
using Boutique.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Boutique.Controllers
{
    public class HomeController : Controller
    {
        // Le champ : la « trousse » où on range le repository
        private readonly IRepository<Produit> _repoProduits;

        // Le constructeur : on demande le repository des produits (injection de dépendances)
        public HomeController(IRepository<Produit> repoProduits)
        {
            _repoProduits = repoProduits;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Page « À propos » : test temporaire de toute la chaîne jusqu'à la base
        public async Task<IActionResult> APropos()
        {
            ViewBag.Message = "Boutique créée par notre binôme";
            ViewBag.NbProduits = await _repoProduits.Query().CountAsync();
            ViewBag.NbRupture = await _repoProduits.Query().CountAsync(p => p.Stock == 0);
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}