using Boutique.Models;
using Boutique.Repositories;
using Boutique.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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

    // Les produits qu'une personne a le droit de voir dans l'administration
    private IQueryable<Produit> Visibles(string? vendeurId)
    {
        var requete = _repo.Query();

        if (vendeurId != null)
            requete = requete.Where(p => p.VendeurId == vendeurId);

        return requete;
    }
    // ---------- LIRE ----------

    public async Task<List<ProduitAdminViewModel>> ListerAdminAsync(string? vendeurId)
    {
        return await Visibles(vendeurId)
            .OrderByDescending(p => p.DateAjout)
            .Select(p => new ProduitAdminViewModel
            {
                Id = p.Id,
                Nom = p.Nom,
                Prix = p.Prix,
                Stock = p.Stock,
                ImageUrl = p.ImageUrl,
                CategorieNom = p.Categorie!.Nom,
                NbCommandes = p.LignesCommande.Count,
                VendeurNom = p.Vendeur != null ? p.Vendeur.Prenom + " " + p.Vendeur.Nom : "Le Petit Souk"
            })
            .ToListAsync();
    }

    public async Task<ProduitAdminViewModel?> TrouverAdminAsync(int id, string? vendeurId)
    {
        return await Visibles(vendeurId)
            .Where(p => p.Id == id)
            .Select(p => new ProduitAdminViewModel
            {
                Id = p.Id,
                Nom = p.Nom,
                Prix = p.Prix,
                Stock = p.Stock,
                ImageUrl = p.ImageUrl,
                CategorieNom = p.Categorie!.Nom,
                NbCommandes = p.LignesCommande.Count,
                VendeurNom = p.Vendeur != null ? p.Vendeur.Prenom + " " + p.Vendeur.Nom : "Le Petit Souk"
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ProduitFormViewModel?> TrouverPourFormulaireAsync(int id, string? vendeurId)
    {
        return await Visibles(vendeurId)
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

    public async Task CreerAsync(ProduitFormViewModel vm, string? vendeurId)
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
            DateAjout = DateTime.Now,
            VendeurId = vendeurId   // un vendeur crée toujours un produit à SON nom
        };

        await _repo.AddAsync(produit);
        await _repo.SaveAsync();
    }

    public async Task<bool> ModifierAsync(ProduitFormViewModel vm, string? vendeurId)
    {
        var produit = await Visibles(vendeurId).FirstOrDefaultAsync(p => p.Id == vm.Id);
        if (produit == null)
            return false;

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
        // VendeurId n'est PAS modifiable : un vendeur ne peut pas « donner » son produit

        _repo.Update(produit);
        await _repo.SaveAsync();
        return true;
    }

    public async Task<bool> SupprimerAsync(int id, string? vendeurId)
    {
        var produit = await Visibles(vendeurId).FirstOrDefaultAsync(p => p.Id == id);
        if (produit == null)
            return false;

        var dejaCommande = await _repo.Query()
            .AnyAsync(p => p.Id == id && p.LignesCommande.Any());
        if (dejaCommande)
            return false;

        var image = produit.ImageUrl;

        _repo.Delete(produit);
        await _repo.SaveAsync();

        _images.Supprimer(image);
        return true;
    }

    // Recette : comment transformer un Produit en carte (traduisible en SQL)
    private static Expression<Func<Produit, ProduitCarteViewModel>> VersCarte()
    {
        var limiteNouveau = DateTime.Now.AddDays(-14);

        return p => new ProduitCarteViewModel
        {
            Id = p.Id,
            Nom = p.Nom,
            Prix = p.Prix,
            Stock = p.Stock,
            ImageUrl = p.ImageUrl,
            CategorieNom = p.Categorie!.Nom,
            EstNouveau = p.DateAjout >= limiteNouveau
        };
    }
    // ---------- CATALOGUE PUBLIC ----------
    public async Task<CatalogueViewModel> CatalogueAsync(CatalogueFiltre filtre)
    {
        var requete = _repo.Query().Filtrer(filtre);

        var total = await requete.CountAsync();

        var totalPages = (int)Math.Ceiling(total / (double)CatalogueViewModel.ProduitsParPage);
        filtre.Page = Math.Clamp(filtre.Page, 1, Math.Max(1, totalPages));

        var produits = await requete
            .Trier(filtre.Tri)
            .Skip((filtre.Page - 1) * CatalogueViewModel.ProduitsParPage)
            .Take(CatalogueViewModel.ProduitsParPage)
            .Select(VersCarte())
            .ToListAsync();

        return new CatalogueViewModel
        {
            Filtre = filtre,
            Produits = produits,
            TotalProduits = total,
            TotalPages = totalPages
        };
    }

    public async Task<ProduitDetailViewModel?> DetailAsync(int id)
    {
        var vm = await _repo.Query()
            .Where(p => p.Id == id)
            .Select(p => new ProduitDetailViewModel
            {
                Id = p.Id,
                Nom = p.Nom,
                Description = p.Description,
                Prix = p.Prix,
                Stock = p.Stock,
                ImageUrl = p.ImageUrl,
                CategorieId = p.CategorieId,
                CategorieNom = p.Categorie!.Nom,
                DateAjout = p.DateAjout,
                VendeurId = p.VendeurId,
                VendeurNom = p.Vendeur != null ? p.Vendeur.Prenom + " " + p.Vendeur.Nom : "Le Petit Souk"
            })
            .FirstOrDefaultAsync();

        if (vm == null)
            return null;

        // Vous aimerez aussi : même catégorie, sauf ce produit, en stock d'abord
        vm.Similaires = await _repo.Query()
            .Where(p => p.CategorieId == vm.CategorieId && p.Id != id)
            .OrderByDescending(p => p.Stock > 0)
            .ThenByDescending(p => p.DateAjout)
            .Take(4)
            .Select(VersCarte())
            .ToListAsync();

        return vm;
    }

    public async Task<List<ProduitCarteViewModel>> NouveautesAsync(int nombre)
    {
        return await _repo.Query()
            .Where(p => p.Stock > 0)
            .OrderByDescending(p => p.DateAjout)
            .ThenBy(p => p.Nom)
            .Take(nombre)
            .Select(VersCarte())
            .ToListAsync();
    }
}