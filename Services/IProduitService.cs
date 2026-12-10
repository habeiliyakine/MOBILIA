using MOBILIA.Models;
using MOBILIA.ViewModels;

namespace MOBILIA.Services;

public interface IProduitService
{
    Task<PagedResult<Produit>> RechercherAsync(ProduitFiltre filtre, int taillePage = 9);
    Task<Produit?> GetAsync(int id);
    Task<List<Produit>> CompleterLeLookAsync(Produit produit, int nombre = 4);
    Task<List<Produit>> PopulairesAsync(int nombre);
    Task<List<Produit>> NouveautesAsync(int nombre);
    Task<List<Categorie>> CategoriesAsync();
    Task<List<string>> StylesAsync();
    Task<List<string>> CouleursAsync();
    Task<List<string>> MatieresAsync();
    Task<List<string>> PiecesAsync();
}
