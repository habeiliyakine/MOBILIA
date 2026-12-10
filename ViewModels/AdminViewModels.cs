using System.ComponentModel.DataAnnotations;
using MOBILIA.Models;

namespace MOBILIA.ViewModels;

public class AdminDashboardViewModel
{
    public int NbProduits { get; set; }
    public int NbCommandes { get; set; }
    public int NbClients { get; set; }
    public decimal ChiffreAffaires { get; set; }
    public List<Produit> StockFaible { get; set; } = new();
    public List<Commande> DernieresCommandes { get; set; } = new();
}

public class AdminProduitFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(120)]
    public string? Nom { get; set; }

    [Required(ErrorMessage = "La description est obligatoire.")]
    public string? Description { get; set; }

    [Range(1, 1000000, ErrorMessage = "Prix invalide.")]
    public int Prix { get; set; }

    [Range(0, 100000, ErrorMessage = "Stock invalide.")]
    public int Stock { get; set; }

    [Range(1, 1000, ErrorMessage = "Largeur invalide.")]
    public int LargeurCm { get; set; }
    [Range(1, 1000, ErrorMessage = "Profondeur invalide.")]
    public int ProfondeurCm { get; set; }
    [Range(1, 1000, ErrorMessage = "Hauteur invalide.")]
    public int HauteurCm { get; set; }

    [Required(ErrorMessage = "Le style est obligatoire.")]
    public string? Style { get; set; }
    [Required(ErrorMessage = "La matière est obligatoire.")]
    public string? Matiere { get; set; }
    [Required(ErrorMessage = "La couleur est obligatoire.")]
    public string? Couleur { get; set; }
    [Required(ErrorMessage = "La pièce cible est obligatoire.")]
    public string? PieceCible { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choisissez une catégorie.")]
    public int CategorieId { get; set; }

    // Fichiers envoyés (facultatifs)
    public IFormFile? Photo { get; set; }
    public IFormFile? Modele3D { get; set; }

    // Pour l'affichage uniquement
    public string? ModeleUrl { get; set; }
    public List<ImageProduit> ImagesExistantes { get; set; } = new();
    public List<Categorie> Categories { get; set; } = new();
}
