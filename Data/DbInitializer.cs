using Boutique.Models;
using Microsoft.AspNetCore.Identity;

namespace Boutique.Data;

public static class DbInitializer
{
    public static async Task InitialiserAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // 1. Créer les rôles s'ils n'existent pas encore
        string[] roles = { "Admin", "Client", "Vendeur" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2. Créer le compte admin s'il n'existe pas encore
        const string adminEmail = "admin@boutique.tn";

        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                Nom = "Admin",
                Prenom = "Boutique",
                EmailConfirmed = true
            };

            var resultat = await userManager.CreateAsync(admin, "Admin123");

            if (resultat.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}