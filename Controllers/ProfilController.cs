using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MOBILIA.Models;
using MOBILIA.Services;
using MOBILIA.ViewModels;

namespace MOBILIA.Controllers;

[Authorize]
public class ProfilController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly ICommandeService _commandes;

    public ProfilController(UserManager<ApplicationUser> users, ICommandeService commandes)
    {
        _users = users;
        _commandes = commandes;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Page de profil: modifier ses informations personnelles
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return Challenge();

        return View(new ProfilViewModel
        {
            Prenom = user.Prenom,
            Nom = user.Nom,
            Email = user.Email,
            Telephone = user.PhoneNumber,
            Rue = user.Rue,
            Ville = user.Ville,
            CodePostal = user.CodePostal
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfilViewModel vm)
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return Challenge();

        vm.Email = user.Email;   // l'e-mail n'est pas modifiable ici
        if (!ModelState.IsValid) return View(vm);

        user.Prenom = vm.Prenom;
        user.Nom = vm.Nom;
        user.PhoneNumber = vm.Telephone;
        user.Rue = vm.Rue;
        user.Ville = vm.Ville;
        user.CodePostal = vm.CodePostal;

        var resultat = await _users.UpdateAsync(user);
        if (!resultat.Succeeded)
        {
            foreach (var e in resultat.Errors) ModelState.AddModelError(string.Empty, e.Description);
            return View(vm);
        }

        TempData["Succes"] = "Vos informations ont été mises à jour.";
        return RedirectToAction(nameof(Index));
    }

    // Historique des commandes
    public async Task<IActionResult> Historique()
    {
        var commandes = await _commandes.GetCommandesAsync(UserId);
        return View(commandes);
    }

    // Détail d'une commande de l'historique
    public async Task<IActionResult> DetailCommande(int id)
    {
        var commande = await _commandes.GetCommandeAsync(UserId, id);
        if (commande == null) return NotFound();
        return View(commande);
    }
}
