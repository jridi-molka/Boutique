namespace Boutique.Models;

public class LignePanier
{
    public int PanierId { get; set; }
    public Panier? Panier { get; set; }

    public int ProduitId { get; set; }
    public Produit? Produit { get; set; }

    public int Quantite { get; set; }
}