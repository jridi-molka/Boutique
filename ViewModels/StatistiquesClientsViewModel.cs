namespace Boutique.ViewModels;

public record StatutNombre(string Statut, int Nombre);
public record MeilleurClient(string Nom, int NombreCommandes, decimal TotalDepense);
public record ProduitRupture(string Nom, int Stock);

public class StatistiquesClientsViewModel
{
    public List<StatutNombre> CommandesParStatut { get; set; } = new();
    public decimal PanierMoyen { get; set; }
    public List<MeilleurClient> MeilleursClients { get; set; } = new();
    public List<ProduitRupture> ProduitsEnRupture { get; set; } = new();
}
