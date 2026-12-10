using Microsoft.AspNetCore.Mvc;
using MOBILIA.Services;
using MOBILIA.ViewModels;

namespace MOBILIA.Controllers;

// Page « Trouver mon meuble »: l'assistant propose des meubles selon la pièce, le budget, le style et l'espace.
public class ConseillerController : Controller
{
    private readonly IConseillerService _conseiller;
    private readonly IProduitService _produits;

    public ConseillerController(IConseillerService conseiller, IProduitService produits)
    {
        _conseiller = conseiller;
        _produits = produits;
    }

    public async Task<IActionResult> Index([FromQuery] ConseillerDemande demande)
    {
        var vm = new ConseillerViewModel
        {
            Demande = demande,
            Pieces = await _produits.PiecesAsync(),
            Styles = await _produits.StylesAsync()
        };

        if (demande.Soumis)
        {
            vm.Resultats = await _conseiller.RecommanderAsync(demande);
        }

        return View(vm);
    }
}
