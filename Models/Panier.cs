namespace Boutique.Models;

public class Panier
{
    public int Id { get; set; }

    // Clé étrangère vers le client : string, car l'Id d'IdentityUser est un texte
    public string ClientId { get; set; } = string.Empty;

    // Propriété de navigation : le client propriétaire du panier
    public ApplicationUser? Client { get; set; }

    public DateTime DateCreation { get; set; } = DateTime.Now;

    public ICollection<LignePanier> Lignes { get; set; } = new List<LignePanier>();
}