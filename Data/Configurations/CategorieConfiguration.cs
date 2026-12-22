using Boutique.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Boutique.Data.Configurations;

public class CategorieConfiguration : IEntityTypeConfiguration<Categorie>
{
    public void Configure(EntityTypeBuilder<Categorie> builder)
    {
        builder.Property(c => c.Nom)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(c => c.Description)
               .HasMaxLength(500);

        // Deux catégories ne peuvent pas avoir le même nom
        builder.HasIndex(c => c.Nom).IsUnique();

        builder.HasData(
            new Categorie { Id = 1, Nom = "Livres", Description = "Romans, BD et livres techniques" },
            new Categorie { Id = 2, Nom = "Vêtements", Description = "T-shirts, pulls et accessoires" },
            new Categorie { Id = 3, Nom = "Électronique", Description = "Audio, informatique et gadgets" },
            new Categorie { Id = 4, Nom = "Maison", Description = "Décoration et cuisine" }
        );
    }
}