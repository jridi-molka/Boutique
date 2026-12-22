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
    }
}