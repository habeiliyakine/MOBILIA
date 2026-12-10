using MOBILIA.Models;

namespace MOBILIA.ViewModels;

public class ProduitDetailViewModel
{
    public Produit Produit { get; set; } = null!;

    // Innovation « Complétez le look »: meubles du même style qui vont bien ensemble
    public List<Produit> CompleterLeLook { get; set; } = new();
}
