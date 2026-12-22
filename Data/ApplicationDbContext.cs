using Boutique.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Boutique.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Une propriété DbSet par table
    public DbSet<Categorie> Categories { get; set; }
    public DbSet<Produit> Produits { get; set; }
    public DbSet<Panier> Paniers { get; set; }
    public DbSet<LignePanier> LignesPanier { get; set; }
    public DbSet<Commande> Commandes { get; set; }
    public DbSet<LigneCommande> LignesCommande { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // OBLIGATOIRE en premier : configure les tables d'Identity
        base.OnModelCreating(builder);

        // Charge toutes les classes de configuration du dossier Data/Configurations (étape 9)
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}