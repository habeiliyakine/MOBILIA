using Microsoft.EntityFrameworkCore;
using MOBILIA.Data;
using MOBILIA.Models;
using MOBILIA.ViewModels;

namespace MOBILIA.Services;

// Le panier est enregistré en base (tables Paniers et LignesPanier): un panier par utilisateur.
public class PanierService : IPanierService
{
    private readonly ApplicationDbContext _db;

    public PanierService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PanierViewModel> GetAsync(string userId)
    {
        var lignes = await _db.LignesPanier
            .AsNoTracking()
            .Where(l => l.Panier!.UserId == userId)
            .OrderBy(l => l.Id)
            .Select(l => new PanierLigneViewModel
            {
                LigneId = l.Id,
                ProduitId = l.ProduitId,
                Nom = l.Produit!.Nom,
                ImageUrl = l.Produit.Images
                    .OrderByDescending(i => i.EstPrincipale)
                    .Select(i => i.Url)
                    .FirstOrDefault(),
                PrixUnitaire = l.Produit.Prix,
                Quantite = l.Quantite,
                Stock = l.Produit.Stock
            })
            .ToListAsync();

        return new PanierViewModel { Lignes = lignes };
    }

    public async Task<int> CompteurAsync(string userId)
    {
        var total = await _db.LignesPanier
            .Where(l => l.Panier!.UserId == userId)
            .SumAsync(l => (int?)l.Quantite);
        return total ?? 0;
    }

    public async Task<string?> AjouterAsync(string userId, int produitId, int quantite)
    {
        if (quantite < 1) quantite = 1;

        var produit = await _db.Produits.FirstOrDefaultAsync(p => p.Id == produitId);
        if (produit == null) return "Produit introuvable.";
        if (produit.Stock <= 0) return "Ce produit est en rupture de stock.";

        var panier = await GetOuCreerPanierAsync(userId);
        var ligne = panier.Lignes.FirstOrDefault(l => l.ProduitId == produitId);

        string? message = null;
        var nouvelleQuantite = (ligne?.Quantite ?? 0) + quantite;
        if (nouvelleQuantite > produit.Stock)
        {
            nouvelleQuantite = produit.Stock;
            message = $"Quantité limitée au stock disponible ({produit.Stock}).";
        }

        if (ligne == null)
        {
            panier.Lignes.Add(new Lignepanier { ProduitId = produitId, Quantite = nouvelleQuantite });
        }
        else
        {
            ligne.Quantite = nouvelleQuantite;
        }

        panier.DateMiseAJour = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return message;
    }

    public async Task<string?> ModifierQuantiteAsync(string userId, int ligneId, int quantite)
    {
        var ligne = await TrouverLigneAsync(userId, ligneId);
        if (ligne == null) return "Article introuvable dans votre panier.";

        if (quantite <= 0)
        {
            _db.LignesPanier.Remove(ligne);
            await _db.SaveChangesAsync();
            return null;
        }

        string? message = null;
        var stock = ligne.Produit?.Stock ?? 0;
        if (quantite > stock)
        {
            quantite = stock;
            message = $"Quantité limitée au stock disponible ({stock}).";
        }

        ligne.Quantite = quantite;
        await _db.SaveChangesAsync();
        return message;
    }

    public async Task SupprimerAsync(string userId, int ligneId)
    {
        var ligne = await TrouverLigneAsync(userId, ligneId);
        if (ligne == null) return;

        _db.LignesPanier.Remove(ligne);
        await _db.SaveChangesAsync();
    }

    public async Task ViderAsync(string userId)
    {
        var lignes = await _db.LignesPanier
            .Where(l => l.Panier!.UserId == userId)
            .ToListAsync();

        _db.LignesPanier.RemoveRange(lignes);
        await _db.SaveChangesAsync();
    }

    // Récupère le panier de l'utilisateur, ou le crée s'il n'existe pas encore
    private async Task<Panier> GetOuCreerPanierAsync(string userId)
    {
        var panier = await _db.Paniers
            .Include(p => p.Lignes)
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (panier == null)
        {
            panier = new Panier { UserId = userId };
            _db.Paniers.Add(panier);
            await _db.SaveChangesAsync();
        }

        return panier;
    }

    // Une ligne n'est retrouvée que si elle appartient bien au panier de CET utilisateur
    private Task<Lignepanier?> TrouverLigneAsync(string userId, int ligneId)
    {
        return _db.LignesPanier
            .Include(l => l.Produit)
            .FirstOrDefaultAsync(l => l.Id == ligneId && l.Panier!.UserId == userId);
    }
}
