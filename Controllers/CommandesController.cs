using Boutique.Models;
using Boutique.Services;
using Boutique.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers;

[Authorize(Roles = "Client")]
public class CommandesController : Controller
{
    private readonly ICommandeService _commandes;
    private readonly UserManager<ApplicationUser> _userManager;

    public CommandesController(ICommandeService commandes, UserManager<ApplicationUser> userManager)
    {
        _commandes = commandes;
        _userManager = userManager;
    }

    private string ClientId => _userManager.GetUserId(User)!;

    [HttpGet]
    public async Task<IActionResult> Passer()
    {
        var user = await _userManager.GetUserAsync(User);
        return View(new PasserCommandeViewModel { Adresse = user?.Adresse ?? "" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Passer(PasserCommandeViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var (id, erreur) = await _commandes.PasserCommandeAsync(ClientId, model.Adresse);
        if (erreur != null)
        {
            TempData["Message"] = erreur;
            return RedirectToAction("Index", "Panier");
        }

        TempData["Message"] = $"Merci ! Votre commande n° {id} est enregistrée.";
        return RedirectToAction(nameof(MesCommandes));
    }

    public async Task<IActionResult> MesCommandes()
        => View(await _commandes.MesCommandesAsync(ClientId));
}