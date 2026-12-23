using Boutique.Dtos;
using Boutique.Services;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.Controllers.Api;

/// <summary>
/// Consulter les catégories du catalogue.
/// </summary>
[ApiController]
[Route("api/categories")]
[Produces("application/json")]
public class CategoriesApiController : ControllerBase
{
    private readonly ICatalogueApiService _service;

    public CategoriesApiController(ICatalogueApiService service)
    {
        _service = service;
    }

    /// <summary>
    /// Liste toutes les catégories, avec leur nombre de produits.
    /// </summary>
    /// <response code="200">La liste des catégories.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<CategorieDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Lister()
    {
        return Ok(await _service.ListerCategoriesAsync());
    }

    /// <summary>
    /// Renvoie une catégorie par son identifiant.
    /// </summary>
    /// <response code="200">La catégorie.</response>
    /// <response code="404">Aucune catégorie avec cet identifiant.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategorieDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ParId(int id)
    {
        var categorie = await _service.TrouverCategorieAsync(id);
        return categorie == null ? NotFound() : Ok(categorie);
    }
}