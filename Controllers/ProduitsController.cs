using Boutique.Models;
using Boutique.Services;
using Boutique.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Boutique.Controllers;

[Authorize(Roles = "Admin,Vendeur")]
public class ProduitsController : Controller
{
    private readonly IProduitService _produits;
    private readonly ICategorieService _categories;
    private readonly IImageService _images;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProduitsController(IProduitService produits, ICategorieService categories,
                              IImageService images, UserManager<ApplicationUser> userManager)
    {
        _produits = produits;
        _categories = categories;
        _images = images;
        _userManager = userManager;
    }

    // null pour l'admin (il voit tout), l'Id de l'utilisateur pour un vendeur
    private string? VendeurFiltre =>
        User.IsInRole("Admin") ? null : _userManager.GetUserId(User);

    // Prépare la liste déroulante des catégories pour le formulaire
    private async Task ChargerCategoriesAsync(int categorieChoisie = 0)
    {
        var categories = await _categories.ListerAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Nom", categorieChoisie);
    }

    // Vérifie la photo et note l'erreur dans le carnet du formulaire
    private void VerifierImage(ProduitFormViewModel vm)
    {
        if (vm.Image == null)
            return;

        var erreur = _images.Verifier(vm.Image);
        if (erreur != null)
        {
            ModelState.AddModelError(nameof(vm.Image), erreur);
        }
    }

    // ---------- LISTE ----------

    // GET /Produits
    public async Task<IActionResult> Index()
    {
        var produits = await _produits.ListerAdminAsync(VendeurFiltre);
        return View(produits);
    }

    // ---------- CRÉER ----------

    // GET /Produits/Create
    public async Task<IActionResult> Create()
    {
        await ChargerCategoriesAsync();
        return View(new ProduitFormViewModel());
    }

    // POST /Produits/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProduitFormViewModel vm)
    {
        VerifierImage(vm);

        if (!ModelState.IsValid)
        {
            await ChargerCategoriesAsync(vm.CategorieId);
            return View(vm);
        }

        await _produits.CreerAsync(vm, VendeurFiltre);
        TempData["Message"] = $"Le produit « {vm.Nom} » a été ajouté.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- MODIFIER ----------

    // GET /Produits/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var vm = await _produits.TrouverPourFormulaireAsync(id, VendeurFiltre);
        if (vm == null)
        {
            return NotFound();
        }

        await ChargerCategoriesAsync(vm.CategorieId);
        return View(vm);
    }

    // POST /Produits/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProduitFormViewModel vm)
    {
        if (id != vm.Id)
        {
            return BadRequest();
        }

        VerifierImage(vm);

        if (!ModelState.IsValid)
        {
            await ChargerCategoriesAsync(vm.CategorieId);
            return View(vm);
        }

        var ok = await _produits.ModifierAsync(vm, VendeurFiltre);
        if (!ok)
        {
            return NotFound();
        }

        TempData["Message"] = $"Le produit « {vm.Nom} » a été modifié.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- SUPPRIMER ----------

    // GET /Produits/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var vm = await _produits.TrouverAdminAsync(id, VendeurFiltre);
        if (vm == null)
        {
            return NotFound();
        }
        return View(vm);
    }

    // POST /Produits/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ok = await _produits.SupprimerAsync(id, VendeurFiltre);

        if (!ok)
        {
            TempData["Erreur"] = "Impossible de supprimer ce produit : il a déjà été commandé. Mettez plutôt son stock à 0.";
        }
        else
        {
            TempData["Message"] = "Le produit a été supprimé.";
        }

        return RedirectToAction(nameof(Index));
    }
}