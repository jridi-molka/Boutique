using Boutique.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Boutique.Data.Configurations;

public class CommandeConfiguration : IEntityTypeConfiguration<Commande>
{
    public void Configure(EntityTypeBuilder<Commande> builder)
    {
        builder.Property(c => c.Total)
               .HasPrecision(18, 2);

        builder.Property(c => c.AdresseLivraison)
               .IsRequired()
               .HasMaxLength(300);

        // L'enum est stocké en texte ("Payee") au lieu d'un nombre (1)
        builder.Property(c => c.Statut)
               .HasConversion<string>()
               .HasMaxLength(20);

        // Relation 1-N : un client a plusieurs commandes
        builder.HasOne(c => c.Client)
               .WithMany(u => u.Commandes)
               .HasForeignKey(c => c.ClientId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}