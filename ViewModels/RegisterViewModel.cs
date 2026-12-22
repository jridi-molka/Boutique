using System.ComponentModel.DataAnnotations;

namespace Boutique.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(50)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire")]
    [StringLength(50)]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Adresse { get; set; }

    [Required(ErrorMessage = "L'email est obligatoire")]
    [EmailAddress(ErrorMessage = "Email invalide")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Au moins 6 caractères")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string MotDePasse { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Compare(nameof(MotDePasse), ErrorMessage = "Les mots de passe sont différents")]
    [Display(Name = "Confirmer le mot de passe")]
    public string Confirmation { get; set; } = string.Empty;
}