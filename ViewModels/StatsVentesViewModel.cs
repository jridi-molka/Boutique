namespace Boutique.ViewModels;

public class StatsVentesViewModel
{
    // Chiffres clés
    public decimal ChiffreAffairesTotal { get; set; }
    public decimal ChiffreAffairesMoisCourant { get; set; }
    public decimal ChiffreAffairesMoisPrecedent { get; set; }
    public int NombreCommandes { get; set; }
    public int ArticlesVendus { get; set; }

    // Évolution par rapport au mois précédent, en % (null si pas de comparaison possible)
    public decimal? EvolutionPourcent =>
        ChiffreAffairesMoisPrecedent == 0
            ? null
            : Math.Round((ChiffreAffairesMoisCourant - ChiffreAffairesMoisPrecedent)
                         / ChiffreAffairesMoisPrecedent * 100, 1);

    // Détails
    public List<VenteMoisViewModel> VentesParMois { get; set; } = new();
    public List<TopProduitViewModel> TopProduits { get; set; } = new();
}

public class VenteMoisViewModel
{
    public int Annee { get; set; }
    public int Mois { get; set; }
    public string Libelle { get; set; } = string.Empty;   // par exemple « déc. 2026 »
    public decimal Montant { get; set; }
    public int NombreCommandes { get; set; }
}

public class TopProduitViewModel
{
    public int ProduitId { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int QuantiteVendue { get; set; }
    public decimal ChiffreAffaires { get; set; }
}   