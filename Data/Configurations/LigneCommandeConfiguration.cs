using Boutique.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Boutique.Data.Configurations;

public class LigneCommandeConfiguration : IEntityTypeConfiguration<LigneCommande>
{
    public void Configure(EntityTypeBuilder<LigneCommande> builder)
    {
        builder.HasKey(l => new { l.CommandeId, l.ProduitId });

        builder.Property(l => l.PrixUnitaire)
               .HasPrecision(18, 2);

        builder.HasOne(l => l.Commande)
               .WithMany(c => c.Lignes)
               .HasForeignKey(l => l.CommandeId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.Produit)
               .WithMany(p => p.LignesCommande)
               .HasForeignKey(l => l.ProduitId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}