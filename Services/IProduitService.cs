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

    // --- Catalogue public : on ajoutera les méthodes dans la partie 2 ---
}