using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MOBILIA.ViewModels;

// Formulaire d'expédition de la page de validation de commande
public class CheckoutViewModel
{
    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    [Display(Name = "Nom complet")]
    public string NomComplet { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse est obligatoire.")]
    [Display(Name = "Adresse")]
    public string Rue { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ville est obligatoire.")]
    [Display(Name = "Ville")]
    public string Ville { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le code postal est obligatoire.")]
    [RegularExpression(@"^\d{4,5}$", ErrorMessage = "Code postal invalide (4 ou 5 chiffres).")]
    [Display(Name = "Code postal")]
    public string CodePostal { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le téléphone est obligatoire.")]
    [RegularExpression(@"^[0-9+ ]{8,15}$", ErrorMessage = "Numéro de téléphone invalide.")]
    [Display(Name = "Téléphone")]
    public string Telephone { get; set; } = string.Empty;

    // Récapitulatif du panier (affiché à côté du formulaire, pas saisi par l'utilisateur)
    [ValidateNever]
    public PanierViewModel Panier { get; set; } = new();
}
