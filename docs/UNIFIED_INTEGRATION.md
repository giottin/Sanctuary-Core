# Intégration unique — état alpha.2

L’utilisateur demande un seul produit Sanctuary Core et autorise explicitement la copie des fichiers fournis dans son paquet.

- Sanctuary Link : intégralité des 91 fichiers C# DiscordLink intégrée à la compilation de SanctuaryCore.dll. Aucun DiscordLink.dll distinct.
- Chronicler et MightyMooseCore : moteurs complets fournis, embarqués comme binaires inchangés avec SQLite et leurs dépendances dans la même archive. Aucun téléchargement séparé pour ces composants.
- La distribution comporte encore plusieurs DLL internes. Ce n’est pas encore la cible finale d’une seule assembly gérée contenant tous les moteurs.
- EasyServer, Chat Tags, Discord Popup et les autres fonctions du cahier des charges ne sont pas encore intégrés.
- Une éventuelle réécriture Chronicler sera fondée sur une spécification de comportement et un choix explicite des fonctions conservées ; aucune réécriture réduite n’est présentée comme complète.

Voir INSTALLATION_BUNDLE.md et vendor/SanctuaryLink/UPSTREAM.md. Les compilations et contrôles binaires ne remplacent pas une validation dans Eco.
