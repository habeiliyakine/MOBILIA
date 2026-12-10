using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MOBILIA.Data;
using MOBILIA.ViewModels;

namespace MOBILIA.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var vm = new AdminDashboardViewModel
        {
            NbProduits = await _db.Produits.CountAsync(),
            NbCommandes = await _db.Commandes.CountAsync(),
            NbClients = await _db.Users.CountAsync(),
            ChiffreAffaires = await _db.Commandes.SumAsync(c => (decimal?)c.Total) ?? 0,
            StockFaible = await _db.Produits.Where(p => p.Stock <= 5).OrderBy(p => p.Stock).Take(8).ToListAsync(),
            DernieresCommandes = await _db.Commandes.Include(c => c.User)
                .OrderByDescending(c => c.DateCommande).Take(8).ToListAsync()
        };
        return View(vm);
    }
}
