# Lancer le projet

1. Prérequis: SDK .NET 10, SQL Server Express (instance `SQLEXPRESS`), Visual Studio.
2. Vérifier la chaîne de connexion dans `appsettings.json` (`Server=.\SQLEXPRESS;Database=MeublesShop;...`).
3. Lancer avec F5. Au démarrage, la base et les tables sont créées (migrations) puis remplies (30 meubles).
4. Pour recommencer avec une base vide: `dotnet ef database drop --force`, puis relancer.

## Parcours de démonstration

1. Accueil -> Catalogue: filtres, tri, pagination, recherche.
2. Filtre « Ça rentre chez moi »: saisir 120 de largeur et 60 de profondeur.
3. Fiche d'un meuble (ex. Canapé Nordik): vue 3D, outil « Ça rentre chez moi ? », « Complétez le look ».
4. Inscription (prénom, nom, e-mail, mot de passe) -> ajout au panier -> modification des quantités.
5. Commande: formulaire d'expédition pré-rempli -> confirmation avec numéro de commande.
6. Profil: modification des informations, historique et détail des commandes.
7. « Trouver mon meuble »: l'assistant propose des meubles avec les raisons.

## Réalité augmentée (AR)

La vue 3D marche sur ordinateur. L'AR demande un téléphone compatible et une adresse HTTPS accessible par le téléphone
(tunnel Visual Studio « Dev Tunnels » ou ngrok pendant la démo).

## Interface d'administration

- Compte créé automatiquement au démarrage: **admin@mobilia.tn / Admin123** (rôle `Admin`).
- Connectez-vous, puis cliquez sur **Administration** dans le menu (URL: `/Admin`).
- Tableau de bord (chiffres, stock faible), gestion des produits (ajout / modification / suppression, upload de photo et de modèle 3D `.glb`), gestion des commandes (filtre par statut, détail, changement de statut).
- Accès protégé par `[Authorize(Roles = "Admin")]`. Aucune nouvelle migration n'est nécessaire.
