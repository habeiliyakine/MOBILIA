namespace MOBILIA.Models;
using System.ComponentModel.DataAnnotations.Schema;



public class LigneCommande
{
    public int Id { get; set; }
    public int Quantite { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PrixUnitaire { get; set; }    // prix figé au moment de l'achat

    public int CommandeId { get; set; }
    public Commande? Commande { get; set; }

    public int ProduitId { get; set; }
    public Produit? Produit { get; set; }
}