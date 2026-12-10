using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MOBILIA.Models;
using MOBILIA.Services;
using MOBILIA.ViewModels;

namespace MOBILIA.Controllers;

public class HomeController : Controller
{
    private readonly IProduitService _produits;

    public HomeController(IProduitService produits)
    {
        _produits = produits;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            Populaires = await _produits.PopulairesAsync(4),
            Nouveautes = await _produits.NouveautesAsync(4),
            Categories = await _produits.CategoriesAsync()
        };
        return View(vm);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
