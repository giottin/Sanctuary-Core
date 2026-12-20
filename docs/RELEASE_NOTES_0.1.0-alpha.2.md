# Sanctuary Core 0.1.0-alpha.2 — Sanctuary Link + historique embarqué

Une archive à extraire à la racine du serveur Windows x64. Aucun téléchargement séparé de Chronicler ou MightyMooseCore : leurs fichiers complets et SQLite sont inclus.

- Sanctuary Link : les 91 fichiers C# de DiscordLink 4.2.0 sont compilés dans SanctuaryCore.dll ; pas de DiscordLink.dll distincte.
- Nom affiché Sanctuary Link, commandes /sanctuarylink et alias /dl.
- Modules upstream conservés : comptes, relais, rôles, feeds, commandes et affichages.
- Administrateurs Discord : liaison vérifiée à un administrateur Eco natif exigée ; aucun droit Eco accordé par un rôle Discord.
- Chronicler 1.12.0 et MightyMooseCore 1.5.0 : binaires d’origine conservés avec leurs dépendances et la bibliothèque SQLite Windows.
- Manifeste des fichiers et empreintes SHA-256 ; sources et licence AGPL de Sanctuary Link disponibles.

**Ce n’est pas encore Sanctuary Core complet.** EasyServer, Nid Chat Tags, Discord Popup et les autres fonctions restent à intégrer. L’archive contient plusieurs DLL internes ; elle offre une installation unique, pas une fusion binaire totale. Compilation sur Eco 14.2.1 ; tests en jeu sur la bêta 14.3 et connexion Discord non réalisés par CI.

Arrêter et sauvegarder le serveur ; retirer les anciennes DLL identiques avant extraction pour éviter les doublons. Conserver Configs et Storage, notamment DiscordLink et Chronicler. Configuration du bot requise localement ; aucun secret dans le paquet. Détails : docs/INSTALLATION_BUNDLE.md.
