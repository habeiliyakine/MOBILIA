using Microsoft.AspNetCore.Routing;

namespace MOBILIA.ViewModels;

// Tous les critères de recherche du catalogue (lus depuis l'URL: /Produits?CategorieId=2&PrixMax=500...)
public class ProduitFiltre
{
    public string? Q { get; set; }                 // mot-clé
    public int? CategorieId { get; set; }
    public int? PrixMin { get; set; }
    public int? PrixMax { get; set; }
    public string? Style { get; set; }
    public string? Couleur { get; set; }
    public string? Matiere { get; set; }

    // Innovation « Ça rentre chez moi »: l'espace disponible chez le client (en cm)
    public int? LargeurMax { get; set; }
    public int? ProfondeurMax { get; set; }
    public int? HauteurMax { get; set; }

    public string? Tri { get; set; } = "populaire"; // populaire | prix_asc | prix_desc | nom | nouveau
    public int Page { get; set; } = 1;

    public bool FiltreDimensionsActif =>
        LargeurMax.HasValue || ProfondeurMax.HasValue || HauteurMax.HasValue;

    // Construit les paramètres d'URL pour changer de page en gardant les filtres
    public RouteValueDictionary ToRoute(int page)
    {
        var d = new RouteValueDictionary();
        if (!string.IsNullOrWhiteSpace(Q)) d["Q"] = Q;
        if (CategorieId.HasValue) d["CategorieId"] = CategorieId.Value;
        if (PrixMin.HasValue) d["PrixMin"] = PrixMin.Value;
        if (PrixMax.HasValue) d["PrixMax"] = PrixMax.Value;
        if (!string.IsNullOrWhiteSpace(Style)) d["Style"] = Style;
        if (!string.IsNullOrWhiteSpace(Couleur)) d["Couleur"] = Couleur;
        if (!string.IsNullOrWhiteSpace(Matiere)) d["Matiere"] = Matiere;
        if (LargeurMax.HasValue) d["LargeurMax"] = LargeurMax.Value;
        if (ProfondeurMax.HasValue) d["ProfondeurMax"] = ProfondeurMax.Value;
        if (HauteurMax.HasValue) d["HauteurMax"] = HauteurMax.Value;
        if (!string.IsNullOrWhiteSpace(Tri)) d["Tri"] = Tri;
        d["Page"] = page;
        return d;
    }
}
