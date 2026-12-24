namespace Boutique.ViewModels;

public class TableauDeBordViewModel
{
    // Partie A : les ventes
    public StatsVentesViewModel Ventes { get; set; } = new();

    // Partie B : ajoutez ici votre ViewModel de statistiques clients, par exemple :
    // public StatsClientsViewModel Clients { get; set; } = new();
}