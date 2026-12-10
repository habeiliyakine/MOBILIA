using MOBILIA.ViewModels;

namespace MOBILIA.Services;

public interface IPanierService
{
    Task<PanierViewModel> GetAsync(string userId);
    Task<int> CompteurAsync(string userId);

    // Les méthodes ci-dessous renvoient un message à afficher (ou null si tout s'est bien passé)
    Task<string?> AjouterAsync(string userId, int produitId, int quantite);
    Task<string?> ModifierQuantiteAsync(string userId, int ligneId, int quantite);
    Task SupprimerAsync(string userId, int ligneId);
    Task ViderAsync(string userId);
}
