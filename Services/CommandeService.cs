using Microsoft.EntityFrameworkCore;
using MOBILIA.Data;
using MOBILIA.Models;
using MOBILIA.ViewModels;

namespace MOBILIA.Services;

public class CommandeService : ICommandeService
{
    private readonly ApplicationDbContext _db;

    public CommandeService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<(Commande? Commande, string? Erreur)> CreerDepuisPanierAsync(string userId, CheckoutViewModel infos)
    {
        // Transaction: soit TOUT réussit (commande + stock + panier vidé), soit rien n'est modifié.
        await using var transaction = await _db.Database.BeginTransactionAsync();

        var panier = await _db.Paniers
            .Include(p => p.Lignes)
            .ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (panier == null || panier.Lignes.Count == 0)
        {
            return (null, "Votre panier est vide.");
        }

        // Vérifier le stock avant de valider
        foreach (var ligne in panier.Lignes)
        {
            if (ligne.Produit == null || ligne.Produit.Stock < ligne.Quantite)
            {
                return (null, $"Stock insuffisant pour « {ligne.Produit?.Nom} ». Modifiez la quantité dans votre panier.");
            }
        }

        var commande = new Commande
        {
            Numero = await GenererNumeroAsync(),
            DateCommande = DateTime.UtcNow,
            Statut = StatutCommande.Confirmee,
            UserId = userId,
            // L'adresse est COPIÉE dans la commande: elle reste figée même si le client change son profil
            NomComplet = infos.NomComplet,
            Rue = infos.Rue,
            Ville = infos.Ville,
            CodePostal = infos.CodePostal,
            Telephone = infos.Telephone
        };

        foreach (var ligne in panier.Lignes)
        {
            commande.Lignes.Add(new LigneCommande
            {
                ProduitId = ligne.ProduitId,
                Quantite = ligne.Quantite,
                PrixUnitaire = ligne.Produit!.Prix   // prix figé au moment de l'achat
            });

            ligne.Produit.Stock -= ligne.Quantite;
        }

        commande.Total = commande.Lignes.Sum(l => l.PrixUnitaire * l.Quantite);

        _db.Commandes.Add(commande);
        _db.LignesPanier.RemoveRange(panier.Lignes);   // on vide le panier

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return (commande, null);
    }

    public Task<List<Commande>> GetCommandesAsync(string userId)
    {
        return _db.Commandes
            .AsNoTracking()
            .Include(c => c.Lignes)
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.DateCommande)
            .ToListAsync();
    }

    public Task<Commande?> GetCommandeAsync(string userId, int commandeId)
    {
        return _db.Commandes
            .AsNoTracking()
            .Include(c => c.Lignes)
            .ThenInclude(l => l.Produit)
            .ThenInclude(p => p!.Images)
            .FirstOrDefaultAsync(c => c.Id == commandeId && c.UserId == userId);
    }

    // Numéro de commande lisible: CMD-20261204-0001
    private async Task<string> GenererNumeroAsync()
    {
        var prefixe = $"CMD-{DateTime.UtcNow:yyyyMMdd}-";
        var nombreDuJour = await _db.Commandes.CountAsync(c => c.Numero.StartsWith(prefixe));
        return $"{prefixe}{nombreDuJour + 1:0000}";
    }
}
