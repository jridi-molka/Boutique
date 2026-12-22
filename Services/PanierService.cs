using Boutique.Models;
using Boutique.Repositories;
using Boutique.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Boutique.Services;

public interface IPanierService
{
    Task<PanierViewModel> ObtenirAsync(string clientId);
    Task<bool> AjouterAsync(string clientId, int produitId, int quantite = 1);
    Task<bool> ModifierQuantiteAsync(string clientId, int produitId, int quantite);
    Task RetirerAsync(string clientId, int produitId);
    Task ViderAsync(string clientId);
    Task<decimal> CalculerTotalAsync(string clientId);
}

public class PanierService : IPanierService
{
    private readonly IRepository<Panier> _paniers;
    private readonly IRepository<LignePanier> _lignes;
    private readonly IRepository<Produit> _produits;

    public PanierService(IRepository<Panier> paniers,
                         IRepository<LignePanier> lignes,
                         IRepository<Produit> produits)
    {
        _paniers = paniers;
        _lignes = lignes;
        _produits = produits;
    }

    // Les lignes du panier de CE client
    private IQueryable<LignePanier> LignesDe(string clientId)
        => _lignes.Query().Where(l => l.Panier!.ClientId == clientId);

    public async Task<PanierViewModel> ObtenirAsync(string clientId) => new()
    {
        Lignes = await LignesDe(clientId)
            .Select(l => new LignePanierViewModel
            {
                ProduitId = l.ProduitId,
                Nom = l.Produit!.Nom,
                Prix = l.Produit.Prix,
                Stock = l.Produit.Stock,
                Quantite = l.Quantite
            })
            .ToListAsync()
    };

    public async Task<bool> AjouterAsync(string clientId, int produitId, int quantite = 1)
    {
        var produit = await _produits.GetByIdAsync(produitId);
        if (produit == null || quantite < 1) return false;

        var ligne = await LignesDe(clientId).FirstOrDefaultAsync(l => l.ProduitId == produitId);

        // Vérifier le stock avant d'ajouter
        if ((ligne?.Quantite ?? 0) + quantite > produit.Stock) return false;

        if (ligne != null)
        {
            ligne.Quantite += quantite;
            _lignes.Update(ligne);
        }
        else
        {
            var panier = await _paniers.Query().FirstOrDefaultAsync(p => p.ClientId == clientId);
            if (panier == null)   // premier ajout : on crée le panier
            {
                panier = new Panier { ClientId = clientId };
                await _paniers.AddAsync(panier);
                await _paniers.SaveAsync();
            }
            await _lignes.AddAsync(new LignePanier
            {
                PanierId = panier.Id,
                ProduitId = produitId,
                Quantite = quantite
            });
        }

        await _lignes.SaveAsync();
        return true;
    }

    public async Task<bool> ModifierQuantiteAsync(string clientId, int produitId, int quantite)
    {
        if (quantite < 1)
        {
            await RetirerAsync(clientId, produitId);
            return true;
        }

        var produit = await _produits.GetByIdAsync(produitId);
        var ligne = await LignesDe(clientId).FirstOrDefaultAsync(l => l.ProduitId == produitId);
        if (produit == null || ligne == null || quantite > produit.Stock) return false;

        ligne.Quantite = quantite;
        _lignes.Update(ligne);
        await _lignes.SaveAsync();
        return true;
    }

    public async Task RetirerAsync(string clientId, int produitId)
    {
        var ligne = await LignesDe(clientId).FirstOrDefaultAsync(l => l.ProduitId == produitId);
        if (ligne == null) return;

        _lignes.Delete(ligne);
        await _lignes.SaveAsync();
    }

    public async Task ViderAsync(string clientId)
    {
        foreach (var ligne in await LignesDe(clientId).ToListAsync())
            _lignes.Delete(ligne);
        await _lignes.SaveAsync();
    }

    public Task<decimal> CalculerTotalAsync(string clientId)
        => LignesDe(clientId).SumAsync(l => l.Quantite * l.Produit!.Prix);
}