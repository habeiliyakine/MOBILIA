using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MOBILIA.Models;

namespace MOBILIA.ViewModels;

// ───────────── Accueil ─────────────
public class HomeViewModel
{
    public List<Produit> Populaires { get; set; } = new();
    public List<Categorie> Categories { get; set; } = new();
}

// ───────────── Liste des produits (filtres + résultats) ─────────────
public class ProduitsIndexViewModel
{
    // Filtres: liés à la query string (?Recherche=...&CategorieId=...)
    public string? Recherche { get; set; }
    public int? CategorieId { get; set; }
    public decimal? PrixMin { get; set; }
    public decimal? PrixMax { get; set; }
    public string? Tri { get; set; }          // prix_asc | prix_desc | popularite | nom
    public int Page { get; set; } = 1;

    // Filtre « Ça rentre chez moi »: dimensions maximales de l'espace disponible
    public int? LargeurMax { get; set; }
    public int? ProfondeurMax { get; set; }
    public int? HauteurMax { get; set; }

    // Résultats: remplis par le contrôleur, jamais par l'utilisateur
    [BindNever] public List<Produit> Produits { get; set; } = new();
    [BindNever] public List<Categorie> Categories { get; set; } = new();
    [BindNever] public int TotalResultats { get; set; }
    [BindNever] public int TotalPages { get; set; }

    public bool FiltreDimensionsActif =>
        LargeurMax.HasValue || ProfondeurMax.HasValue || HauteurMax.HasValue;
}

// ───────────── Détail d'un produit ─────────────
public class ProduitDetailsViewModel
{
    public Produit Produit { get; set; } = null!;
    public bool ModeleDisponible => !string.IsNullOrWhiteSpace(Produit.ModeleUrl);

    // « Complétez le look »
    public List<Produit> Look { get; set; } = new();
}

// ───────────── Panier ─────────────
public class PanierLigneViewModel
{
    public int LigneId { get; set; }
    public int ProduitId { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal PrixUnitaire { get; set; }
    public int Quantite { get; set; }
    public int Stock { get; set; }
    public decimal SousTotal => PrixUnitaire * Quantite;
}

public class PanierViewModel
{
    public List<PanierLigneViewModel> Lignes { get; set; } = new();
    public decimal Total => Lignes.Sum(l => l.SousTotal);
    public int NombreArticles => Lignes.Sum(l => l.Quantite);
    public bool EstVide => Lignes.Count == 0;

    // Construit le ViewModel à partir d'un panier chargé avec Lignes > Produit > Images
    public static PanierViewModel Depuis(Panier? panier)
    {
        var vm = new PanierViewModel();
        if (panier == null) return vm;

        foreach (var l in panier.Lignes.OrderBy(l => l.Id))
        {
            if (l.Produit == null) continue;
            var image = l.Produit.Images.FirstOrDefault(i => i.EstPrincipale)
                        ?? l.Produit.Images.FirstOrDefault();
            vm.Lignes.Add(new PanierLigneViewModel
            {
                LigneId = l.Id,
                ProduitId = l.ProduitId,
                Nom = l.Produit.Nom,
                ImageUrl = image?.Url,
                PrixUnitaire = l.Produit.Prix,
                Quantite = l.Quantite,
                Stock = l.Produit.Stock
            });
        }
        return vm;
    }
}

// ───────────── Passage de commande ─────────────
public class CheckoutViewModel
{
    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Nom complet")]
    public string NomComplet { get; set; } = string.Empty;

    [Required(ErrorMessage = "La rue est obligatoire.")]
    [StringLength(200)]
    public string Rue { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ville est obligatoire.")]
    [StringLength(100)]
    public string Ville { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le code postal est obligatoire.")]
    [StringLength(10)]
    [Display(Name = "Code postal")]
    public string CodePostal { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le téléphone est obligatoire.")]
    [Phone(ErrorMessage = "Numéro de téléphone invalide.")]
    [StringLength(20)]
    [Display(Name = "Téléphone")]
    public string Telephone { get; set; } = string.Empty;

    // Récapitulatif: toujours recalculé côté serveur, jamais lu depuis le formulaire
    [BindNever] public PanierViewModel Panier { get; set; } = new();
}
