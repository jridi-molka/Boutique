using Boutique.ViewModels;

namespace Boutique.Services;

public interface ICategorieService
{
    Task<List<CategorieViewModel>> ListerAsync();
    Task<CategorieViewModel?> TrouverAsync(int id);
    Task<bool> NomExisteAsync(string nom, int idAIgnorer = 0);
    Task CreerAsync(CategorieViewModel vm);
    Task<bool> ModifierAsync(CategorieViewModel vm);
    Task<bool> SupprimerAsync(int id);
}