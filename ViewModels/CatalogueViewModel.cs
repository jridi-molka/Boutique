namespace Boutique.ViewModels;

public class CatalogueViewModel
{
    public const int ProduitsParPage = 8;

    public CatalogueFiltre Filtre { get; set; } = new();
    public List<ProduitCarteViewModel> Produits { get; set; } = new();
    public List<CategorieViewModel> Categories { get; set; } = new();

    public int TotalProduits { get; set; }
    public int TotalPages { get; set; }

    // Raccourcis pratiques pour la vue
    public bool APagePrecedente => Filtre.Page > 1;
    public bool APageSuivante => Filtre.Page < TotalPages;
}