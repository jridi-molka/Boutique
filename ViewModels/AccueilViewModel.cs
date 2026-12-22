namespace Boutique.ViewModels;

public class AccueilViewModel
{
    public List<ProduitCarteViewModel> Nouveautes { get; set; } = new();
    public List<CategorieViewModel> Categories { get; set; } = new();
}