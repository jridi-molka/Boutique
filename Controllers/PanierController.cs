using Boutique.Models;
using Boutique.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers;

[Authorize(Roles = "Client")]
public class PanierController : Controller
{
    private readonly IPanierService _panier;
    private readonly UserManager<ApplicationUser> _userManager;

    public PanierController(IPanierService panier, UserManager<ApplicationUser> userManager)
    {
        _panier = panier;
        _userManager = userManager;
    }

    // L'Id du client connecté
    private string ClientId => _userManager.GetUserId(User)!;

    public async Task<IActionResult> Index()
        => View(await _panier.ObtenirAsync(ClientId));
    // Retour après connexion : on affiche simplement le panier
    [HttpGet]
    public IActionResult Ajouter() => RedirectToAction(nameof(Index));
    [HttpPost, ValidateAntiForgeryToken]

    public async Task<IActionResult> Ajouter(int produitId)
    {
        var ok = await _panier.AjouterAsync(ClientId, produitId);
        TempData["Message"] = ok ? "Produit ajouté au panier." : "Stock insuffisant.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Modifier(int produitId, int quantite)
    {
        if (!await _panier.ModifierQuantiteAsync(ClientId, produitId, quantite))
            TempData["Message"] = "Stock insuffisant.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Retirer(int produitId)
    {
        await _panier.RetirerAsync(ClientId, produitId);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Vider()
    {
        await _panier.ViderAsync(ClientId);
        return RedirectToAction(nameof(Index));
    }
}