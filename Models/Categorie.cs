namespace Boutique.Models;

public class Categorie
{
    public int Id { get; set; }

    public string Nom { get; set; } = string.Empty;

    public string? Description { get; set; }

    // Propriété de navigation : la liste des produits de cette catégorie
    public ICollection<Produit> Produits { get; set; } = new List<Produit>();
}