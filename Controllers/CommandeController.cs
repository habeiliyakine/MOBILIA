using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MOBILIA.Models;
using MOBILIA.Services;
using MOBILIA.ViewModels;

namespace MOBILIA.Controllers;

[Authorize]
public class CommandeController : Controller
{
    private readonly IPanierService _panier;
    private readonly ICommandeService _commandes;
    private readonly UserManager<ApplicationUser> _users;

    public CommandeController(IPanierService panier, ICommandeService commandes, UserManager<ApplicationUser> users)
    {
        _panier = panier;
        _commandes = commandes;
        _users = users;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Page de validation: formulaire d'expédition pré-rempli avec le profil du client
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var panier = await _panier.GetAsync(UserId);
        if (panier.EstVide)
        {
            TempData["Erreur"] = "Votre panier est vide.";
            return RedirectToAction("Index", "Panier");
        }

        var user = await _users.GetUserAsync(User);
        var vm = new CheckoutViewModel
        {
            NomComplet = $"{user?.Prenom} {user?.Nom}".Trim(),
            Rue = user?.Rue ?? string.Empty,
            Ville = user?.Ville ?? string.Empty,
            CodePostal = user?.CodePostal ?? string.Empty,
            Telephone = user?.PhoneNumber ?? string.Empty,
            Panier = panier
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel vm)
    {
        vm.Panier = await _panier.GetAsync(UserId);
        if (vm.Panier.EstVide)
        {
            TempData["Erreur"] = "Votre panier est vide.";
            return RedirectToAction("Index", "Panier");
        }

        if (!ModelState.IsValid) return View(vm);

        var (commande, erreur) = await _commandes.CreerDepuisPanierAsync(UserId, vm);
        if (commande == null)
        {
            ModelState.AddModelError(string.Empty, erreur ?? "La commande n'a pas pu être validée.");
            return View(vm);
        }

        return RedirectToAction(nameof(Confirmation), new { id = commande.Id });
    }

    // Confirmation avec le numéro de commande
    public async Task<IActionResult> Confirmation(int id)
    {
        var commande = await _commandes.GetCommandeAsync(UserId, id);
        if (commande == null) return NotFound();
        return View(commande);
    }
}
