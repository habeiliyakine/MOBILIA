# Schéma de la base de données - MOBILIA

Base SQL Server (`MeublesShop`), créée par les migrations Entity Framework Core.
Diagramme au format Mermaid (GitHub l'affiche directement; export image possible via https://mermaid.live).

## Tables du projet

```mermaid
erDiagram
    AspNetUsers ||--o| Paniers : "possède"
    AspNetUsers ||--o{ Commandes : "passe"
    Categories ||--o{ Produits : "contient"
    Produits ||--o{ ImagesProduits : "illustré par"
    Paniers ||--o{ LignesPanier : "contient"
    Produits ||--o{ LignesPanier : "ajouté dans"
    Commandes ||--|{ LignesCommande : "contient"
    Produits ||--o{ LignesCommande : "commandé dans"

    AspNetUsers {
        string Id PK
        string Email
        string PasswordHash
        string PhoneNumber
        string Prenom
        string Nom
        datetime DateInscription
        string Rue
        string Ville
        string CodePostal
    }
    Categories {
        int Id PK
        string Nom
    }
    Produits {
        int Id PK
        string Nom
        string Description
        decimal Prix
        int Stock
        int Popularite
        int LargeurCm
        int ProfondeurCm
        int HauteurCm
        string Style
        string Matiere
        string Couleur
        string PieceCible
        string ModeleUrl
        int CategorieId FK
    }
    ImagesProduits {
        int Id PK
        string Url
        bool EstPrincipale
        int ProduitId FK
    }
    Paniers {
        int Id PK
        datetime DateMiseAJour
        string UserId FK "unique"
    }
    LignesPanier {
        int Id PK
        int Quantite
        int PanierId FK
        int ProduitId FK
    }
    Commandes {
        int Id PK
        string Numero "unique"
        datetime DateCommande
        int Statut
        decimal Total
        string NomComplet
        string Rue
        string Ville
        string CodePostal
        string Telephone
        string UserId FK
    }
    LignesCommande {
        int Id PK
        int Quantite
        decimal PrixUnitaire
        int CommandeId FK
        int ProduitId FK
    }
```

## Contraintes importantes

| Table | Contrainte | Pourquoi |
|---|---|---|
| `Paniers` | `UserId` unique | un seul panier par utilisateur |
| `LignesPanier` | (`PanierId`, `ProduitId`) unique | un produit n'apparaît qu'une fois par panier (on augmente la quantité) |
| `Commandes` | `Numero` unique | chaque commande a un numéro distinct (ex. `CMD-20261205-0001`) |
| `LignesCommande` | suppression du produit interdite (`Restrict`) | on ne supprime pas un produit déjà commandé |
| `LignesCommande` | `PrixUnitaire` copié | le prix est figé au moment de l'achat |
| `Commandes` | adresse copiée dans la commande | l'historique ne change pas si le client modifie son profil |

Les tables d'ASP.NET Core Identity (`AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetUserLogins`,
`AspNetUserTokens`, `AspNetRoleClaims`) sont créées automatiquement et ne sont pas détaillées ici.
