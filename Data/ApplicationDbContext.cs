using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MOBILIA.Models;
namespace MOBILIA.Data;

// Hérite d'IdentityDbContext: on reçoit gratuitement les tables d'Identity
// (utilisateurs, rôles, etc.), et ApplicationUser est notre type d'utilisateur.
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    // Constructeur: reçoit les options (dont la chaîne de connexion) de Program.cs
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    // Une ligne = une table. Le nom entre <> est la classe, le nom à gauche est celui de la table.
    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<Produit> Produits => Set<Produit>();
    public DbSet<ImageProduit> ImagesProduits => Set<ImageProduit>();
    public DbSet<Panier> Paniers => Set<Panier>();
    public DbSet<Lignepanier> LignesPanier => Set<Lignepanier>();
    public DbSet<Favori> Favoris => Set<Favori>();
    public DbSet<Commande> Commandes => Set<Commande>();
    public DbSet<LigneCommande> LignesCommande => Set<LigneCommande>();

    // Règles supplémentaires sur les tables
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);   // obligatoire: configure les tables d'Identity

        // Interdit de supprimer un produit qui apparaît dans une commande
        builder.Entity<LigneCommande>()
            .HasOne(l => l.Produit).WithMany()
            .HasForeignKey(l => l.ProduitId)
            .OnDelete(DeleteBehavior.Restrict);

        // Deux commandes ne peuvent pas avoir le même numéro
        builder.Entity<Commande>().HasIndex(c => c.Numero).IsUnique();

        // Un utilisateur n'a qu'un seul panier
        builder.Entity<Panier>().HasIndex(p => p.UserId).IsUnique();

        // Favoris: un produit ne peut être favori qu'une fois par client
        builder.Entity<Favori>().HasIndex(f => new { f.UserId, f.ProduitId }).IsUnique();

        // Un produit ne peut apparaître qu'une fois dans un panier (on augmente la quantité)
        builder.Entity<Lignepanier>()
            .HasIndex(l => new { l.PanierId, l.ProduitId }).IsUnique();
    }
}