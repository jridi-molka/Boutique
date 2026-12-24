namespace Boutique.Dtos;

public class LigneCommandeDto
{
    public string ProduitNom { get; set; } = string.Empty;
    public int Quantite { get; set; }
    public decimal PrixUnitaire { get; set; }
}

public class CommandeDto
{
    public int Id { get; set; }
    public DateTime DateCommande { get; set; }
    public string Statut { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public string AdresseLivraison { get; set; } = string.Empty;
    public List<LigneCommandeDto> Lignes { get; set; } = new();
}