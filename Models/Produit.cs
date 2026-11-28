namespace MOBILIA.Models;
using System.ComponentModel.DataAnnotations.Schema;



public class Produit
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Prix { get; set; }
    public int Stock { get; set; }
    public int Popularite { get; set; }

    // Innovation: filtre « Ça rentre chez moi »
    public int LargeurCm { get; set; }
    public int ProfondeurCm { get; set; }
    public int HauteurCm { get; set; }

    // Innovation: « Complétez le look »
    public string Style { get; set; } = string.Empty;
    public string Matiere { get; set; } = string.Empty;
    public string Couleur { get; set; } = string.Empty;
    public string PieceCible { get; set; } = string.Empty;

    // Innovation: vue 3D / AR (chemin du fichier .glb, facultatif)
    public string? ModeleUrl { get; set; }

    public int CategorieId { get; set; }
    public Categorie? Categorie { get; set; }
    public List<ImageProduit> Images { get; set; } = new();
}
