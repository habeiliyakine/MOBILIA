namespace MOBILIA.Models;

public class Categorie
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public List<Produit> Produits { get; set; } = new();
}
