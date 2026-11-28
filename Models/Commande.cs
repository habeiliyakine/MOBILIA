namespace MOBILIA.Models;
using System.ComponentModel.DataAnnotations.Schema;


public enum StatutCommande { EnAttente, Confirmee, Expediee, Livree }

public class Commande
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;      // ex: CMD-20261128-0001
    public DateTime DateCommande { get; set; } = DateTime.UtcNow;
    public StatutCommande Statut { get; set; } = StatutCommande.EnAttente;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }

    // Adresse de livraison, figée au moment de la commande
    public string NomComplet { get; set; } = string.Empty;
    public string Rue { get; set; } = string.Empty;
    public string Ville { get; set; } = string.Empty;
    public string CodePostal { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public List<LigneCommande> Lignes { get; set; } = new();
}