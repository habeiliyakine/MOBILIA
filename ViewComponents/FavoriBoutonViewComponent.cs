using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MOBILIA.Data;

namespace MOBILIA.ViewComponents;

// Petit cœur « favori » réutilisable (carte produit + page détail).
public class FavoriBoutonViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _db;
    public FavoriBoutonViewComponent(ApplicationDbContext db) => _db = db;

    public async Task<IViewComponentResult> InvokeAsync(int produitId)
    {
        var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        var estFavori = !string.IsNullOrEmpty(userId)
            && await _db.Favoris.AnyAsync(f => f.UserId == userId && f.ProduitId == produitId);
        ViewData["ProduitId"] = produitId;
        return View(estFavori);
    }
}
