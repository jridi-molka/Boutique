using Boutique.Services;
using Boutique.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers;

[Authorize(Roles = "Admin")]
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

    // GET /Categories/Edit/3 : afficher le formulaire pré-rempli
    public async Task<IActionResult> Edit(int id)
    {
        var vm = await _service.TrouverAsync(id);
        if (vm == null)
        {
            return NotFound();
        }
        return View(vm);
    }

    // POST /Categories/Edit/3 : enregistrer les modifications
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategorieViewModel vm)
    {
        // Sécurité : l'Id de l'adresse doit être celui du formulaire
        if (id != vm.Id)
        {
            return BadRequest();
        }

        // Nom unique, en ignorant la catégorie qu'on est en train de modifier
        if (await _service.NomExisteAsync(vm.Nom, vm.Id))
        {
            ModelState.AddModelError(nameof(vm.Nom), "Une catégorie porte déjà ce nom.");
        }

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var ok = await _service.ModifierAsync(vm);
        if (!ok)
        {
            return NotFound();
        }

        TempData["Message"] = $"La catégorie « {vm.Nom} » a été modifiée.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Categories/Delete/3 : page de confirmation
    public async Task<IActionResult> Delete(int id)
    {
        var vm = await _service.TrouverAsync(id);
        if (vm == null)
        {
            return NotFound();
        }
        return View(vm);
    }

    // POST /Categories/Delete/3 : suppression réelle
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ok = await _service.SupprimerAsync(id);

        if (!ok)
        {
            TempData["Erreur"] = "Impossible de supprimer cette catégorie : elle contient encore des produits.";
        }
        else
        {
            TempData["Message"] = "La catégorie a été supprimée.";
        }

        return RedirectToAction(nameof(Index));
    }
}