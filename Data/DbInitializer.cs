using Boutique.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
        // 3. Une cliente de démonstration avec des commandes sur 6 mois
        await CreerCommandesDemoAsync(services, userManager);
        // 4. Un vendeur de démonstration, avec quelques produits
        await CreerVendeurDemoAsync(services, userManager);
    }
    private static async Task CreerCommandesDemoAsync(IServiceProvider services,
                                                   UserManager<ApplicationUser> userManager)
    {
        const string emailDemo = "cliente.demo@boutique.tn";

        // Déjà fait ? On ne recommence pas
        if (await userManager.FindByEmailAsync(emailDemo) != null)
            return;

        var cliente = new ApplicationUser
        {
            UserName = emailDemo,
            Email = emailDemo,
            Nom = "Démo",
            Prenom = "Yasmine",
            Adresse = "12 rue de la Médina, Tunis",
            EmailConfirmed = true
        };

        var resultat = await userManager.CreateAsync(cliente, "Client123");
        if (!resultat.Succeeded)
            return;

        await userManager.AddToRoleAsync(cliente, "Client");

        var context = services.GetRequiredService<ApplicationDbContext>();
        var produits = await context.Produits.OrderBy(p => p.Id).ToListAsync();
        if (produits.Count == 0)
            return;

        // Toujours les mêmes « hasards » (graine 42) : les chiffres seront identiques sur vos deux PC
        var hasard = new Random(42);
        var aujourdHui = DateTime.Today;

        for (var moisEnArriere = 5; moisEnArriere >= 0; moisEnArriere--)
        {
            // De plus en plus de commandes au fil des mois : la boutique grandit !
            var nombreCommandes = 3 + (5 - moisEnArriere) * 2;

            for (var n = 0; n < nombreCommandes; n++)
            {
                var date = aujourdHui.AddMonths(-moisEnArriere)
                                     .AddDays(-hasard.Next(0, 25))
                                     .AddHours(hasard.Next(9, 21));

                var commande = new Commande
                {
                    ClientId = cliente.Id,
                    DateCommande = date,
                    AdresseLivraison = cliente.Adresse!,
                    Statut = moisEnArriere == 0 ? StatutCommande.Payee : StatutCommande.Livree
                };

                // 1 à 3 produits différents par commande
                var choisis = produits.OrderBy(_ => hasard.Next()).Take(hasard.Next(1, 4));
                foreach (var produit in choisis)
                {
                    commande.Lignes.Add(new LigneCommande
                    {
                        ProduitId = produit.Id,
                        Quantite = hasard.Next(1, 4),
                        PrixUnitaire = produit.Prix
                    });
                }

                commande.Total = commande.Lignes.Sum(l => l.Quantite * l.PrixUnitaire);
                context.Commandes.Add(commande);
            }
        }

        // Une commande annulée : elle ne doit PAS compter dans les ventes
        var annulee = new Commande
        {
            ClientId = cliente.Id,
            DateCommande = aujourdHui.AddDays(-3),
            AdresseLivraison = cliente.Adresse!,
            Statut = StatutCommande.Annulee
        };
        annulee.Lignes.Add(new LigneCommande { ProduitId = produits[0].Id, Quantite = 10, PrixUnitaire = produits[0].Prix });
        annulee.Total = annulee.Lignes.Sum(l => l.Quantite * l.PrixUnitaire);
        context.Commandes.Add(annulee);

        await context.SaveChangesAsync();
    }
    private static async Task CreerVendeurDemoAsync(IServiceProvider services,
                                                 UserManager<ApplicationUser> userManager)
    {
        const string emailVendeur = "vendeur@boutique.tn";

        if (await userManager.FindByEmailAsync(emailVendeur) != null)
            return;

        var vendeur = new ApplicationUser
        {
            UserName = emailVendeur,
            Email = emailVendeur,
            Nom = "Artisan",
            Prenom = "Karim",
            EmailConfirmed = true
        };

        var resultat = await userManager.CreateAsync(vendeur, "Vendeur123");
        if (!resultat.Succeeded)
            return;

        await userManager.AddToRoleAsync(vendeur, "Vendeur");

        // On lui confie les produits de la catégorie « Maison »
        var context = services.GetRequiredService<ApplicationDbContext>();
        var produitsMaison = await context.Produits
            .Where(p => p.Categorie!.Nom == "Maison" && p.VendeurId == null)
            .ToListAsync();

        foreach (var produit in produitsMaison)
        {
            produit.VendeurId = vendeur.Id;
        }

        await context.SaveChangesAsync();
    }
}