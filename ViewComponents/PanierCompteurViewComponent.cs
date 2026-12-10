using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using MOBILIA.Services;

namespace MOBILIA.ViewComponents;

// Petit bloc réutilisable: affiche le nombre d'articles du panier dans le menu.
public class PanierCompteurViewComponent : ViewComponent
{
    private readonly IPanierService _panier;

    public PanierCompteurViewComponent(IPanierService panier)
    {
        _panier = panier;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        var nombre = string.IsNullOrEmpty(userId) ? 0 : await _panier.CompteurAsync(userId);
        return View(nombre);
    }
}
