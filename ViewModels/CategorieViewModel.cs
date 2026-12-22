using System.ComponentModel.DataAnnotations;

namespace Boutique.ViewModels;

public class CategorieViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100, ErrorMessage = "Le nom ne doit pas dépasser 100 caractères.")]
    [Display(Name = "Nom de la catégorie")]
    public string Nom { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "La description ne doit pas dépasser 500 caractères.")]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    // Seulement pour l'affichage dans la liste (pas dans le formulaire)
    [Display(Name = "Nombre de produits")]
    public int NbProduits { get; set; }
}