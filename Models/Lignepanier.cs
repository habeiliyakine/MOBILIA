namespace MOBILIA.Models
{
    public class Lignepanier
    {
        public int Id { get; set; }
        public int Quantite { get; set; } = 1;

        public int PanierId { get; set; }
        public Panier? Panier { get; set; }

        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }
    }
}
