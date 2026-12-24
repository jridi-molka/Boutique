using Microsoft.AspNetCore.Identity;

namespace Boutique.Models;

public class ApplicationUser : IdentityUser
{
    public string Nom { get; set; } = string.Empty;

    public string Prenom { get; set; } = string.Empty;

    public string? Adresse { get; set; }

    public DateTime DateInscription { get; set; } = DateTime.Now;

    // Propriété de navigation : le panier de ce client (relation 1-1)
    public Panier? Panier { get; set; }

    public ICollection<Commande> Commandes { get; set; } = new List<Commande>();

    // Les produits mis en vente par cet utilisateur (s'il est vendeur)
    public ICollection<Produit> ProduitsVendus { get; set; } = new List<Produit>();
}