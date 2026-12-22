namespace Boutique.Models;

public class LigneCommande
{
    // Partie 1 de la clé : la commande
    public int CommandeId { get; set; }
    public Commande? Commande { get; set; }

    // Partie 2 de la clé : le produit
    public int ProduitId { get; set; }
    public Produit? Produit { get; set; }

    // Les données propres à la ligne
    public int Quantite { get; set; }

    public decimal PrixUnitaire { get; set; }
}