namespace Boutique.ViewModels;

public class CatalogueFiltre
{
    public int? CategorieId { get; set; }
    public string? Recherche { get; set; }
    public decimal? PrixMin { get; set; }
    public decimal? PrixMax { get; set; }
    public string Tri { get; set; } = "recent";
    public int Page { get; set; } = 1;
}