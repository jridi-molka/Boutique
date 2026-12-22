using Boutique.Models;
using Boutique.Repositories;
using Boutique.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Boutique.Services;

public class ProduitService : IProduitService
{
    private readonly IRepository<Produit> _repo;
    private readonly IImageService _images;

    public ProduitService(IRepository<Produit> repo, IImageService images)
    {
        _repo = repo;
        _images = images;
    }

    // ---------- LIRE ----------

    public async Task<List<ProduitAdminViewModel>> ListerAdminAsync()
    {
        return await _repo.Query()
            .OrderByDescending(p => p.DateAjout)
            .Select(p => new ProduitAdminViewModel
            {
                Id = p.Id,
                Nom = p.Nom,
                Prix = p.Prix,
                Stock = p.Stock,
                ImageUrl = p.ImageUrl,
                CategorieNom = p.Categorie!.Nom,
                NbCommandes = p.LignesCommande.Count
            })
            .ToListAsync();
    }

    public async Task<ProduitAdminViewModel?> TrouverAdminAsync(int id)
    {
        return await _repo.Query()
            .Where(p => p.Id == id)
            .Select(p => new ProduitAdminViewModel
            {
                Id = p.Id,
                Nom = p.Nom,
                Prix = p.Prix,
                Stock = p.Stock,
                ImageUrl = p.ImageUrl,
                CategorieNom = p.Categorie!.Nom,
                NbCommandes = p.LignesCommande.Count
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ProduitFormViewModel?> TrouverPourFormulaireAsync(int id)
    {
        return await _repo.Query()
            .Where(p => p.Id == id)
            .Select(p => new ProduitFormViewModel
            {
                Id = p.Id,
                Nom = p.Nom,
                Description = p.Description,
                Prix = p.Prix,
                Stock = p.Stock,
                CategorieId = p.CategorieId,
                ImageUrlActuelle = p.ImageUrl
            })
            .FirstOrDefaultAsync();
    }

    // ---------- ÉCRIRE ----------

    public async Task CreerAsync(ProduitFormViewModel vm)
    {
        string? imageUrl = null;
        if (vm.Image != null)
        {
            imageUrl = await _images.EnregistrerAsync(vm.Image);
        }

        var produit = new Produit
        {
            Nom = vm.Nom,
            Description = vm.Description,
            Prix = vm.Prix,
            Stock = vm.Stock,
            CategorieId = vm.CategorieId,
            ImageUrl = imageUrl,
            DateAjout = DateTime.Now
        };

        await _repo.AddAsync(produit);
        await _repo.SaveAsync();
    }

    public async Task<bool> ModifierAsync(ProduitFormViewModel vm)
    {
        var produit = await _repo.GetByIdAsync(vm.Id);
        if (produit == null)
            return false;

        // Nouvelle photo ? On l'enregistre, puis on supprime l'ancienne
        if (vm.Image != null)
        {
            var ancienneImage = produit.ImageUrl;
            produit.ImageUrl = await _images.EnregistrerAsync(vm.Image);
            _images.Supprimer(ancienneImage);
        }

        produit.Nom = vm.Nom;
        produit.Description = vm.Description;
        produit.Prix = vm.Prix;
        produit.Stock = vm.Stock;
        produit.CategorieId = vm.CategorieId;

        _repo.Update(produit);
        await _repo.SaveAsync();
        return true;
    }

    public async Task<bool> SupprimerAsync(int id)
    {
        // RÈGLE : un produit déjà commandé ne peut pas être supprimé
        var dejaCommande = await _repo.Query()
            .AnyAsync(p => p.Id == id && p.LignesCommande.Any());
        if (dejaCommande)
            return false;

        var produit = await _repo.GetByIdAsync(id);
        if (produit == null)
            return false;

        var image = produit.ImageUrl;

        _repo.Delete(produit);
        await _repo.SaveAsync();

        // La photo n'est supprimée qu'APRÈS la réussite en base
        _images.Supprimer(image);
        return true;
    }
}