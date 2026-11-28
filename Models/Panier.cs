namespace MOBILIA.Models
{
    public class Panier
    {
        public int Id { get; set; }
        public DateTime DateMiseAJour { get; set; } = DateTime.UtcNow;

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public List<Lignepanier> Lignes { get; set; } = new();
    }
}
