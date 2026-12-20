# Sanctuary Core

[English](README.md)

## Objectif obligatoire : un seul mod autonome

Sanctuary Core doit contenir l'intégralité des fonctionnalités administratives retenues, dont le moteur complet d'historique inspiré de Chronicler, dans **SanctuaryCore.dll**. Une seule installation et un seul paquet ; aucune installation séparée de Chronicler, MightyMooseCore, EasyServer, Chat Tags ou DiscordLink. Les dépendances natives nécessaires, notamment SQLite, peuvent accompagner cette DLL dans le même paquet.

La séparation entre journal administratif et historique du monde est interne au produit : elle n'implique pas deux mods.

## L'alpha publiée est incomplète

**v0.1.0-alpha.1 ne remplit pas cet objectif.** Elle contient seulement panneaux d'information, notifications individuelles, vol administratif natif, journal administratif UTC et textes FR/EN. Elle n'enregistre aucun événement de gameplay et ne fournit pas `/chron`. Son ancien panneau Chronicler était un guide.

Dans le code corrigé, ce panneau signale l'absence du moteur au lieu d'inviter à exécuter des commandes inexistantes. Aucun faux résultat ni moteur minimal présenté comme Chronicler complet.

La suite complète reste à réaliser : propriétés, lois, objets/véhicules, Monde, nettoyage, historique complet, Chat Tags, Discord, monnaies, votes, sauvegardes, logs et inventaire des mods. Aucun retrait des exigences d'origine.

## Blocage actuel de la fusion du code original

Les ZIP Chronicler fournis contiennent des DLL, pas ses sources C#. L'auteur décrit son projet Eco comme closed source. La documentation publique ne remplace pas le code ni les droits de modification/fusion/redistribution. Les sources/règles de redistribution d'EasyServer, NidToolbox et Discord Popup ne sont pas établies non plus.

Le chemin acceptable est une intégration de sources réutilisables sous leurs conditions, ou une réimplémentation originale complète vérifiée fonction par fonction. Un emballage de DLL historiques ou un guide de commandes ne vaut pas une intégration achevée.

Voir [Chronicler intégré](docs/CHRONICLER.md), [architecture](docs/ARCHITECTURE.md), [matrice](docs/FEATURE_MATRIX.md), [licences](docs/LICENSE_AUDIT.md) et [contrat de distribution](config/distribution-contract.json).

## Compilation et état de validation

Références : Eco.ReferenceAssemblies 0.14.2.1-beta-release-1106, .NET 10. Les vérifications GitHub Actions du socle ont réussi sous Linux/Windows (16 contrôles de stockage/localisation). Cela ne valide ni une intégration complète ni le jeu sur la bêta 14.3. Les références Eco portent des annotations Windows.

Le workflow ne doit plus publier cette base comme remplacement autonome : la publication est bloquée tant que le contrat d'intégration reste incomplet. Les artefacts de développement portent leur manifeste d'état. Aucun binaire tiers ou DLL Eco n'est committé ni redistribué sans droits établis.

## Commandes réellement présentes dans le socle

- `/sanctuary home fr` : état et commandes du socle.
- `/sanctuary chronicler fr` : état explicite « non intégré », aucune recherche.
- `/sanctuary status fr` : versions et assemblages chargés.
- `/sanctuary journal fr` : 50 dernières entrées administratives du jour UTC.
- `/sanctuarynotice Joueur, info, Message, fr` : modes info, warning, popup.
- `/sanctuaryfly fr` : vol administratif natif.

Un administrateur Eco connecté est requis. Langues fr/en. Le journal est dans Storage/Mods/SanctuaryCore/Audit ; ce n'est pas une base Chronicler. Aucune migration d'anciens historiques implémentée, aucun historique effacé.

L'ancienne [alpha](https://github.com/giottin/Sanctuary-Core/releases/tag/v0.1.0-alpha.1) reste une preuve du socle initial, pas le mod autonome demandé.
