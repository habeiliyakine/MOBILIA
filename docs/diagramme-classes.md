# Diagramme de classes - MOBILIA

Diagramme au format Mermaid (s'affiche directement sur GitHub, ou dans https://mermaid.live pour l'exporter en image).

## 1. Entités (modèles de données)

```mermaid
classDiagram
    direction LR

    class ApplicationUser {
        +string Id
        +string Email
        +string PhoneNumber
        +string Prenom
        +string Nom
        +DateTime DateInscription
        +string Rue
        +string Ville
        +string CodePostal
    }
    class Categorie {
        +int Id
        +string Nom
    }
    class Produit {
        +int Id
        +string Nom
        +string Description
        +decimal Prix
        +int Stock
        +int Popularite
        +int LargeurCm
        +int ProfondeurCm
        +int HauteurCm
        +string Style
        +string Matiere
        +string Couleur
        +string PieceCible
        +string ModeleUrl
    }
    class ImageProduit {
        +int Id
        +string Url
        +bool EstPrincipale
    }
    class Panier {
        +int Id
        +DateTime DateMiseAJour
    }
    class Lignepanier {
        +int Id
        +int Quantite
    }
    class Commande {
        +int Id
        +string Numero
        +DateTime DateCommande
        +StatutCommande Statut
        +decimal Total
        +string NomComplet
        +string Rue
        +string Ville
        +string CodePostal
        +string Telephone
    }
    class LigneCommande {
        +int Id
        +int Quantite
        +decimal PrixUnitaire
    }
    class StatutCommande {
        <<enumeration>>
        EnAttente
        Confirmee
        Expediee
        Livree
    }

    Categorie "1" --> "0..*" Produit : contient
    Produit "1" --> "0..*" ImageProduit : possède
    ApplicationUser "1" --> "0..1" Panier : a un
    Panier "1" --> "0..*" Lignepanier : contient
    Lignepanier "0..*" --> "1" Produit : concerne
    ApplicationUser "1" --> "0..*" Commande : passe
    Commande "1" --> "1..*" LigneCommande : contient
    LigneCommande "0..*" --> "1" Produit : concerne
    Commande --> StatutCommande
```

## 2. Architecture applicative (couches)

```mermaid
classDiagram
    direction TB

    class ProduitsController
    class PanierController
    class CommandeController
    class ProfilController
    class ConseillerController
    class HomeController

    class IProduitService { <<interface>> }
    class IPanierService { <<interface>> }
    class ICommandeService { <<interface>> }
    class IConseillerService { <<interface>> }
    class ProduitService
    class PanierService
    class CommandeService
    class ConseillerRegleService
    class ApplicationDbContext

    ProduitsController ..> IProduitService
    HomeController ..> IProduitService
    PanierController ..> IPanierService
    CommandeController ..> IPanierService
    CommandeController ..> ICommandeService
    ProfilController ..> ICommandeService
    ConseillerController ..> IConseillerService

    IProduitService <|.. ProduitService
    IPanierService <|.. PanierService
    ICommandeService <|.. CommandeService
    IConseillerService <|.. ConseillerRegleService

    ProduitService ..> ApplicationDbContext
    PanierService ..> ApplicationDbContext
    CommandeService ..> ApplicationDbContext
    ConseillerRegleService ..> ApplicationDbContext
```

`IConseillerService` est l'interface prévue pour la partie IA: aujourd'hui `ConseillerRegleService` (règles),
demain une classe `ConseillerIaService` qui appelle un modèle de langage, sans changer les contrôleurs ni les vues.
