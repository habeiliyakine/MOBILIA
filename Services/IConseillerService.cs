using MOBILIA.ViewModels;

namespace MOBILIA.Services;

// Le « conseiller » propose des meubles selon la pièce, le budget, le style et l'espace du client.
//
// IDÉE D'ÉVOLUTION (partie IA, bonus): aujourd'hui c'est ConseillerRegleService (règles simples).
// Pour brancher une vraie IA, il suffit de créer une classe ConseillerIaService qui implémente
// cette interface (appel à une API de modèle de langage avec le catalogue en contexte),
// puis de changer UNE ligne dans Program.cs. Les contrôleurs et les vues ne changent pas.
public interface IConseillerService
{
    Task<List<Recommandation>> RecommanderAsync(ConseillerDemande demande, int max = 8);
}
