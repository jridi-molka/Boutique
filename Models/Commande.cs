namespace Boutique.Models;

public class Commande
{
    public int Id { get; set; }

    public DateTime DateCommande { get; set; } = DateTime.Now;

    public StatutCommande Statut { get; set; } = StatutCommande.EnAttente;

    public decimal Total { get; set; }

    public string AdresseLivraison { get; set; } = string.Empty;

    // Clé étrangère + navigation vers le client (plusieurs commandes pour un client)
    public string ClientId { get; set; } = string.Empty;
    public ApplicationUser? Client { get; set; }

    // Les lignes de la commande
    public ICollection<LigneCommande> Lignes { get; set; } = new List<LigneCommande>();
}