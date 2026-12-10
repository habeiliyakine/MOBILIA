using Microsoft.EntityFrameworkCore;
using MOBILIA.Data;
using MOBILIA.ViewModels;

namespace MOBILIA.Services;

// Version « règles » du conseiller: chaque meuble reçoit un score selon les critères du client.
public class ConseillerRegleService : IConseillerService
{
    private readonly ApplicationDbContext _db;

    public ConseillerRegleService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<Recommandation>> RecommanderAsync(ConseillerDemande demande, int max = 8)
    {
        var produits = await _db.Produits
            .AsNoTracking()
            .Include(p => p.Categorie)
            .Include(p => p.Images)
            .Where(p => p.Stock > 0)
            .ToListAsync();

        var resultats = new List<Recommandation>();

        foreach (var p in produits)
        {
            var raisons = new List<string>();
            var score = 0;

            // Critères ÉLIMINATOIRES: le meuble est écarté s'il ne convient pas
            if (!string.IsNullOrWhiteSpace(demande.Piece) &&
                !string.Equals(p.PieceCible, demande.Piece, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            if (demande.Budget.HasValue && p.Prix > demande.Budget.Value) continue;
            if (demande.LargeurMax.HasValue && p.LargeurCm > demande.LargeurMax.Value) continue;
            if (demande.ProfondeurMax.HasValue && p.ProfondeurCm > demande.ProfondeurMax.Value) continue;

            // Critères qui AJOUTENT des points (et expliquent pourquoi on le propose)
            if (!string.IsNullOrWhiteSpace(demande.Piece))
            {
                score += 4;
                raisons.Add($"Conçu pour : {p.PieceCible}");
            }
            if (!string.IsNullOrWhiteSpace(demande.Style) &&
                string.Equals(p.Style, demande.Style, StringComparison.OrdinalIgnoreCase))
            {
                score += 3;
                raisons.Add($"Style {p.Style}");
            }
            if (demande.Budget.HasValue)
            {
                score += 1;
                raisons.Add($"Dans votre budget (max {demande.Budget} DT)");
            }
            if (demande.LargeurMax.HasValue || demande.ProfondeurMax.HasValue)
            {
                score += 2;
                raisons.Add($"Rentre dans votre espace ({p.LargeurCm} × {p.ProfondeurCm} cm)");
            }
            if (p.Popularite >= 70)
            {
                score += 1;
                raisons.Add("Très apprécié par nos clients");
            }
            score += p.Popularite / 25;

            resultats.Add(new Recommandation { Produit = p, Score = score, Raisons = raisons });
        }

        return resultats
            .OrderByDescending(r => r.Score)
            .ThenByDescending(r => r.Produit.Popularite)
            .Take(max)
            .ToList();
    }
}
