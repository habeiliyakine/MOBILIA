using Microsoft.EntityFrameworkCore;
using MOBILIA.Models;

namespace MOBILIA.Data;

// Données de départ du catalogue (30 meubles).
// Ce seeder est « idempotent »: on peut le relancer sans créer de doublons.
//  - une catégorie ou un produit déjà présent (même nom) n'est pas recréé;
//  - un produit sans image reçoit son image;
//  - un produit sans modèle 3D reçoit son modèle (quand il en a un).
// Donc: pour ajouter un produit, ajoutez simplement une ligne dans la liste ci-dessous et relancez le site.
public static class DbSeeder
{
    // nom, description, prix (DT), catégorie, largeur, profondeur, hauteur (cm), style, matière, couleur, pièce, popularité, modèle 3D (facultatif)
    private record Def(string Nom, string Description, decimal Prix, string Categorie,
        int L, int P, int H, string Style, string Matiere, string Couleur, string Piece, int Popularite, string? Modele = null);

    private static readonly string[] Categories = { "Salon", "Chambre", "Cuisine", "Bureau", "Rangement" };

    private static readonly Def[] Catalogue =
    {
        // ----- Salon -----
        new("Canapé Nordik 3 places", "Canapé confortable en tissu, assise profonde et pieds en bois.", 1290, "Salon", 210, 90, 85, "Scandinave", "Tissu", "Gris", "Salon", 90, "nordik"),
        new("Table basse Oslo", "Table basse en chêne clair, simple et lumineuse.", 249, "Salon", 100, 60, 40, "Scandinave", "Bois", "Beige", "Salon", 70, "oslo"),
        new("Fauteuil Loft", "Fauteuil en cuir vieilli, structure en métal.", 520, "Salon", 80, 85, 90, "Industriel", "Cuir", "Marron", "Salon", 55),
        new("Canapé d'angle Milan", "Grand canapé d'angle modulable, idéal pour recevoir.", 2190, "Salon", 280, 190, 85, "Moderne", "Tissu", "Bleu", "Salon", 85),
        new("Meuble TV Fjord", "Meuble TV bas avec deux niches ouvertes et un tiroir.", 420, "Salon", 160, 40, 50, "Scandinave", "Bois", "Blanc", "Salon", 60),
        new("Bibliothèque Atelier", "Bibliothèque en métal noir avec étagères en bois.", 480, "Salon", 90, 35, 180, "Industriel", "Métal", "Noir", "Salon", 50),
        new("Table d'appoint Brick", "Petite table d'appoint, pratique à côté d'un canapé.", 120, "Salon", 45, 45, 50, "Industriel", "Métal", "Noir", "Salon", 35),
        new("Fauteuil Cocon", "Fauteuil enveloppant en tissu doux, très confortable.", 390, "Salon", 75, 78, 88, "Moderne", "Tissu", "Vert", "Salon", 65),

        // ----- Chambre -----
        new("Lit Malmo 160", "Lit double avec tête de lit, sommier à lattes inclus.", 890, "Chambre", 170, 210, 100, "Scandinave", "Bois", "Beige", "Chambre", 80, "malmo"),
        new("Armoire Atlas", "Armoire 2 portes avec penderie et étagères.", 640, "Chambre", 120, 55, 200, "Industriel", "Métal", "Noir", "Chambre", 40, "atlas"),
        new("Table de nuit Nord", "Table de nuit avec un tiroir, finition mate.", 95, "Chambre", 45, 35, 50, "Scandinave", "Bois", "Blanc", "Chambre", 72),
        new("Commode Lisbonne", "Commode 4 tiroirs avec fermeture amortie.", 360, "Chambre", 110, 45, 85, "Moderne", "Bois", "Beige", "Chambre", 58),
        new("Lit coffre Sahara 140", "Lit avec grand coffre de rangement sous le sommier.", 760, "Chambre", 150, 205, 95, "Moderne", "Tissu", "Gris", "Chambre", 66),
        new("Coiffeuse Opale", "Coiffeuse avec miroir et tiroir de rangement.", 310, "Chambre", 100, 45, 140, "Moderne", "Bois", "Blanc", "Chambre", 45),

        // ----- Cuisine / salle à manger -----
        new("Table Brick 6 places", "Table à manger robuste en bois massif.", 780, "Cuisine", 180, 90, 75, "Industriel", "Bois", "Marron", "Cuisine", 65, "brick"),
        new("Chaise Fjord", "Chaise empilable en bois, assise ergonomique.", 95, "Cuisine", 45, 50, 85, "Scandinave", "Bois", "Beige", "Cuisine", 75, "fjord"),
        new("Table ronde Tulipe", "Table ronde sur pied central, gain de place.", 540, "Cuisine", 110, 110, 75, "Moderne", "Métal", "Blanc", "Cuisine", 55),
        new("Chaise Tolix", "Chaise en métal, empilable et résistante.", 85, "Cuisine", 45, 45, 85, "Industriel", "Métal", "Noir", "Cuisine", 68),
        new("Buffet Provence", "Buffet 3 portes pour ranger la vaisselle.", 690, "Cuisine", 150, 45, 90, "Scandinave", "Bois", "Vert", "Cuisine", 42),
        new("Tabouret de bar Rio", "Tabouret de bar avec repose-pieds.", 110, "Cuisine", 40, 40, 75, "Moderne", "Métal", "Bleu", "Cuisine", 38),

        // ----- Bureau -----
        new("Bureau Ligne", "Bureau avec tiroir, plateau spacieux.", 330, "Bureau", 140, 70, 75, "Moderne", "Bois", "Blanc", "Bureau", 60, "ligne"),
        new("Chaise de bureau Ergo", "Chaise ergonomique, hauteur réglable.", 280, "Bureau", 60, 60, 110, "Moderne", "Tissu", "Noir", "Bureau", 74),
        new("Bureau d'angle Atelier", "Bureau d'angle pour deux écrans, plateau en bois massif.", 560, "Bureau", 160, 120, 75, "Industriel", "Bois", "Marron", "Bureau", 48),
        new("Étagère Cube", "Étagère à cases pour livres et objets.", 150, "Bureau", 80, 30, 120, "Scandinave", "Bois", "Beige", "Bureau", 44, "cube"),
        new("Caisson mobile Pixel", "Caisson à roulettes avec trois tiroirs.", 130, "Bureau", 40, 50, 60, "Moderne", "Métal", "Gris", "Bureau", 33),

        // ----- Rangement -----
        new("Armoire coulissante Zen", "Grande armoire à portes coulissantes avec miroir.", 980, "Rangement", 200, 60, 220, "Moderne", "Bois", "Blanc", "Chambre", 52),
        new("Meuble à chaussures Slim", "Meuble à chaussures étroit, parfait pour l'entrée.", 175, "Rangement", 80, 25, 110, "Scandinave", "Bois", "Beige", "Entrée", 47),
        new("Console d'entrée Sable", "Console fine avec tiroir pour les clés et le courrier.", 240, "Rangement", 100, 30, 80, "Scandinave", "Bois", "Beige", "Entrée", 41),
        new("Portant Loft", "Portant à vêtements avec étagère basse.", 95, "Rangement", 100, 40, 170, "Industriel", "Métal", "Noir", "Entrée", 36),
        new("Banc coffre Fjord", "Banc avec coffre de rangement, idéal en bout de lit ou dans l'entrée.", 210, "Rangement", 100, 40, 45, "Scandinave", "Bois", "Blanc", "Entrée", 39),
    };

    public static void Seed(ApplicationDbContext db)
    {
        // 1. Catégories
        foreach (var nom in Categories)
        {
            if (!db.Categories.Any(c => c.Nom == nom))
            {
                db.Categories.Add(new Categorie { Nom = nom });
            }
        }
        db.SaveChanges();

        var categories = db.Categories.ToDictionary(c => c.Nom);

        // 2. Produits
        foreach (var d in Catalogue)
        {
            var produit = db.Produits.Include(p => p.Images).FirstOrDefault(p => p.Nom == d.Nom);

            if (produit == null)
            {
                produit = new Produit
                {
                    Nom = d.Nom,
                    Description = d.Description,
                    Prix = d.Prix,
                    Stock = 20,
                    Popularite = d.Popularite,
                    LargeurCm = d.L,
                    ProfondeurCm = d.P,
                    HauteurCm = d.H,
                    Style = d.Style,
                    Matiere = d.Matiere,
                    Couleur = d.Couleur,
                    PieceCible = d.Piece,
                    Categorie = categories[d.Categorie]
                };
                db.Produits.Add(produit);
            }

            if (produit.Images.Count == 0)
            {
                produit.Images.Add(new ImageProduit { Url = CheminImage(d), EstPrincipale = true });
            }

            if (string.IsNullOrEmpty(produit.ModeleUrl) && d.Modele != null)
            {
                produit.ModeleUrl = $"/models/{d.Modele}.glb";
            }
        }

        db.SaveChanges();
    }

    // Image générée pour la catégorie et la couleur du produit, ex: /images/produits/salon-gris.svg
    // Remplacez ces images par de vraies photos quand vous en aurez (même dossier, même nom ou nouvelle URL).
    private static string CheminImage(Def d)
    {
        return $"/images/produits/{d.Categorie.ToLowerInvariant()}-{d.Couleur.ToLowerInvariant()}.svg";
    }
}
