using Boutique.Services;
using Boutique.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers;

public class CatalogueController : Controller
{
    private readonly IProduitService _produits;
    private readonly ICategorieService _categories;

    public CatalogueController(IProduitService produits, ICategorieService categories)
    {
        _produits = produits;
        _categories = categories;
    }

    // GET /Catalogue?CategorieId=2&PrixMax=50&Tri=prix-asc&Page=2
    public async Task<IActionResult> Index([FromQuery] CatalogueFiltre filtre)
    {
        var vm = await _produits.CatalogueAsync(filtre);
        vm.Categories = await _categories.ListerAsync();
        return View(vm);
    }
    // GET /Catalogue/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var vm = await _produits.DetailAsync(id);
        if (vm == null)
        {
            return NotFound();
        }
        return View(vm);
    }
}
