using System.ComponentModel.DataAnnotations;

namespace MOBILIA.ViewModels;

public class ProfilViewModel
{
    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    // Affiché en lecture seule (non modifiable)
    public string? Email { get; set; }

    [RegularExpression(@"^[0-9+ ]{8,15}$", ErrorMessage = "Numéro de téléphone invalide.")]
    [Display(Name = "Téléphone")]
    public string? Telephone { get; set; }

    [Display(Name = "Adresse")]
    public string? Rue { get; set; }

    [Display(Name = "Ville")]
    public string? Ville { get; set; }

    [RegularExpression(@"^\d{4,5}$", ErrorMessage = "Code postal invalide (4 ou 5 chiffres).")]
    [Display(Name = "Code postal")]
    public string? CodePostal { get; set; }
}
