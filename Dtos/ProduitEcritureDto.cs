using System.ComponentModel.DataAnnotations;

namespace Boutique.Dtos;

/// <summary>
/// Les données à envoyer pour créer ou modifier un produit.
/// </summary>
public class ProduitEcritureDto
{
    /// <summary>Nom du produit (obligatoire, 150 caractères maximum).</summary>
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(150, ErrorMessage = "Le nom ne doit pas dépasser 150 caractères.")]
    public string Nom { get; set; } = string.Empty;

    /// <summary>Description (facultative, 2000 caractères maximum).</summary>
    [StringLength(2000)]
    public string? Description { get; set; }

    /// <summary>Prix en DT, entre 0.01 et 100000.</summary>
    [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "Le prix doit être entre 0.01 et 100000.")]
    public decimal Prix { get; set; }

    /// <summary>Quantité en stock, entre 0 et 10000.</summary>
    [Range(0, 10000, ErrorMessage = "Le stock doit être entre 0 et 10000.")]
    public int Stock { get; set; }

    /// <summary>Identifiant d'une catégorie existante.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "La catégorie est obligatoire.")]
    public int CategorieId { get; set; }
}