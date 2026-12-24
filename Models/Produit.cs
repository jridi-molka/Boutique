namespace Boutique.Models;

public class Produit
{
    public int Id { get; set; }

    public string Nom { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Prix { get; set; }

    public int Stock { get; set; }

    public string? ImageUrl { get; set; }

    public DateTime DateAjout { get; set; } = DateTime.Now;

    // Clé étrangère : l'Id de la catégorie à laquelle appartient ce produit
    public int CategorieId { get; set; }

    // Propriété de navigation : l'objet Categorie complet
    public Categorie? Categorie { get; set; }

    // Le vendeur du produit (null = produit de la boutique elle-même)
    public string? VendeurId { get; set; }
    public ApplicationUser? Vendeur { get; set; }

    public ICollection<LignePanier> LignesPanier { get; set; } = new List<LignePanier>();

    public ICollection<LigneCommande> LignesCommande { get; set; } = new List<LigneCommande>();
}