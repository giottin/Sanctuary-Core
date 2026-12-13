# Sanctuary Core

[English](README.md)

Suite administrative en développement pour le serveur Sanctuary sur Eco V14. Le dépôt contient une première implémentation originale ; la fusion complète demandée n’est pas encore réalisée.

## Fonctions présentes dans le code

- Panneaux natifs dans Eco : accueil, guide des commandes Chronicler, diagnostic des assemblages chargés et journal administratif du jour.
- Notifications individuelles : information, avertissement et fenêtre.
- Vérification serveur du rang administrateur natif à chaque commande.
- Journal UTC JSONL persistant, écritures sérialisées et lecture bornée.
- Textes centralisés en français et anglais.
- Vol administratif natif journalisé, avec affichage de son état.

Propriétés, lois, récupération de véhicules, nettoyage, sauvegardes, monnaies, Discord, tags et récompenses de votes restent à intégrer. Le panneau Chronicler est un guide : il ne lance aucune recherche. Aucun code ni binaire des mods tiers n’est embarqué.

## Versions et validation

Cible de compilation : Eco.ReferenceAssemblies **0.14.2.1-beta-release-1106**, .NET 10. Vous avez rapporté le fonctionnement des mods de référence en 14.2 et probablement en bêta 14.3. Cela ne certifie pas Sanctuary Core sur 14.3. Les résultats réels de compilation et de tests sont dans GitHub Actions. Aucun test de Sanctuary Core sur serveur Eco en fonctionnement n’a encore été effectué par ce projet.

## Commandes

- `/sanctuary home fr` : accueil (valeurs par défaut)
- `/sanctuary chronicler fr` : guide Chronicler
- `/sanctuary status fr` : diagnostic technique
- `/sanctuary journal fr` : 50 dernières entrées du jour UTC
- `/sanctuaryfly fr` : vol administratif natif
- `/sanctuarynotice Joueur, info, Message, fr` : modes info, warning, popup

La langue peut être fr ou en. Seul un administrateur Eco connecté peut invoquer ces commandes. Les tags et rôles Discord n’accordent aucun accès. La syntaxe en jeu et l’affichage client restent à valider sur un serveur réel.

## Installation expérimentale

Utiliser uniquement un artefact dont la compilation a réussi, sur un serveur de test sauvegardé. Extraire son dossier Mods à la racine du serveur, redémarrer puis utiliser `/sanctuary`. Cette première version ne remplace pas encore les mods de référence : ne pas les retirer lors de cette installation.

Mise à jour : arrêter le serveur, sauvegarder Storage/Mods/SanctuaryCore, remplacer SanctuaryCore.dll puis redémarrer. Désinstallation : arrêter le serveur et retirer Mods/SanctuaryCore/SanctuaryCore.dll. Les journaux sont conservés ; aucune suppression automatique.

Stockage : Storage/Mods/SanctuaryCore/Audit/YYYY-MM-DD.jsonl. Une erreur de journalisation préalable bloque l’envoi. Un envoi suivi d’un échec de journalisation est considéré incertain et jamais renvoyé automatiquement. Le contenu des messages n’est pas enregistré. Aucun token Discord ni paramètre de service externe requis dans cette première version.

## Compilation et contributions

Le développement et les vérifications s’effectuent dans GitHub Actions. Le projet src/SanctuaryCore/SanctuaryCore.csproj utilise les références officielles NuGet, exclues de la distribution. Le programme tests/SanctuaryCore.Tests/SanctuaryCore.Tests.csproj teste le vrai stockage du journal, sans simulation d’Eco.

Consulter [l’audit](docs/SOURCE_AUDIT.md), [la matrice](docs/FEATURE_MATRIX.md), [les dépendances](docs/DEPENDENCIES.md) et [les licences](docs/LICENSE_AUDIT.md). Ne pas ajouter de DLL propriétaires, de code tiers sans droits ou de secrets. Aucune licence globale open source n’est encore choisie.

Compilation vérifiée avec le vol : https://github.com/giottin/Sanctuary-Core/actions/runs/49173193095 — compilation Linux/Windows et seize contrôles de stockage/localisation réussis. Les annotations Windows des références Eco restent signalées ; aucun test sur serveur Eco en jeu.
