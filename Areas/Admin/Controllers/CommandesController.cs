using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MOBILIA.Data;
using MOBILIA.Helpers;
using MOBILIA.Models;

namespace MOBILIA.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CommandesController : Controller
{
    private readonly ApplicationDbContext _db;
    public CommandesController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var commandes = await _db.Commandes.Include(c => c.User)
            .OrderByDescending(c => c.DateCommande).ToListAsync();
        return View(commandes);
    }

    public async Task<IActionResult> Details(int id)
    {
        var commande = await _db.Commandes
            .Include(c => c.User)
            .Include(c => c.Lignes).ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (commande == null) return NotFound();
        return View(commande);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangerStatut(int id, StatutCommande statut)
    {
        var commande = await _db.Commandes.FindAsync(id);
        if (commande == null) return NotFound();
        commande.Statut = statut;
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Commande {commande.Numero} : statut « {statut.Libelle()} ».";
        return RedirectToAction(nameof(Details), new { id });
    }
}
