namespace Boutique.Dtos;

/// <summary>
/// Un produit du catalogue, tel que l'API le renvoie.
/// </summary>
public class ProduitDto
{
    /// <summary>Identifiant du produit.</summary>
    public int Id { get; set; }

    /// <summary>Nom du produit.</summary>
    public string Nom { get; set; } = string.Empty;

    /// <summary>Description détaillée (peut être vide).</summary>
    public string? Description { get; set; }

    /// <summary>Prix en dinars tunisiens.</summary>
    public decimal Prix { get; set; }

    /// <summary>Quantité disponible.</summary>
    public int Stock { get; set; }

    /// <summary>Vrai si le produit peut être commandé.</summary>
    public bool EnStock { get; set; }

    /// <summary>Adresse de la photo (vide si aucune photo).</summary>
    public string? ImageUrl { get; set; }

    /// <summary>Identifiant de la catégorie.</summary>
    public int CategorieId { get; set; }

    /// <summary>Nom de la catégorie.</summary>
    public string CategorieNom { get; set; } = string.Empty;

    /// <summary>Date d'ajout au catalogue.</summary>
    public DateTime DateAjout { get; set; }
}