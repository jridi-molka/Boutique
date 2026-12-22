using Boutique.Models;
using Boutique.Repositories;
using Boutique.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Boutique.Services;

public class CategorieService : ICategorieService
{
    private readonly IRepository<Categorie> _repo;

    public CategorieService(IRepository<Categorie> repo)
    {
        _repo = repo;
    }

    public async Task<List<CategorieViewModel>> ListerAsync()
    {
        return await _repo.Query()
            .OrderBy(c => c.Nom)
            .Select(c => new CategorieViewModel
            {
                Id = c.Id,
                Nom = c.Nom,
                Description = c.Description,
                NbProduits = c.Produits.Count
            })
            .ToListAsync();
    }

    public async Task<CategorieViewModel?> TrouverAsync(int id)
    {
        return await _repo.Query()
            .Where(c => c.Id == id)
            .Select(c => new CategorieViewModel
            {
                Id = c.Id,
                Nom = c.Nom,
                Description = c.Description,
                NbProduits = c.Produits.Count
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> NomExisteAsync(string nom, int idAIgnorer = 0)
    {
        return await _repo.Query()
            .AnyAsync(c => c.Nom == nom && c.Id != idAIgnorer);
    }

    public async Task CreerAsync(CategorieViewModel vm)
    {
        var categorie = new Categorie
        {
            Nom = vm.Nom,
            Description = vm.Description
        };

        await _repo.AddAsync(categorie);
        await _repo.SaveAsync();
    }

    public async Task<bool> ModifierAsync(CategorieViewModel vm)
    {
        var categorie = await _repo.GetByIdAsync(vm.Id);
        if (categorie == null)
            return false;

        categorie.Nom = vm.Nom;
        categorie.Description = vm.Description;

        _repo.Update(categorie);
        await _repo.SaveAsync();
        return true;
    }

    public async Task<bool> SupprimerAsync(int id)
    {
        var categorie = await _repo.Query()
            .Include(c => c.Produits)
            .FirstOrDefaultAsync(c => c.Id == id);

        // RÈGLE : introuvable, ou contient encore des produits → on refuse
        if (categorie == null || categorie.Produits.Any())
            return false;

        _repo.Delete(categorie);
        await _repo.SaveAsync();
        return true;
    }
}