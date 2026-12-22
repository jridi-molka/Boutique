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
        // 1. On part de TOUS les produits (rien n'est encore exécuté)
        IQueryable<Produit> requete = _repo.Query();

        // 2. On ajoute les filtres, seulement s'ils sont remplis
        if (filtre.CategorieId.HasValue)
        {
            requete = requete.Where(p => p.CategorieId == filtre.CategorieId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filtre.Recherche))
        {
            var mot = filtre.Recherche.Trim();
            requete = requete.Where(p => p.Nom.Contains(mot)
                                      || (p.Description != null && p.Description.Contains(mot)));
        }

        if (filtre.PrixMin.HasValue)
        {
            requete = requete.Where(p => p.Prix >= filtre.PrixMin.Value);
        }

        if (filtre.PrixMax.HasValue)
        {
            requete = requete.Where(p => p.Prix <= filtre.PrixMax.Value);
        }

        // 3. On compte les résultats (1re requête SQL : un COUNT)
        var total = await requete.CountAsync();

        // 4. On trie
        requete = filtre.Tri switch
        {
            "prix-asc" => requete.OrderBy(p => p.Prix),
            "prix-desc" => requete.OrderByDescending(p => p.Prix),
            "nom" => requete.OrderBy(p => p.Nom),
            _ => requete.OrderByDescending(p => p.DateAjout)   // "recent" par défaut
        };

        // 5. On calcule la pagination
        var totalPages = (int)Math.Ceiling(total / (double)CatalogueViewModel.ProduitsParPage);
        filtre.Page = Math.Clamp(filtre.Page, 1, Math.Max(1, totalPages));

        // 6. On découpe la page et on projette (2e requête SQL : le SELECT)
        var produits = await requete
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
                DateAjout = p.DateAjout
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