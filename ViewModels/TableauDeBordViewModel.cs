namespace Boutique.ViewModels;

public class TableauDeBordViewModel
{
    // Partie A : les ventes
    public StatsVentesViewModel Ventes { get; set; } = new();

    // Partie B : les clients
    public StatistiquesClientsViewModel Clients { get; set; } = new();
}