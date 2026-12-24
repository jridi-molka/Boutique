using Boutique.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Boutique.Data.Configurations;

public class ProduitConfiguration : IEntityTypeConfiguration<Produit>
{
    public void Configure(EntityTypeBuilder<Produit> builder)
    {
        builder.Property(p => p.Nom)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(p => p.Description)
               .HasMaxLength(2000);

        builder.Property(p => p.Prix)
               .HasPrecision(18, 2);

        builder.Property(p => p.ImageUrl)
               .HasMaxLength(300);

        // Relation 1-N : une catégorie a plusieurs produits
        builder.HasOne(p => p.Categorie)
               .WithMany(c => c.Produits)
               .HasForeignKey(p => p.CategorieId)
               .OnDelete(DeleteBehavior.Restrict);
        // Relation 1-N : un vendeur a plusieurs produits (facultatif)
        builder.HasOne(p => p.Vendeur)
               .WithMany(u => u.ProduitsVendus)
               .HasForeignKey(p => p.VendeurId)
               .OnDelete(DeleteBehavior.Restrict);

        var dateSeed = new DateTime(2026, 12, 1);

        builder.HasData(
            new Produit { Id = 1, Nom = "Le Petit Prince", Description = "Le classique de Saint-Exupéry", Prix = 25.00m, Stock = 40, CategorieId = 1, DateAjout = dateSeed },
            new Produit { Id = 2, Nom = "Apprendre C# et .NET", Description = "Guide complet pour débutants", Prix = 89.90m, Stock = 15, CategorieId = 1, DateAjout = dateSeed },
            new Produit { Id = 3, Nom = "T-shirt coton", Description = "100 % coton, plusieurs tailles", Prix = 30.00m, Stock = 100, CategorieId = 2, DateAjout = dateSeed },
            new Produit { Id = 4, Nom = "Pull en laine", Description = "Chaud et confortable", Prix = 80.00m, Stock = 25, CategorieId = 2, DateAjout = dateSeed },
            new Produit { Id = 5, Nom = "Écouteurs sans fil", Description = "Bluetooth, 20 h d'autonomie", Prix = 120.00m, Stock = 30, CategorieId = 3, DateAjout = dateSeed },
            new Produit { Id = 6, Nom = "Clavier mécanique", Description = "Rétroéclairé, switches rouges", Prix = 150.00m, Stock = 3, CategorieId = 3, DateAjout = dateSeed },
            new Produit { Id = 7, Nom = "Mug céramique", Description = "350 ml, passe au lave-vaisselle", Prix = 15.00m, Stock = 60, CategorieId = 4, DateAjout = dateSeed },
            new Produit { Id = 8, Nom = "Lampe de bureau", Description = "LED, 3 intensités", Prix = 65.00m, Stock = 0, CategorieId = 4, DateAjout = dateSeed }
        );
    }
}