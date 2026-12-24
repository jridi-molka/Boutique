namespace Boutique.ViewModels;

public class ProduitDetailViewModel
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Prix { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public int CategorieId { get; set; }
    public string CategorieNom { get; set; } = string.Empty;
    public DateTime DateAjout { get; set; }

    // « Vous aimerez aussi »
    public List<ProduitCarteViewModel> Similaires { get; set; } = new();

    public string? VendeurId { get; set; }
    public string VendeurNom { get; set; } = string.Empty;
}
