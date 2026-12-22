using Boutique.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers;

[Authorize(Roles = "Admin")]   // réservé à l'admin
public class AdminController : Controller
{
    private readonly IUtilisateurService _service;

    public AdminController(IUtilisateurService service) => _service = service;

    public async Task<IActionResult> Utilisateurs()
        => View(await _service.ListerAsync());
}