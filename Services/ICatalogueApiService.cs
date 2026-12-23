using Boutique.Dtos;
using Boutique.ViewModels;

namespace Boutique.Services;

public interface ICatalogueApiService
{
    // Produits
    Task<PageDto<ProduitDto>> ListerProduitsAsync(CatalogueFiltre filtre, int parPage);
    Task<ProduitDto?> TrouverProduitAsync(int id);
    Task<ProduitDto> CreerProduitAsync(ProduitEcritureDto dto);
    Task<bool> ModifierProduitAsync(int id, ProduitEcritureDto dto);
    Task<ResultatSuppression> SupprimerProduitAsync(int id);

    // Catégories
    Task<List<CategorieDto>> ListerCategoriesAsync();
    Task<CategorieDto?> TrouverCategorieAsync(int id);
    Task<bool> CategorieExisteAsync(int id);
}