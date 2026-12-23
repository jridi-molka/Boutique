using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers.Api;

/// <summary>
/// Vérifier que l'API du Petit Souk répond.
/// </summary>
[ApiController]
[Route("api/etat")]
public class EtatController : ControllerBase
{
    /// <summary>
    /// Indique si l'API fonctionne, avec l'heure du serveur.
    /// </summary>
    /// <response code="200">L'API fonctionne.</response>
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            boutique = "Le Petit Souk",
            statut = "ouverte",
            heureServeur = DateTime.Now
        });
    }
}