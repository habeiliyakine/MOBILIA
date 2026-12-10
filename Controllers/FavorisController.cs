using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MOBILIA.Data;
using MOBILIA.Models;

namespace MOBILIA.Controllers;

[Authorize]
public class FavorisController : Controller
{
    private readonly ApplicationDbContext _db;
    public FavorisController(ApplicationDbContext db) => _db = db;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var produits = await _db.Produits
            .Include(p => p.Categorie)
            .Include(p => p.Images)
            .Where(p => _db.Favoris.Any(f => f.UserId == UserId && f.ProduitId == p.Id))
            .OrderBy(p => p.Nom)
            .ToListAsync();
        return View(produits);
    }

    // Ajoute le produit aux favoris, ou le retire s'il y est déjà.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Basculer(int produitId, string? returnUrl = null)
    {
        var existant = await _db.Favoris.FirstOrDefaultAsync(f => f.UserId == UserId && f.ProduitId == produitId);
        if (existant != null)
        {
            _db.Favoris.Remove(existant);
        }
        else if (await _db.Produits.AnyAsync(p => p.Id == produitId))
        {
            _db.Favoris.Add(new Favori { UserId = UserId, ProduitId = produitId });
        }
        await _db.SaveChangesAsync();

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);
        return RedirectToAction(nameof(Index));
    }
}
