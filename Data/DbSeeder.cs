using MOBILIA.Models;

namespace MOBILIA.Data;

public static class DbSeeder
{
    public static void Seed(ApplicationDbContext db)
    {
        if (db.Categories.Any()) return;   // déjà rempli: on ne fait rien

        var salon = new Categorie { Nom = "Salon" };
        var chambre = new Categorie { Nom = "Chambre" };
        db.Categories.AddRange(salon, chambre);

        //            nom, description, prix, catégorie, L, P, H, style, matière, couleur, pièce, popularité
        db.Produits.AddRange(
            P("Canapé Nordik 3 places", "Canapé confortable en tissu", 1290, salon, 210, 90, 85, "Scandinave", "Tissu", "Gris", "Salon", 90),
            P("Table basse Oslo", "Table basse en chêne clair", 249, salon, 100, 60, 40, "Scandinave", "Bois", "Beige", "Salon", 70),
            P("Lit Malmo 160", "Lit double avec tête de lit", 890, chambre, 170, 210, 100, "Scandinave", "Bois", "Beige", "Chambre", 80),
            P("Armoire Atlas", "Armoire 2 portes", 640, chambre, 120, 55, 200, "Industriel", "Métal", "Noir", "Chambre", 40)
        );

        db.SaveChanges();
    }

    private static Produit P(string nom, string desc, decimal prix, Categorie cat,
        int l, int p, int h, string style, string matiere, string couleur, string piece, int pop) => new()
        {
            Nom = nom,
            Description = desc,
            Prix = prix,
            Categorie = cat,
            Stock = 20,
            Popularite = pop,
            LargeurCm = l,
            ProfondeurCm = p,
            HauteurCm = h,
            Style = style,
            Matiere = matiere,
            Couleur = couleur,
            PieceCible = piece
        };
}