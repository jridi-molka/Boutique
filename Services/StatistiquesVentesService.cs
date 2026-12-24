using System.Globalization;
using Boutique.Models;
using Boutique.Repositories;
using Boutique.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Boutique.Services;

public class StatistiquesVentesService : IStatistiquesVentesService
{
    private readonly IRepository<Commande> _commandes;
    private readonly IRepository<LigneCommande> _lignes;
    private readonly IRepository<Produit> _produits;

    public StatistiquesVentesService(IRepository<Commande> commandes,
                                     IRepository<LigneCommande> lignes,
                                     IRepository<Produit> produits)
    {
        _commandes = commandes;
        _lignes = lignes;
        _produits = produits;
    }

    public async Task<StatsVentesViewModel> CalculerAsync(int nombreMois = 6)
    {
        // RÈGLE : une commande annulée n'est pas une vente
        var ventes = _commandes.Query()
            .Where(c => c.Statut != StatutCommande.Annulee);

        var debutMoisCourant = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var debutMoisPrecedent = debutMoisCourant.AddMonths(-1);
        var debutPeriode = debutMoisCourant.AddMonths(-(nombreMois - 1));

        var stats = new StatsVentesViewModel();

        // ---------- 1. Les chiffres clés (agrégations) ----------

        stats.ChiffreAffairesTotal = await ventes.SumAsync(c => c.Total);
        stats.NombreCommandes = await ventes.CountAsync();

        stats.ChiffreAffairesMoisCourant = await ventes
            .Where(c => c.DateCommande >= debutMoisCourant)
            .SumAsync(c => c.Total);

        stats.ChiffreAffairesMoisPrecedent = await ventes
            .Where(c => c.DateCommande >= debutMoisPrecedent && c.DateCommande < debutMoisCourant)
            .SumAsync(c => c.Total);

        stats.ArticlesVendus = await _lignes.Query()
            .Where(l => l.Commande!.Statut != StatutCommande.Annulee)
            .SumAsync(l => l.Quantite);

        // ---------- 2. Le chiffre d'affaires par mois (regroupement) ----------

        var parMois = await ventes
            .Where(c => c.DateCommande >= debutPeriode)
            .GroupBy(c => new { c.DateCommande.Year, c.DateCommande.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Montant = g.Sum(c => c.Total),
                Nombre = g.Count()
            })
            .ToListAsync();

        // On crée TOUS les mois de la période, même ceux sans vente (à 0)
        var culture = new CultureInfo("fr-FR");
        for (var i = 0; i < nombreMois; i++)
        {
            var mois = debutPeriode.AddMonths(i);
            var trouve = parMois.FirstOrDefault(m => m.Year == mois.Year && m.Month == mois.Month);

            stats.VentesParMois.Add(new VenteMoisViewModel
            {
                Annee = mois.Year,
                Mois = mois.Month,
                Libelle = mois.ToString("MMM yyyy", culture),
                Montant = trouve?.Montant ?? 0,
                NombreCommandes = trouve?.Nombre ?? 0
            });
        }

        // ---------- 3. Le Top 5 des produits (jointure + regroupement) ----------

        stats.TopProduits = await (
            from ligne in _lignes.Query()
            join produit in _produits.Query() on ligne.ProduitId equals produit.Id
            where ligne.Commande!.Statut != StatutCommande.Annulee
            group ligne by new { produit.Id, produit.Nom, produit.ImageUrl } into groupe
            orderby groupe.Sum(l => l.Quantite) descending
            select new TopProduitViewModel
            {
                ProduitId = groupe.Key.Id,
                Nom = groupe.Key.Nom,
                ImageUrl = groupe.Key.ImageUrl,
                QuantiteVendue = groupe.Sum(l => l.Quantite),
                ChiffreAffaires = groupe.Sum(l => l.Quantite * l.PrixUnitaire)
            })
            .Take(5)
            .ToListAsync();

        return stats;
    }
}