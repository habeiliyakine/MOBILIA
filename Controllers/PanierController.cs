using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MOBILIA.Data;
using MOBILIA.Models;
using MOBILIA.ViewModels;

namespace MOBILIA.Controllers;

[Authorize]
public class PanierController : Controller
{
    private readonly ApplicationDbContext _db;

    public PanierController(ApplicationDbContext db) => _db = db;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // GET /Panier
    public async Task<IActionResult> Index()
    {
        var panier = await _db.Paniers.AsNoTracking()
            .Include(p => p.Lignes).ThenInclude(l => l.Produit).ThenInclude(p => p!.Images)
            .FirstOrDefaultAsync(p => p.UserId == UserId);

        return View(PanierViewModel.Depuis(panier));
    }

    // POST /Panier/Ajouter
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ajouter(int produitId, int quantite = 1)
    {
        if (quantite < 1) quantite = 1;

        var produit = await _db.Produits.FindAsync(produitId);
        if (produit == null) return NotFound();

        var panier = await _db.Paniers.Include(p => p.Lignes)
            .FirstOrDefaultAsync(p => p.UserId == UserId);
        if (panier == null)
        {
            panier = new Panier { UserId = UserId };
            _db.Paniers.Add(panier);
        }

        // Index unique (PanierId, ProduitId): si la ligne existe, on augmente la quantité
        var ligne = panier.Lignes.FirstOrDefault(l => l.ProduitId == produitId);
        var nouvelleQuantite = (ligne?.Quantite ?? 0) + quantite;

        if (nouvelleQuantite > produit.Stock)
        {
            TempData["Erreur"] = produit.Stock <= 0
                ? $"« {produit.Nom} » est en rupture de stock."
                : $"Stock insuffisant : il reste {produit.Stock} exemplaire(s) de « {produit.Nom} ».";
            return RedirectToAction("Details", "Produits", new { id = produitId });
        }

        if (ligne == null)
            panier.Lignes.Add(new Lignepanier { ProduitId = produitId, Quantite = nouvelleQuantite });
        else
            ligne.Quantite = nouvelleQuantite;

        panier.DateMiseAJour = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Succes"] = $"« {produit.Nom} » a été ajouté au panier.";
        return RedirectToAction(nameof(Index));
    }

    // POST /Panier/ModifierQuantite
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ModifierQuantite(int ligneId, int quantite)
    {
        var ligne = await TrouverLigneAsync(ligneId);
        if (ligne == null) return NotFound();

        if (quantite <= 0)
        {
            _db.LignesPanier.Remove(ligne);
        }
        else if (quantite > ligne.Produit!.Stock)
        {
            TempData["Erreur"] = $"Stock insuffisant : il reste {ligne.Produit.Stock} exemplaire(s) de « {ligne.Produit.Nom} ».";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            ligne.Quantite = quantite;
        }

        ligne.Panier!.DateMiseAJour = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // POST /Panier/Supprimer
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Supprimer(int ligneId)
    {
        var ligne = await TrouverLigneAsync(ligneId);
        if (ligne == null) return NotFound();

        ligne.Panier!.DateMiseAJour = DateTime.UtcNow;
        _db.LignesPanier.Remove(ligne);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // POST /Panier/Vider
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Vider()
    {
        var panier = await _db.Paniers.Include(p => p.Lignes)
            .FirstOrDefaultAsync(p => p.UserId == UserId);

        if (panier != null)
        {
            _db.LignesPanier.RemoveRange(panier.Lignes);
            panier.DateMiseAJour = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    // Ne retourne la ligne que si elle appartient bien au panier de l'utilisateur connecté
    private Task<Lignepanier?> TrouverLigneAsync(int ligneId) =>
        _db.LignesPanier
            .Include(l => l.Panier)
            .Include(l => l.Produit)
            .FirstOrDefaultAsync(l => l.Id == ligneId && l.Panier!.UserId == UserId);
}
