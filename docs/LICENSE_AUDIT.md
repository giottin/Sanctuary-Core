# Sources, licences et provenance

## Sanctuary Link

Sources intégrales obtenues de Eco-DiscordLink/EcoDiscordPlugin, révision d762dbd0dea2cb1e89d53193f5e6cfb59dd5d676. Le dépôt upstream contient GNU AGPL version 3. Les 91 fichiers C# sont conservés dans vendor/SanctuaryLink/Source et repris dans la compilation SanctuaryCore.dll. La licence complète et les crédits des auteurs sont conservés ; les adaptations sont documentées dans UPSTREAM.md.

Sanctuary Core et son intégration Sanctuary Link utilisent AGPL v3. Les sources adaptées, les projets et les scripts de compilation sont publics et joints à la release. /sanctuarysource est accessible aux joueurs.

## Fichiers binaires fournis

L’utilisateur demande explicitement de recopier les fichiers Chronicler et leurs dépendances dans le paquet Sanctuary Core. Le script télécharge les archives officielles correspondant exactement aux empreintes des ZIP fournis. Le manifeste identifie leur origine et leur contenu ; les moteurs Chronicler/Core restent inchangés.

Cette copie binaire ne fournit pas les C# d’origine et ne transforme pas ces composants en code écrit par Sanctuary. Aucun droit des auteurs tiers n’est réattribué, aucune licence AGPL de DiscordLink n’est présentée comme celle des binaires Chronicler/Core. Les attributions et fichiers fournis sont conservés.

Une réécriture indépendante de l’historique reste une étape technique distincte, à spécifier avant implémentation.

## Dépendances

Les références Eco officielles servent seulement à compiler ; les DLL du jeu sont exclues de la distribution. Les dépendances NuGet conservent leurs licences propres. Les versions, hashes d’archives et preuves de restauration sont disponibles dans le projet, audit/sources.json et les artefacts CI.

EasyServer, Nid Chat Tags et Discord Popup ne sont pas encore inclus dans alpha.2. No More Books reste totalement exclu.
