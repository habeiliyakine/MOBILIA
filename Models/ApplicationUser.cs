namespace MOBILIA.Models;
using Microsoft.AspNetCore.Identity;


public class ApplicationUser : IdentityUser
{
    public string Prenom { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public DateTime DateInscription { get; set; } = DateTime.UtcNow;

    // Adresse habituelle: sert à pré-remplir le formulaire de commande
    public string? Rue { get; set; }
    public string? Ville { get; set; }
    public string? CodePostal { get; set; }

    public List<Commande> Commandes { get; set; } = new(); }
