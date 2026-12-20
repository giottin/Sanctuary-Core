# Architecture et intégration

La cible demeure un produit Sanctuary Core, une seule installation et les fonctions retenues du cahier des charges. La fusion de tous les moteurs dans une seule assembly n’est pas encore réalisée.

## Alpha.2

Sanctuary Link reprend les 91 fichiers C# de DiscordLink 4.2.0 et les compile avec les commandes Sanctuary Core dans SanctuaryCore.dll. Il utilise les mêmes événements Eco, modules, stockage et client Discord. Aucun adaptateur vide ni simple guide ne remplace le moteur.

Chronicler 1.12.0, MightyMooseCore 1.5.0, SQLite et les fichiers de leurs archives d’origine sont inclus dans le même ZIP, sans recompiler ni tronquer Chronicler. Le paquet conserve leurs chemins pour éviter de modifier le chargement natif ou le stockage.

Les bibliothèques techniques restaurées accompagnent le paquet. Les références propriétaires Eco ne sont jamais redistribuées. Le manifeste identifie les fichiers, empreintes et provenances.

## Identités et configuration

Le module affiché est Sanctuary Link ; /sanctuarylink et /dl donnent accès aux sous-commandes. Les namespaces internes DiscordLink, Configs/DiscordLink.eco et Storage/Mods/DiscordLink sont conservés pour préserver les données. Ne pas charger l’ancienne DiscordLink.dll en même temps.

Un compte Discord ne reçoit pas de permission administrateur Eco par ses rôles. Les commandes administratives distantes exigent une liaison vérifiée vers un administrateur natif Eco ; son rang est relu à chaque vérification.

## Limites

L’intégration des autres mods, l’interface administrative complète et la réécriture indépendante Chronicler restent à réaliser. Le moteur historique peut être étudié séparément ; les fonctions à supprimer devront être décidées avec l’utilisateur. Le journal administratif JSONL reste distinct de l’historique SQLite.

La compilation et l’inspection des types intégrés ne certifient pas le démarrage dans Eco, la connexion Discord, SQLite ni la compatibilité bêta 14.3. Les notes de préversion distinguent ces validations.
