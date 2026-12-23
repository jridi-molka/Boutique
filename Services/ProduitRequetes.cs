using Boutique.Models;
using Boutique.ViewModels;

namespace Boutique.Services;

/// <summary>
/// Filtres et tris du catalogue, partagés par le site et l'API.
/// </summary>
public static class ProduitRequetes
{
    public static IQueryable<Produit> Filtrer(this IQueryable<Produit> requete, CatalogueFiltre filtre)
    {
        if (filtre.CategorieId.HasValue)
            requete = requete.Where(p => p.CategorieId == filtre.CategorieId.Value);

        if (!string.IsNullOrWhiteSpace(filtre.Recherche))
        {
            var mot = filtre.Recherche.Trim();
            requete = requete.Where(p => p.Nom.Contains(mot)
                                      || (p.Description != null && p.Description.Contains(mot)));
        }

        if (filtre.PrixMin.HasValue)
            requete = requete.Where(p => p.Prix >= filtre.PrixMin.Value);

        if (filtre.PrixMax.HasValue)
            requete = requete.Where(p => p.Prix <= filtre.PrixMax.Value);

        return requete;
    }

    public static IQueryable<Produit> Trier(this IQueryable<Produit> requete, string? tri)
    {
        return tri switch
        {
            "prix-asc" => requete.OrderBy(p => p.Prix),
            "prix-desc" => requete.OrderByDescending(p => p.Prix),
            "nom" => requete.OrderBy(p => p.Nom),
            _ => requete.OrderByDescending(p => p.DateAjout)
        };
    }
}