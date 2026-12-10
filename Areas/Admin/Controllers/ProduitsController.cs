using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MOBILIA.Data;
using MOBILIA.Models;
using MOBILIA.ViewModels;

namespace MOBILIA.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProduitsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public ProduitsController(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var produits = await _db.Produits.Include(p => p.Categorie).Include(p => p.Images)
            .OrderBy(p => p.Nom).ToListAsync();
        return View(produits);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new AdminProduitFormViewModel { Stock = 10 };
        await ChargerListesAsync(vm);
        return View("Form", vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminProduitFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            await ChargerListesAsync(vm);
            return View("Form", vm);
        }

        var produit = new Produit();
        Remplir(produit, vm);
        _db.Produits.Add(produit);
        await _db.SaveChangesAsync();

        await EnregistrerFichiersAsync(produit, vm);
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Produit « {produit.Nom} » créé.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var p = await _db.Produits.Include(x => x.Images).FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return NotFound();

        var vm = new AdminProduitFormViewModel
        {
            Id = p.Id, Nom = p.Nom, Description = p.Description, Prix = (int)p.Prix, Stock = p.Stock,
            LargeurCm = p.LargeurCm, ProfondeurCm = p.ProfondeurCm, HauteurCm = p.HauteurCm,
            Style = p.Style, Matiere = p.Matiere, Couleur = p.Couleur, PieceCible = p.PieceCible,
            CategorieId = p.CategorieId, ModeleUrl = p.ModeleUrl, ImagesExistantes = p.Images
        };
        await ChargerListesAsync(vm);
        return View("Form", vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AdminProduitFormViewModel vm)
    {
        var produit = await _db.Produits.Include(x => x.Images).FirstOrDefaultAsync(x => x.Id == id);
        if (produit == null) return NotFound();

        if (!ModelState.IsValid)
        {
            vm.Id = id;
            vm.ModeleUrl = produit.ModeleUrl;
            vm.ImagesExistantes = produit.Images;
            await ChargerListesAsync(vm);
            return View("Form", vm);
        }

        Remplir(produit, vm);
        await EnregistrerFichiersAsync(produit, vm);
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Produit « {produit.Nom} » modifié.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Supprimer(int id)
    {
        var produit = await _db.Produits.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id);
        if (produit == null) return NotFound();

        // Un produit déjà commandé ne peut pas être supprimé (historique des commandes).
        if (await _db.LignesCommande.AnyAsync(l => l.ProduitId == id))
        {
            TempData["Erreur"] = "Ce produit figure dans des commandes: suppression impossible. Mettez son stock à 0.";
            return RedirectToAction(nameof(Index));
        }

        var lignesPanier = _db.LignesPanier.Where(l => l.ProduitId == id);
        _db.LignesPanier.RemoveRange(lignesPanier);
        _db.Produits.Remove(produit);
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Produit « {produit.Nom} » supprimé.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SupprimerImage(int id, int produitId)
    {
        var image = await _db.ImagesProduits.FindAsync(id);
        if (image != null)
        {
            _db.ImagesProduits.Remove(image);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Edit), new { id = produitId });
    }

    // ---------- utilitaires ----------

    private async Task ChargerListesAsync(AdminProduitFormViewModel vm)
        => vm.Categories = await _db.Categories.OrderBy(c => c.Nom).ToListAsync();

    private static void Remplir(Produit p, AdminProduitFormViewModel vm)
    {
        p.Nom = vm.Nom!.Trim();
        p.Description = vm.Description!.Trim();
        p.Prix = vm.Prix;
        p.Stock = vm.Stock;
        p.LargeurCm = vm.LargeurCm;
        p.ProfondeurCm = vm.ProfondeurCm;
        p.HauteurCm = vm.HauteurCm;
        p.Style = vm.Style!.Trim();
        p.Matiere = vm.Matiere!.Trim();
        p.Couleur = vm.Couleur!.Trim();
        p.PieceCible = vm.PieceCible!.Trim();
        p.CategorieId = vm.CategorieId;
    }

    private async Task EnregistrerFichiersAsync(Produit produit, AdminProduitFormViewModel vm)
    {
        if (vm.Photo is { Length: > 0 })
        {
            var ext = Path.GetExtension(vm.Photo.FileName).ToLowerInvariant();
            if (new[] { ".jpg", ".jpeg", ".png", ".webp", ".svg" }.Contains(ext))
            {
                var url = await SauvegarderAsync(vm.Photo, "images/produits", $"p{produit.Id}-{Guid.NewGuid():N}{ext}");
                // La nouvelle photo devient la principale.
                foreach (var img in _db.ImagesProduits.Where(i => i.ProduitId == produit.Id))
                    img.EstPrincipale = false;
                _db.ImagesProduits.Add(new ImageProduit { ProduitId = produit.Id, Url = url, EstPrincipale = true });
            }
        }

        if (vm.Modele3D is { Length: > 0 }
            && Path.GetExtension(vm.Modele3D.FileName).Equals(".glb", StringComparison.OrdinalIgnoreCase))
        {
            produit.ModeleUrl = await SauvegarderAsync(vm.Modele3D, "models", $"p{produit.Id}-{Guid.NewGuid():N}.glb");
        }
    }

    private async Task<string> SauvegarderAsync(IFormFile fichier, string dossier, string nom)
    {
        var chemin = Path.Combine(_env.WebRootPath, dossier);
        Directory.CreateDirectory(chemin);
        await using var flux = System.IO.File.Create(Path.Combine(chemin, nom));
        await fichier.CopyToAsync(flux);
        return "/" + dossier + "/" + nom;
    }
}
