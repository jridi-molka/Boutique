using Boutique.Models;
using Boutique.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Boutique.Services;

public interface IUtilisateurService
{
    Task<List<UtilisateurViewModel>> ListerAsync();
}

public class UtilisateurService : IUtilisateurService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UtilisateurService(UserManager<ApplicationUser> userManager)
        => _userManager = userManager;

    public async Task<List<UtilisateurViewModel>> ListerAsync()
    {
        var liste = new List<UtilisateurViewModel>();
        foreach (var u in await _userManager.Users.ToListAsync())
        {
            var roles = await _userManager.GetRolesAsync(u);
            liste.Add(new UtilisateurViewModel
            {
                NomComplet = $"{u.Prenom} {u.Nom}",
                Email = u.Email ?? "",
                Roles = string.Join(", ", roles)
            });
        }
        return liste;
    }
}