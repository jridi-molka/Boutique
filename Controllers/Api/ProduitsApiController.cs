using Boutique.Dtos;
using Boutique.Services;
using Boutique.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace Boutique.Controllers.Api;

/// <summary>
/// Consulter et gérer les produits du catalogue.
/// </summary>
[ApiController]
[Route("api/produits")]
[Produces("application/json")]
public class ProduitsApiController : ControllerBase
{
    private readonly ICatalogueApiService _service;

    public ProduitsApiController(ICatalogueApiService service)
    {
        _service = service;
    }

    // ---------- GET /api/produits ----------

    /// <summary>
    /// Liste les produits, avec filtres, tri et pagination.
    /// </summary>
    /// <param name="filtre">CategorieId, Recherche, PrixMin, PrixMax, Tri (recent, prix-asc, prix-desc, nom), Page.</param>
    /// <param name="parPage">Nombre de produits par page (entre 1 et 50, 12 par défaut).</param>
    /// <response code="200">La page de produits demandée.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PageDto<ProduitDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Lister([FromQuery] CatalogueFiltre filtre, [FromQuery] int parPage = 12)
    {
        parPage = Math.Clamp(parPage, 1, 50);
        var page = await _service.ListerProduitsAsync(filtre, parPage);
        return Ok(page);
    }

    // ---------- GET /api/produits/5 ----------

    /// <summary>
    /// Renvoie un produit par son identifiant.
    /// </summary>
    /// <response code="200">Le produit.</response>
    /// <response code="404">Aucun produit avec cet identifiant.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProduitDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ParId(int id)
    {
        var produit = await _service.TrouverProduitAsync(id);
        if (produit == null)
        {
            return NotFound();
        }
        return Ok(produit);
    }

    // ---------- POST /api/produits ----------

    /// <summary>
    /// Crée un nouveau produit.
    /// </summary>
    /// <response code="201">Le produit a été créé. Son adresse est dans l'en-tête Location.</response>
    /// <response code="400">Les données envoyées sont invalides.</response>
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(ProduitDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Creer([FromBody] ProduitEcritureDto dto)
    {
        if (!await _service.CategorieExisteAsync(dto.CategorieId))
        {
            ModelState.AddModelError(nameof(dto.CategorieId), "Cette catégorie n'existe pas.");
            return ValidationProblem(ModelState);
        }

        var produit = await _service.CreerProduitAsync(dto);
        return CreatedAtAction(nameof(ParId), new { id = produit.Id }, produit);
    }

    // ---------- PUT /api/produits/5 ----------

    /// <summary>
    /// Modifie un produit existant (toutes ses informations, sauf la photo).
    /// </summary>
    /// <response code="204">Le produit a été modifié.</response>
    /// <response code="400">Les données envoyées sont invalides.</response>
    /// <response code="404">Aucun produit avec cet identifiant.</response>
    /// <response code="401">Jeton absent ou invalide : connectez-vous avec POST /api/auth/login.</response>
    /// <response code="403">Le jeton est valide, mais il n'appartient pas à un administrateur.</response>
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Modifier(int id, [FromBody] ProduitEcritureDto dto)
    {
        if (!await _service.CategorieExisteAsync(dto.CategorieId))
        {
            ModelState.AddModelError(nameof(dto.CategorieId), "Cette catégorie n'existe pas.");
            return ValidationProblem(ModelState);
        }

        var ok = await _service.ModifierProduitAsync(id, dto);
        if (!ok)
        {
            return NotFound();
        }
        return NoContent();
    }

    // ---------- DELETE /api/produits/5 ----------

    /// <summary>
    /// Supprime un produit (impossible s'il a déjà été commandé).
    /// </summary>
    /// <response code="204">Le produit a été supprimé.</response>
    /// <response code="404">Aucun produit avec cet identifiant.</response>
    /// <response code="409">Le produit a déjà été commandé : mettez plutôt son stock à 0.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Supprimer(int id)
    {
        var resultat = await _service.SupprimerProduitAsync(id);

        return resultat switch
        {
            ResultatSuppression.Supprime => NoContent(),
            ResultatSuppression.Introuvable => NotFound(),
            _ => Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Produit déjà commandé",
                    detail: "Ce produit apparaît dans des commandes. Mettez plutôt son stock à 0.")
        };
    }
}