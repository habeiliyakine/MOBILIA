namespace MOBILIA.Models;

// Un client peut mettre un produit en favori (une seule fois par produit).
public class Favori
{
    public int Id { get; set; }
    public DateTime DateAjout { get; set; } = DateTime.UtcNow;

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int ProduitId { get; set; }
    public Produit? Produit { get; set; }
}
