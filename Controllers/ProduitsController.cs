using Microsoft.AspNetCore.Mvc;
using MOBILIA.Services;
using MOBILIA.ViewModels;

namespace MOBILIA.Controllers;

public class ProduitsController : Controller
{
    private readonly IProduitService _produits;

    public ProduitsController(IProduitService produits)
    {
        _produits = produits;
    }

    // GET /Produits?CategorieId=1&PrixMax=500&Tri=prix_asc&Page=2
    public async Task<IActionResult> Index([FromQuery] ProduitFiltre filtre)
    {
        if (string.IsNullOrWhiteSpace(filtre.Tri)) filtre.Tri = "populaire";

        var vm = new CatalogueViewModel
        {
            Filtre = filtre,
            Resultats = await _produits.RechercherAsync(filtre),
            Categories = await _produits.CategoriesAsync(),
            Styles = await _produits.StylesAsync(),
            Couleurs = await _produits.CouleursAsync(),
            Matieres = await _produits.MatieresAsync()
        };
        return View(vm);
    }

    // GET /Produits/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var produit = await _produits.GetAsync(id);
        if (produit == null) return NotFound();

        var vm = new ProduitDetailViewModel
        {
            Produit = produit,
            CompleterLeLook = await _produits.CompleterLeLookAsync(produit)
        };
        return View(vm);
    }
}
