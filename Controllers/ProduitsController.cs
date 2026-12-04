using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MOBILIA.Data;
using MOBILIA.Models;
using MOBILIA.ViewModels;

namespace MOBILIA.Controllers;

public class ProduitsController : Controller
{
    private const int TaillePage = 12;
    private readonly ApplicationDbContext _db;

    public ProduitsController(ApplicationDbContext db) => _db = db;

    // GET /Produits?Recherche=table&CategorieId=2&LargeurMax=120&Tri=prix_asc
    public async Task<IActionResult> Index(ProduitsIndexViewModel vm)
    {
        var q = _db.Produits.AsNoTracking().AsQueryable();

        // ── Filtres classiques ──
        if (!string.IsNullOrWhiteSpace(vm.Recherche))
        {
            var mot = vm.Recherche.Trim();
            q = q.Where(p => p.Nom.Contains(mot) || p.Description.Contains(mot)
                          || p.Style.Contains(mot) || p.Couleur.Contains(mot)
                          || p.Matiere.Contains(mot));
        }
        if (vm.CategorieId.HasValue)
            q = q.Where(p => p.CategorieId == vm.CategorieId.Value);
        if (vm.PrixMin.HasValue)
            q = q.Where(p => p.Prix >= vm.PrixMin.Value);
        if (vm.PrixMax.HasValue)
            q = q.Where(p => p.Prix <= vm.PrixMax.Value);

        // ── Filtre « Ça rentre chez moi » ──
        if (vm.LargeurMax.HasValue)
            q = q.Where(p => p.LargeurCm <= vm.LargeurMax.Value);
        if (vm.ProfondeurMax.HasValue)
            q = q.Where(p => p.ProfondeurCm <= vm.ProfondeurMax.Value);
        if (vm.HauteurMax.HasValue)
            q = q.Where(p => p.HauteurCm <= vm.HauteurMax.Value);

        // ── Tri (ThenBy Id = ordre stable pour la pagination) ──
        q = vm.Tri switch
        {
            "prix_asc"   => q.OrderBy(p => p.Prix).ThenBy(p => p.Id),
            "prix_desc"  => q.OrderByDescending(p => p.Prix).ThenBy(p => p.Id),
            "nom"        => q.OrderBy(p => p.Nom).ThenBy(p => p.Id),
            _            => q.OrderByDescending(p => p.Popularite).ThenBy(p => p.Id)
        };

        // ── Pagination ──
        vm.TotalResultats = await q.CountAsync();
        vm.TotalPages = Math.Max(1, (int)Math.Ceiling(vm.TotalResultats / (double)TaillePage));
        vm.Page = Math.Clamp(vm.Page, 1, vm.TotalPages);

        vm.Produits = await q
            .Include(p => p.Images)
            .Include(p => p.Categorie)
            .Skip((vm.Page - 1) * TaillePage)
            .Take(TaillePage)
            .ToListAsync();

        vm.Categories = await _db.Categories.AsNoTracking().OrderBy(c => c.Nom).ToListAsync();

        return View(vm);
    }

    // GET /Produits/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var produit = await _db.Produits.AsNoTracking()
            .Include(p => p.Images)
            .Include(p => p.Categorie)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (produit == null) return NotFound();

        var vm = new ProduitDetailsViewModel
        {
            Produit = produit,
            Look = await CompleterLeLookAsync(produit)
        };
        return View(vm);
    }

    // « Complétez le look »: on cherche des produits d'AUTRES catégories qui vont avec
    // (même style, même pièce, couleur ou matière assortie), un seul par catégorie.
    private async Task<List<Produit>> CompleterLeLookAsync(Produit p)
    {
        var candidats = await _db.Produits.AsNoTracking()
            .Include(x => x.Images)
            .Where(x => x.Id != p.Id
                     && x.CategorieId != p.CategorieId
                     && x.Stock > 0
                     && (x.Style == p.Style || x.PieceCible == p.PieceCible))
            .ToListAsync();

        return candidats
            .Select(x => new
            {
                Produit = x,
                Score = (Egal(x.Style, p.Style) ? 2 : 0)
                      + (Egal(x.PieceCible, p.PieceCible) ? 2 : 0)
                      + (Egal(x.Couleur, p.Couleur) ? 1 : 0)
                      + (Egal(x.Matiere, p.Matiere) ? 1 : 0)
            })
            .Where(a => a.Score > 0)
            .GroupBy(a => a.Produit.CategorieId)
            .Select(g => g.OrderByDescending(a => a.Score)
                          .ThenByDescending(a => a.Produit.Popularite)
                          .First())
            .OrderByDescending(a => a.Score)
            .Take(4)
            .Select(a => a.Produit)
            .ToList();
    }

    private static bool Egal(string? a, string? b) =>
        !string.IsNullOrWhiteSpace(a) && string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
}
