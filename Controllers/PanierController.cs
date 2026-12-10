using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MOBILIA.Services;

namespace MOBILIA.Controllers;

[Authorize]   // il faut être connecté pour utiliser le panier
public class PanierController : Controller
{
    private readonly IPanierService _panier;

    public PanierController(IPanierService panier)
    {
        _panier = panier;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var vm = await _panier.GetAsync(UserId);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ajouter(int produitId, int quantite = 1, string? returnUrl = null)
    {
        var message = await _panier.AjouterAsync(UserId, produitId, quantite);

        if (message == null)
            TempData["Succes"] = "Produit ajouté au panier.";
        else
            TempData["Erreur"] = message;

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Modifier(int ligneId, int quantite)
    {
        var message = await _panier.ModifierQuantiteAsync(UserId, ligneId, quantite);
        if (message != null) TempData["Erreur"] = message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Supprimer(int ligneId)
    {
        await _panier.SupprimerAsync(UserId, ligneId);
        TempData["Succes"] = "Article retiré du panier.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Vider()
    {
        await _panier.ViderAsync(UserId);
        TempData["Succes"] = "Votre panier a été vidé.";
        return RedirectToAction(nameof(Index));
    }
}
