using Microsoft.EntityFrameworkCore;
using MOBILIA.Data;
using MOBILIA.Models;
using MOBILIA.ViewModels;

namespace MOBILIA.Services;

// Toute la logique de lecture du catalogue: recherche, filtres, tri, pagination.
public class ProduitService : IProduitService
{
    private readonly ApplicationDbContext _db;

    public ProduitService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<Produit>> RechercherAsync(ProduitFiltre filtre, int taillePage = 9)
    {
        IQueryable<Produit> requete = _db.Produits
            .AsNoTracking()
            .Include(p => p.Categorie)
            .Include(p => p.Images);

        // 1. Filtres (chacun ne s'applique que si le client l'a rempli)
        if (!string.IsNullOrWhiteSpace(filtre.Q))
        {
            var mot = filtre.Q.Trim();
            requete = requete.Where(p => p.Nom.Contains(mot) || p.Description.Contains(mot));
        }
        if (filtre.CategorieId.HasValue)
        {
            var categorieId = filtre.CategorieId.Value;
            requete = requete.Where(p => p.CategorieId == categorieId);
        }
        if (filtre.PrixMin.HasValue)
        {
            var prixMin = filtre.PrixMin.Value;
            requete = requete.Where(p => p.Prix >= prixMin);
        }
        if (filtre.PrixMax.HasValue)
        {
            var prixMax = filtre.PrixMax.Value;
            requete = requete.Where(p => p.Prix <= prixMax);
        }
        if (!string.IsNullOrWhiteSpace(filtre.Style))
        {
            var style = filtre.Style;
            requete = requete.Where(p => p.Style == style);
        }
        if (!string.IsNullOrWhiteSpace(filtre.Couleur))
        {
            var couleur = filtre.Couleur;
            requete = requete.Where(p => p.Couleur == couleur);
        }
        if (!string.IsNullOrWhiteSpace(filtre.Matiere))
        {
            var matiere = filtre.Matiere;
            requete = requete.Where(p => p.Matiere == matiere);
        }

        // 2. Innovation « Ça rentre chez moi »: le meuble doit tenir dans l'espace du client
        if (filtre.LargeurMax.HasValue)
        {
            var largeur = filtre.LargeurMax.Value;
            requete = requete.Where(p => p.LargeurCm <= largeur);
        }
        if (filtre.ProfondeurMax.HasValue)
        {
            var profondeur = filtre.ProfondeurMax.Value;
            requete = requete.Where(p => p.ProfondeurCm <= profondeur);
        }
        if (filtre.HauteurMax.HasValue)
        {
            var hauteur = filtre.HauteurMax.Value;
            requete = requete.Where(p => p.HauteurCm <= hauteur);
        }

        // 3. Tri
        IOrderedQueryable<Produit> trie = filtre.Tri switch
        {
            "prix_asc" => requete.OrderBy(p => p.Prix),
            "prix_desc" => requete.OrderByDescending(p => p.Prix),
            "nom" => requete.OrderBy(p => p.Nom),
            "nouveau" => requete.OrderByDescending(p => p.Id),
            _ => requete.OrderByDescending(p => p.Popularite).ThenBy(p => p.Nom)
        };

        // 4. Pagination
        var total = await trie.CountAsync();
        var nbPages = Math.Max(1, (int)Math.Ceiling(total / (double)taillePage));
        var page = Math.Clamp(filtre.Page, 1, nbPages);

        var items = await trie
            .Skip((page - 1) * taillePage)
            .Take(taillePage)
            .ToListAsync();

        return new PagedResult<Produit>
        {
            Items = items,
            Page = page,
            PageSize = taillePage,
            TotalCount = total
        };
    }

    public Task<Produit?> GetAsync(int id)
    {
        return _db.Produits
            .AsNoTracking()
            .Include(p => p.Categorie)
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    // Innovation « Complétez le look »: on propose des meubles du MÊME STYLE,
    // en priorité d'AUTRES catégories (un canapé + une table basse + un fauteuil...),
    // puis de la même pièce, de la même couleur/matière, puis les plus populaires.
    public async Task<List<Produit>> CompleterLeLookAsync(Produit produit, int nombre = 4)
    {
        var candidats = await _db.Produits
            .AsNoTracking()
            .Include(p => p.Categorie)
            .Include(p => p.Images)
            .Where(p => p.Id != produit.Id && p.Style == produit.Style)
            .ToListAsync();

        return candidats
            .OrderBy(p => p.CategorieId == produit.CategorieId ? 1 : 0)
            .ThenByDescending(p => p.PieceCible == produit.PieceCible ? 1 : 0)
            .ThenByDescending(p => (p.Couleur == produit.Couleur || p.Matiere == produit.Matiere) ? 1 : 0)
            .ThenByDescending(p => p.Popularite)
            .Take(nombre)
            .ToList();
    }

    public Task<List<Produit>> PopulairesAsync(int nombre)
    {
        return _db.Produits
            .AsNoTracking()
            .Include(p => p.Categorie)
            .Include(p => p.Images)
            .OrderByDescending(p => p.Popularite)
            .Take(nombre)
            .ToListAsync();
    }

    public Task<List<Produit>> NouveautesAsync(int nombre)
    {
        return _db.Produits
            .AsNoTracking()
            .Include(p => p.Categorie)
            .Include(p => p.Images)
            .OrderByDescending(p => p.Id)
            .Take(nombre)
            .ToListAsync();
    }

    public Task<List<Categorie>> CategoriesAsync()
    {
        return _db.Categories.AsNoTracking().OrderBy(c => c.Nom).ToListAsync();
    }

    public Task<List<string>> StylesAsync()
    {
        return _db.Produits.Select(p => p.Style).Distinct().OrderBy(s => s).ToListAsync();
    }

    public Task<List<string>> CouleursAsync()
    {
        return _db.Produits.Select(p => p.Couleur).Distinct().OrderBy(s => s).ToListAsync();
    }

    public Task<List<string>> MatieresAsync()
    {
        return _db.Produits.Select(p => p.Matiere).Distinct().OrderBy(s => s).ToListAsync();
    }

    public Task<List<string>> PiecesAsync()
    {
        return _db.Produits.Select(p => p.PieceCible).Distinct().OrderBy(s => s).ToListAsync();
    }
}
