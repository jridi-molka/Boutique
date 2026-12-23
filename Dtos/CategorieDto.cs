namespace Boutique.Dtos;

/// <summary>
/// Une catégorie du catalogue.
/// </summary>
public class CategorieDto
{
    /// <summary>Identifiant de la catégorie.</summary>
    public int Id { get; set; }

    /// <summary>Nom de la catégorie.</summary>
    public string Nom { get; set; } = string.Empty;

    /// <summary>Description (peut être vide).</summary>
    public string? Description { get; set; }

    /// <summary>Nombre de produits dans cette catégorie.</summary>
    public int NbProduits { get; set; }
}