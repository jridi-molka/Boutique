using System.ComponentModel.DataAnnotations;

namespace Boutique.ViewModels;

public class PasserCommandeViewModel
{
    [Required(ErrorMessage = "L'adresse est obligatoire")]
    [StringLength(200)]
    [Display(Name = "Adresse de livraison")]
    public string Adresse { get; set; } = string.Empty;
}

public class CommandeViewModel
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Statut { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public string Adresse { get; set; } = string.Empty;
    public List<string> Articles { get; set; } = new();
    public string Client { get; set; } = string.Empty;
}