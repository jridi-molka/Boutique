using System.ComponentModel.DataAnnotations;

namespace Boutique.ViewModels;

public class ProduitAdminViewModel
{
    public int Id { get; set; }

    [Display(Name = "Produit")]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Prix")]
    public decimal Prix { get; set; }

    [Display(Name = "Stock")]
    public int Stock { get; set; }

    public string? ImageUrl { get; set; }

    [Display(Name = "Catégorie")]
    public string CategorieNom { get; set; } = string.Empty;

    [Display(Name = "Fois commandé")]
    public int NbCommandes { get; set; }

    [Display(Name = "Vendu par")]
    public string VendeurNom { get; set; } = string.Empty;
}