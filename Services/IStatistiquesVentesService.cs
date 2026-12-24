using Boutique.ViewModels;

namespace Boutique.Services;

public interface IStatistiquesVentesService
{
    Task<StatsVentesViewModel> CalculerAsync(int nombreMois = 6);
}