using MOBILIA.Models;

namespace MOBILIA.ViewModels;

public class HomeViewModel
{
    public List<Produit> Populaires { get; set; } = new();
    public List<Produit> Nouveautes { get; set; } = new();
    public List<Categorie> Categories { get; set; } = new();
}
