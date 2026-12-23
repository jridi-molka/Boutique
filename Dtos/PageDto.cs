namespace Boutique.Dtos;

/// <summary>
/// Une page de résultats, avec les informations de pagination.
/// </summary>
/// <typeparam name="T">Le type des éléments de la page.</typeparam>
public class PageDto<T>
{
    /// <summary>Les éléments de cette page.</summary>
    public List<T> Elements { get; set; } = new();

    /// <summary>Numéro de la page (à partir de 1).</summary>
    public int Page { get; set; }

    /// <summary>Nombre d'éléments par page.</summary>
    public int ParPage { get; set; }

    /// <summary>Nombre total d'éléments, toutes pages confondues.</summary>
    public int Total { get; set; }

    /// <summary>Nombre total de pages.</summary>
    public int TotalPages { get; set; }
}