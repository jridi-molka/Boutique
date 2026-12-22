using Boutique.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Boutique.Data.Configurations;

public class PanierConfiguration : IEntityTypeConfiguration<Panier>
{
    public void Configure(EntityTypeBuilder<Panier> builder)
    {
        // Relation 1-1 : un client a un seul panier
        builder.HasOne(p => p.Client)
               .WithOne(u => u.Panier)
               .HasForeignKey<Panier>(p => p.ClientId)
               .OnDelete(DeleteBehavior.Cascade);

        // Un seul panier par client
        builder.HasIndex(p => p.ClientId).IsUnique();
    }
}