using MOBILIA.Models;

namespace MOBILIA.ViewModels;

public class CatalogueViewModel
{
    public ProduitFiltre Filtre { get; set; } = new();
    public PagedResult<Produit> Resultats { get; set; } = new();

    // Listes pour remplir les menus déroulants des filtres
    public List<Categorie> Categories { get; set; } = new();
    public List<string> Styles { get; set; } = new();
    public List<string> Couleurs { get; set; } = new();
    public List<string> Matieres { get; set; } = new();
}
