using Boutique.Services;
using Boutique.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers;

[Authorize(Roles = "Admin")]
public class TableauDeBordController : Controller
{
    private readonly IStatistiquesVentesService _ventes;

    public TableauDeBordController(IStatistiquesVentesService ventes)
    {
        _ventes = ventes;
    }

    // GET /TableauDeBord
    public async Task<IActionResult> Index()
    {
        var vm = new TableauDeBordViewModel
        {
            Ventes = await _ventes.CalculerAsync(6)
            // Partie B : Clients = await _clients.CalculerAsync()
        };

        return View(vm);
    }
}