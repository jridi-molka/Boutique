using Boutique.Services;
using Boutique.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers;

[Authorize(Roles = "Admin")]
public class TableauDeBordController : Controller
{
    private readonly IStatistiquesVentesService _ventes;
    private readonly IStatistiquesClientsService _clients;

    public TableauDeBordController(IStatistiquesVentesService ventes,
                                   IStatistiquesClientsService clients)
    {
        _ventes = ventes;
        _clients = clients;
    }

    // GET /TableauDeBord
    public async Task<IActionResult> Index()
    {
        var vm = new TableauDeBordViewModel
        {
            Ventes = await _ventes.CalculerAsync(6),
            Clients = await _clients.CalculerAsync()
        };

        return View(vm);
    }
}