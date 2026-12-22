using System.Security.Claims;
using Boutique.Services;
using Microsoft.AspNetCore.Mvc;

namespace Boutique.ViewComponents;

public class MiniPanierViewComponent : ViewComponent
{
    private readonly IPanierService _panier;

    public MiniPanierViewComponent(IPanierService panier) => _panier = panier;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var nombre = 0;
        if (UserClaimsPrincipal.IsInRole("Client"))
        {
            var clientId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var panier = await _panier.ObtenirAsync(clientId);
            nombre = panier.Lignes.Sum(l => l.Quantite);
        }
        return Content(nombre.ToString());
    }
}