namespace MOBILIA.ViewModels;

public class PanierLigneViewModel
{
    public int LigneId { get; set; }
    public int ProduitId { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal PrixUnitaire { get; set; }
    public int Quantite { get; set; }
    public int Stock { get; set; }

    public decimal SousTotal => PrixUnitaire * Quantite;
}

public class PanierViewModel
{
    public List<PanierLigneViewModel> Lignes { get; set; } = new();

    public decimal Total => Lignes.Sum(l => l.SousTotal);
    public int NbArticles => Lignes.Sum(l => l.Quantite);
    public bool EstVide => Lignes.Count == 0;
}
