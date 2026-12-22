namespace Boutique.ViewModels;

public class ProduitCarteViewModel
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public decimal Prix { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public string CategorieNom { get; set; } = string.Empty;
    public bool EstNouveau { get; set; }
}