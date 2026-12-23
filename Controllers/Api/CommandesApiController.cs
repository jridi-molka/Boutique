using System.Security.Claims;
using Boutique.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers.Api;

[ApiController]
[Route("api/commandes")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Client")]
public class CommandesApiController : ControllerBase
{
    private readonly ICommandeApiService _service;

    public CommandesApiController(ICommandeApiService service) => _service = service;

    /// <summary>Les commandes du client connecté.</summary>
    [HttpGet("mes-commandes")]
    public async Task<IActionResult> MesCommandes()
        => Ok(await _service.MesCommandesAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
}