using MOBILIA.Models;

namespace MOBILIA.ViewModels;

// Ce que le client indique à l'assistant
public class ConseillerDemande
{
    public string? Piece { get; set; }       // Salon, Chambre...
    public int? Budget { get; set; }         // budget maximum en DT
    public string? Style { get; set; }       // Scandinave, Industriel...
    public int? LargeurMax { get; set; }     // espace disponible en cm
    public int? ProfondeurMax { get; set; }
    public bool Soumis { get; set; }         // true quand le formulaire a été envoyé
}

// Un meuble proposé + les raisons pour lesquelles on le propose
public class Recommandation
{
    public Produit Produit { get; set; } = null!;
    public int Score { get; set; }
    public List<string> Raisons { get; set; } = new();
}

public class ConseillerViewModel
{
    public ConseillerDemande Demande { get; set; } = new();
    public List<Recommandation> Resultats { get; set; } = new();
    public List<string> Pieces { get; set; } = new();
    public List<string> Styles { get; set; } = new();
}
