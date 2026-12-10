using MOBILIA.Models;
using MOBILIA.ViewModels;

namespace MOBILIA.Services;

public interface ICommandeService
{
    // Transforme le panier en commande. Renvoie la commande, ou un message d'erreur.
    Task<(Commande? Commande, string? Erreur)> CreerDepuisPanierAsync(string userId, CheckoutViewModel infos);
    Task<List<Commande>> GetCommandesAsync(string userId);
    Task<Commande?> GetCommandeAsync(string userId, int commandeId);
}
