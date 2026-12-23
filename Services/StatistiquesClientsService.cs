using Boutique.Models;
using Boutique.Repositories;
using Boutique.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Boutique.Services;

public interface IStatistiquesClientsService
{
    Task<StatistiquesClientsViewModel> CalculerAsync();
}

public class StatistiquesClientsService : IStatistiquesClientsService
{
    private readonly IRepository<Commande> _commandes;
    private readonly IRepository<Produit> _produits;
    private readonly UserManager<ApplicationUser> _userManager;

    public StatistiquesClientsService(IRepository<Commande> commandes,
        IRepository<Produit> produits, UserManager<ApplicationUser> userManager)
    {
        _commandes = commandes;
        _produits = produits;
        _userManager = userManager;
    }

    public async Task<StatistiquesClientsViewModel> CalculerAsync()
    {
        // GroupBy + Count
        var parStatut = await _commandes.Query()
            .GroupBy(c => c.Statut)
            .Select(g => new { Statut = g.Key, Nombre = g.Count() })
            .ToListAsync();

        // Les commandes annulées ne comptent pas comme des ventes
        var valides = _commandes.Query().Where(c => c.Statut != StatutCommande.Annulee);

        // Average (0 s'il n'y a aucune commande)
        var moyenne = await valides.AverageAsync(c => (decimal?)c.Total) ?? 0;

        // Jointure commandes + utilisateurs
        var clients = await valides
            .Join(_userManager.Users, c => c.ClientId, u => u.Id,
                  (c, u) => new { u.Id, u.Prenom, u.Nom, c.Total })
            .GroupBy(x => new { x.Id, x.Prenom, x.Nom })
            .Select(g => new { g.Key.Prenom, g.Key.Nom, Nombre = g.Count(), Total = g.Sum(x => x.Total) })
            .OrderByDescending(x => x.Total)
            .Take(5)
            .ToListAsync();

        var rupture = await _produits.Query()
            .Where(p => p.Stock < 5)
            .OrderBy(p => p.Stock)
            .Select(p => new ProduitRupture(p.Nom, p.Stock))
            .ToListAsync();

        return new StatistiquesClientsViewModel
        {
            CommandesParStatut = parStatut.Select(s => new StatutNombre(s.Statut.ToString(), s.Nombre)).ToList(),
            PanierMoyen = moyenne,
            MeilleursClients = clients.Select(c => new MeilleurClient($"{c.Prenom} {c.Nom}", c.Nombre, c.Total)).ToList(),
            ProduitsEnRupture = rupture
        };
    }
}
