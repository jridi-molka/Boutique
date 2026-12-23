using Boutique.Data;
using Boutique.Models;
using Boutique.Repositories;
using Microsoft.EntityFrameworkCore;
using Boutique.ViewModels;

namespace Boutique.Services;

public interface ICommandeService
{
    // Renvoie l'Id de la commande, ou un message d'erreur
    Task<(int? CommandeId, string? Erreur)> PasserCommandeAsync(string clientId, string adresse);
    Task<List<CommandeViewModel>> MesCommandesAsync(string clientId);
    Task<List<CommandeViewModel>> ToutesAsync();
    Task ChangerStatutAsync(int commandeId, StatutCommande statut);
}

public class CommandeService : ICommandeService
{
    private readonly ApplicationDbContext _context;   // seulement pour la transaction
    private readonly IRepository<Commande> _commandes;
    private readonly IRepository<LignePanier> _lignesPanier;
    private readonly IRepository<Produit> _produits;

    public CommandeService(ApplicationDbContext context,
                           IRepository<Commande> commandes,
                           IRepository<LignePanier> lignesPanier,
                           IRepository<Produit> produits)
    {
        _context = context;
        _commandes = commandes;
        _lignesPanier = lignesPanier;
        _produits = produits;
    }

    public async Task<(int? CommandeId, string? Erreur)> PasserCommandeAsync(string clientId, string adresse)
    {
        // Tout ou rien : sans CommitAsync, tout est annulé
        using var transaction = await _context.Database.BeginTransactionAsync();

        var lignes = await _lignesPanier.Query()
            .Where(l => l.Panier!.ClientId == clientId)
            .ToListAsync();

        if (lignes.Count == 0) return (null, "Votre panier est vide.");

        var commande = new Commande { ClientId = clientId, AdresseLivraison = adresse };

        foreach (var ligne in lignes)
        {
            var produit = await _produits.GetByIdAsync(ligne.ProduitId);

            // 1. Vérifier le stock
            if (produit == null || produit.Stock < ligne.Quantite)
                return (null, $"Stock insuffisant pour {produit?.Nom ?? "un produit"}.");

            // 2 et 3. Créer la ligne avec le prix du moment
            commande.Lignes.Add(new LigneCommande
            {
                ProduitId = produit.Id,
                Quantite = ligne.Quantite,
                PrixUnitaire = produit.Prix
            });

            // 4. Diminuer le stock
            produit.Stock -= ligne.Quantite;
            _produits.Update(produit);

            // 5. Vider le panier
            _lignesPanier.Delete(ligne);
        }

        commande.Total = commande.Lignes.Sum(l => l.Quantite * l.PrixUnitaire);

        await _commandes.AddAsync(commande);
        await _commandes.SaveAsync();
        await transaction.CommitAsync();

        return (commande.Id, null);
    }

    public Task<List<CommandeViewModel>> MesCommandesAsync(string clientId)
    => _commandes.Query()
        .Where(c => c.ClientId == clientId)   // seulement SES commandes
        .OrderByDescending(c => c.DateCommande)
        .Select(c => new CommandeViewModel
        {
            Id = c.Id,
            Date = c.DateCommande,
            Statut = c.Statut.ToString(),
            Total = c.Total,
            Adresse = c.AdresseLivraison,
            Articles = c.Lignes.Select(l => l.Quantite + " × " + l.Produit!.Nom).ToList()
        })
        .ToListAsync();

    public Task<List<CommandeViewModel>> ToutesAsync()
    => _commandes.Query()
        .OrderByDescending(c => c.DateCommande)
        .Select(c => new CommandeViewModel
        {
            Id = c.Id,
            Date = c.DateCommande,
            Client = c.Client!.Prenom + " " + c.Client.Nom,
            Statut = c.Statut.ToString(),
            Total = c.Total
        })
        .ToListAsync();

    public async Task ChangerStatutAsync(int commandeId, StatutCommande statut)
    {
        var commande = await _commandes.GetByIdAsync(commandeId);
        if (commande == null || !Enum.IsDefined(statut)) return;

        commande.Statut = statut;
        _commandes.Update(commande);
        await _commandes.SaveAsync();
    }
}