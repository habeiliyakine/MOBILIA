using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MOBILIA.Data;
using MOBILIA.Models;
using MOBILIA.ViewModels;

namespace MOBILIA.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            Populaires = await _db.Produits.AsNoTracking()
                .Include(p => p.Images)
                .Where(p => p.Stock > 0)
                .OrderByDescending(p => p.Popularite)
                .Take(8)
                .ToListAsync(),

            Categories = await _db.Categories.AsNoTracking()
                .OrderBy(c => c.Nom)
                .ToListAsync()
        };
        return View(vm);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
