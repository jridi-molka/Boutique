using Boutique.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Boutique.Data.Configurations;

public class LignePanierConfiguration : IEntityTypeConfiguration<LignePanier>
{
    public void Configure(EntityTypeBuilder<LignePanier> builder)
    {
        // Clé composée : le couple (PanierId, ProduitId)
        builder.HasKey(l => new { l.PanierId, l.ProduitId });

        builder.HasOne(l => l.Panier)
               .WithMany(p => p.Lignes)
               .HasForeignKey(l => l.PanierId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.Produit)
               .WithMany(p => p.LignesPanier)
               .HasForeignKey(l => l.ProduitId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}