using System.Globalization;
using MOBILIA.Models;

namespace MOBILIA.Helpers;

// Petites méthodes utilitaires pour afficher les données dans les vues.
public static class AffichageExtensions
{
    private static readonly CultureInfo Fr = new("fr-FR");

    // 1290 -> "1 290 DT"
    public static string Dt(this decimal montant)
    {
        var format = montant % 1 == 0 ? "N0" : "N2";
        return montant.ToString(format, Fr) + " DT";
    }

    // Image principale d'un produit (ou une image par défaut s'il n'en a pas)
    public static string ImageUrl(this Produit produit)
    {
        return produit.Images
            .OrderByDescending(i => i.EstPrincipale)
            .Select(i => i.Url)
            .FirstOrDefault() ?? "/images/produits/placeholder.svg";
    }

    public static string Libelle(this StatutCommande statut) => statut switch
    {
        StatutCommande.EnAttente => "En attente",
        StatutCommande.Confirmee => "Confirmée",
        StatutCommande.Expediee => "Expédiée",
        StatutCommande.Livree => "Livrée",
        _ => statut.ToString()
    };

    // Classe Bootstrap pour colorer le badge du statut
    public static string CouleurBadge(this StatutCommande statut) => statut switch
    {
        StatutCommande.EnAttente => "bg-secondary",
        StatutCommande.Confirmee => "bg-primary",
        StatutCommande.Expediee => "bg-warning text-dark",
        StatutCommande.Livree => "bg-success",
        _ => "bg-secondary"
    };
}
