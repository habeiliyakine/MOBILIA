using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MOBILIA.Data;
using MOBILIA.Models;
using MOBILIA.ViewModels;

namespace MOBILIA.Controllers;

[Authorize]
public class CommandesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public CommandesController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // GET /Commandes/Checkout : formulaire pré-rempli avec l'adresse habituelle
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var panier = await ChargerPanierAsync(suivi: false);
        if (panier == null || panier.Lignes.Count == 0)
        {
            TempData["Erreur"] = "Votre panier est vide.";
            return RedirectToAction("Index", "Panier");
        }

        var user = await _userManager.GetUserAsync(User);
        var vm = new CheckoutViewModel
        {
            NomComplet = $"{user?.Prenom} {user?.Nom}".Trim(),
            Rue = user?.Rue ?? string.Empty,
            Ville = user?.Ville ?? string.Empty,
            CodePostal = user?.CodePostal ?? string.Empty,
            Telephone = user?.PhoneNumber ?? string.Empty,
            Panier = PanierViewModel.Depuis(panier)
        };
        return View(vm);
    }

    // POST /Commandes/Checkout : création de la commande dans une transaction
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel vm)
    {
        var panier = await ChargerPanierAsync(suivi: true);
        if (panier == null || panier.Lignes.Count == 0)
        {
            TempData["Erreur"] = "Votre panier est vide.";
            return RedirectToAction("Index", "Panier");
        }

        vm.Panier = PanierViewModel.Depuis(panier);
        if (!ModelState.IsValid) return View(vm);

        await using var tx = await _db.Database.BeginTransactionAsync();

        var commande = new Commande
        {
            Numero = await GenererNumeroAsync(),
            DateCommande = DateTime.UtcNow,
            Statut = StatutCommande.EnAttente,
            NomComplet = vm.NomComplet.Trim(),
            Rue = vm.Rue.Trim(),
            Ville = vm.Ville.Trim(),
            CodePostal = vm.CodePostal.Trim(),
            Telephone = vm.Telephone.Trim(),
            UserId = UserId
        };

        foreach (var l in panier.Lignes)
        {
            var produitId = l.ProduitId;
            var quantite = l.Quantite;

            // Décrémentation atomique du stock: UPDATE ... WHERE Stock >= quantité.
            // Si deux clients achètent le dernier exemplaire en même temps, un seul réussit.
            var modifies = await _db.Produits
                .Where(p => p.Id == produitId && p.Stock >= quantite)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - quantite));

            if (modifies == 0)
            {
                // On sort sans Commit: la transaction est annulée à la fin du bloc
                ModelState.AddModelError(string.Empty,
                    $"Stock insuffisant pour « {l.Produit!.Nom} ». Modifiez votre panier puis réessayez.");
                return View(vm);
            }

            commande.Lignes.Add(new LigneCommande
            {
                ProduitId = produitId,
                Quantite = quantite,
                PrixUnitaire = l.Produit!.Prix      // prix figé au moment de l'achat
            });
        }

        commande.Total = commande.Lignes.Sum(l => l.PrixUnitaire * l.Quantite);
        _db.Commandes.Add(commande);

        // Vidage du panier
        _db.LignesPanier.RemoveRange(panier.Lignes);
        panier.DateMiseAJour = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return RedirectToAction(nameof(Confirmation), new { id = commande.Id });
    }

    // GET /Commandes/Confirmation/5
    public async Task<IActionResult> Confirmation(int id)
    {
        var commande = await CommandeDeLUtilisateurAsync(id);
        return commande == null ? NotFound() : View(commande);
    }

    // GET /Commandes/MesCommandes
    public async Task<IActionResult> MesCommandes()
    {
        var commandes = await _db.Commandes.AsNoTracking()
            .Where(c => c.UserId == UserId)
            .OrderByDescending(c => c.DateCommande)
            .ToListAsync();
        return View(commandes);
    }

    // GET /Commandes/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var commande = await CommandeDeLUtilisateurAsync(id);
        return commande == null ? NotFound() : View(commande);
    }

    // ───────────── Méthodes privées ─────────────

    private Task<Panier?> ChargerPanierAsync(bool suivi)
    {
        var q = _db.Paniers
            .Include(p => p.Lignes).ThenInclude(l => l.Produit).ThenInclude(p => p!.Images)
            .AsQueryable();
        if (!suivi) q = q.AsNoTracking();
        return q.FirstOrDefaultAsync(p => p.UserId == UserId);
    }

    // Une commande n'est visible que par son propriétaire
    private Task<Commande?> CommandeDeLUtilisateurAsync(int id) =>
        _db.Commandes.AsNoTracking()
            .Include(c => c.Lignes).ThenInclude(l => l.Produit).ThenInclude(p => p!.Images)
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == UserId);

    // Format: CMD-20261204-0001 (le compteur repart à 0001 chaque jour)
    private async Task<string> GenererNumeroAsync()
    {
        var prefixe = $"CMD-{DateTime.UtcNow:yyyyMMdd}-";
        var dernier = await _db.Commandes
            .Where(c => c.Numero.StartsWith(prefixe))
            .OrderByDescending(c => c.Numero)
            .Select(c => c.Numero)
            .FirstOrDefaultAsync();

        var suivant = 1;
        if (dernier != null && int.TryParse(dernier[prefixe.Length..], out var n))
            suivant = n + 1;

        return $"{prefixe}{suivant:D4}";
    }
}
