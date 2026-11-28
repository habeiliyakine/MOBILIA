namespace MOBILIA.Models
{
    public class ImageProduit
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public bool EstPrincipale { get; set; }

        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }
    }
}
