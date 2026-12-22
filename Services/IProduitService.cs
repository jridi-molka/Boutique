using Boutique.ViewModels;

namespace Boutique.Services;

public interface IProduitService
{
    // --- Administration ---
    Task<List<ProduitAdminViewModel>> ListerAdminAsync();
    Task<ProduitAdminViewModel?> TrouverAdminAsync(int id);
    Task<ProduitFormViewModel?> TrouverPourFormulaireAsync(int id);
    Task CreerAsync(ProduitFormViewModel vm);
    Task<bool> ModifierAsync(ProduitFormViewModel vm);
    Task<bool> SupprimerAsync(int id);

    // --- Catalogue public ---
    Task<CatalogueViewModel> CatalogueAsync(CatalogueFiltre filtre);

    Task<ProduitDetailViewModel?> DetailAsync(int id);
    Task<List<ProduitCarteViewModel>> NouveautesAsync(int nombre);
}