namespace Boutique.ViewModels;

public class LignePanierViewModel
{
    public int ProduitId { get; set; }
    public string Nom { get; set; } = string.Empty;
    public decimal Prix { get; set; }
    public int Quantite { get; set; }
    public int Stock { get; set; }
    public decimal SousTotal => Prix * Quantite;
}

public class PanierViewModel
{
    public List<LignePanierViewModel> Lignes { get; set; } = new();
    public decimal Total => Lignes.Sum(l => l.SousTotal);
}