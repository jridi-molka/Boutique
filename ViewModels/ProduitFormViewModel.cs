using System.ComponentModel.DataAnnotations;

namespace Boutique.ViewModels;

public class ProduitFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(150, ErrorMessage = "Le nom ne doit pas dépasser 150 caractères.")]
    [Display(Name = "Nom du produit")]
    public string Nom { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "La description ne doit pas dépasser 2000 caractères.")]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "Le prix doit être entre 0.01 et 100000 DT.")]
    [Display(Name = "Prix (DT)")]
    public decimal Prix { get; set; }

    [Range(0, 10000, ErrorMessage = "Le stock doit être entre 0 et 10000.")]
    [Display(Name = "Quantité en stock")]
    public int Stock { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choisissez une catégorie.")]
    [Display(Name = "Catégorie")]
    public int CategorieId { get; set; }

    // La nouvelle photo envoyée par le formulaire (facultative)
    [Display(Name = "Photo du produit")]
    public IFormFile? Image { get; set; }

    // L'adresse de la photo déjà enregistrée (pour la modification)
    public string? ImageUrlActuelle { get; set; }
}
