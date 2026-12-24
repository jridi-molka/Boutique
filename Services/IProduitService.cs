using Boutique.ViewModels;

namespace Boutique.Services;

public interface IProduitService
{
    // --- Administration ---
    // vendeurId = null → l'admin voit tout ; sinon → seulement les produits de ce vendeur
    Task<List<ProduitAdminViewModel>> ListerAdminAsync(string? vendeurId);
    Task<ProduitAdminViewModel?> TrouverAdminAsync(int id, string? vendeurId);
    Task<ProduitFormViewModel?> TrouverPourFormulaireAsync(int id, string? vendeurId);
    Task CreerAsync(ProduitFormViewModel vm, string? vendeurId);
    Task<bool> ModifierAsync(ProduitFormViewModel vm, string? vendeurId);
    Task<bool> SupprimerAsync(int id, string? vendeurId);

    // --- Catalogue public ---
    Task<CatalogueViewModel> CatalogueAsync(CatalogueFiltre filtre);

    Task<ProduitDetailViewModel?> DetailAsync(int id);
    Task<List<ProduitCarteViewModel>> NouveautesAsync(int nombre);
}