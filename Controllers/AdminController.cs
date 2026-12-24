using Boutique.Models;
using Boutique.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers;

[Authorize(Roles = "Admin")]   // réservé à l'admin
public class AdminController : Controller
{
    private readonly IUtilisateurService _service;
    private readonly ICommandeService _commandes;

    public AdminController(IUtilisateurService service, ICommandeService commandes)
    {
        _service = service;
        _commandes = commandes;
    }

    public async Task<IActionResult> Utilisateurs()
        => View(await _service.ListerAsync());

    public async Task<IActionResult> Commandes()
        => View(await _commandes.ToutesAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangerStatut(int id, StatutCommande statut)
    {
        await _commandes.ChangerStatutAsync(id, statut);
        return RedirectToAction(nameof(Commandes));
    }
    public async Task<IActionResult> StatistiquesClients(
    [FromServices] IStatistiquesClientsService stats)
    => View(await stats.CalculerAsync());
}