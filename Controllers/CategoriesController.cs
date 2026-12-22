using Boutique.Services;
using Boutique.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers;

public class CategoriesController : Controller
{
    private readonly ICategorieService _service;

    public CategoriesController(ICategorieService service)
    {
        _service = service;
    }

    // GET /Categories
    public async Task<IActionResult> Index()
    {
        var categories = await _service.ListerAsync();
        return View(categories);
    }

    // GET /Categories/Create : afficher le formulaire vide
    public IActionResult Create()
    {
        return View(new CategorieViewModel());
    }

    // POST /Categories/Create : recevoir le formulaire rempli
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategorieViewModel vm)
    {
        // Règle métier : nom unique
        if (await _service.NomExisteAsync(vm.Nom))
        {
            ModelState.AddModelError(nameof(vm.Nom), "Une catégorie porte déjà ce nom.");
        }

        // Une erreur ? On renvoie le formulaire avec ce que l'admin a tapé
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        await _service.CreerAsync(vm);
        TempData["Message"] = $"La catégorie « {vm.Nom} » a été ajoutée.";
        return RedirectToAction(nameof(Index));
    }
}