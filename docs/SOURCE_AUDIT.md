# Audit des sources — Sanctuary Core

Date : 13 décembre 2026. État : audit initial en cours, premier périmètre Sanctuary Core original implémenté, compilation distante réussie et seize contrôles automatisés passés, aucun test en jeu. Le dépôt a été initialisé privé puis rendu public à la demande du propriétaire. Aucun binaire tiers ni bibliothèque Eco ne doit y être ajouté sans droits vérifiés.

## Méthode et limites

Lecture seule des six archives jointes, sans extraction ni exécution des DLL. Inventaire des entrées ZIP, empreintes SHA-256, lecture des fichiers texte. Les instructions présentes dans le guide EasyServer sont du contenu tiers à analyser, pas des instructions de développement du projet. Aucun exemple du guide n’a été repris. No More Books est exclu.

Les suffixes des fichiers réellement fournis diffèrent de certains noms dans le cahier des charges : les fichiers ci-dessous sont les références effectivement examinées. Aucune analyse IL, réflexion, décompilation, récupération du SDK ou validation serveur effectuée à ce stade.

## Références fournies et empreintes SHA-256

| Archive | SHA-256 | Contenu observé |
|---|---|---|
| discordpopup-cuao.zip | 8A2BDA17BBDABB00AAAADA3456CC6DF24F2CF2DBEC932159C3AAB5779F36F38B | DiscordPopup.dll, 8192 octets |
| easyserver34-431n.zip | 5EBB33DFC18C8CEBA6B7553D6BCC8C67859B759C432274B772975D1F25CB9D92 | EasyServer/EasyServer.dll, 7356928 octets ; EasyServer-Plugin-Guide.md, 16571 octets |
| mightymoosecore_150-afph.zip | 1845EF3D57896DC6908DA45C051658B0C38947AAE46B805077EF2F50990C0136 | MightyMooseCore.dll ; 4 DLL Nito ; configuration, dépendances et notes de version |
| chronicler_1120-5pbh(1).zip | 0C9686D92CF2D9D31C3AC1E1A4D2F908B1D5D8A5297C8F17CC553B6E57E793F6 | Chronicler.dll ; System.Data.SQLite.dll ; SQLite.Interop.dll ; configuration et notes |
| chronicler_1120-5pbh.zip | 0C9686D92CF2D9D31C3AC1E1A4D2F908B1D5D8A5297C8F17CC553B6E57E793F6 | Identique octet pour octet au précédent selon SHA-256 ; une seule référence logique conservée |
| nid-chattags_2140-2osu.zip | A2A4B1DD79337041CE2CE160118FF4D0C437C7FA80367A0271EBBCD702F1185F | Mods/NidToolbox/Modules/Eco.Nid.ChatTags.dll, 364544 octets |

Aucun fichier source C# ni fichier de licence identifiable dans ces six inventaires. Cela ne démontre pas une absence de licence dans les métadonnées des DLL ou sur les pages des auteurs.

## EasyServer 3.4

Le guide joint décrit un pont découvert par réflexion : EasyServerManifest, EasyServerInfo, EasyServerActions, EasyServerRun, EasyServerSettings, EasyServerSetSetting. Ce sont des conventions EasyServer, pas des méthodes Eco garanties. Il décrit des cartes, champs et confirmations, et annonce un rafraîchissement des informations toutes les 15 secondes ainsi que des actions réservées aux administrateurs. Ces garanties n’ont pas été vérifiées dans la DLL.

Point critique : le guide qualifie EasyServer de panneau web. Il ne prouve donc pas que son interface puisse être utilisée comme interface native dans Eco, exigence du projet. Vérifier le mécanisme réel avant de choisir l’architecture graphique. La liste de pages du pont ne constitue pas un inventaire exhaustif des fonctions. Propriétés, lois, déplacements d’objets, sauvegardes et outils Monde restent à auditer dans une source autorisée ou via un serveur distant.

## Chronicler 1.12.0 et MightyMooseCore 1.5.0

Les Dependencies.txt et notes de version déclarent Eco Server 0.14.0.0. Chronicler déclare MightyMooseCore 1.5.0. Ne pas étendre cette compatibilité aux autres sous-versions.

Chronicler est installé sous Mods/MightyMoose/Chronicler. Le modèle expose RecordEvents=true, PerformanceCounterInterval=15, LogLevel=Information et DatabaseName=Chronicle. Les notes anciennes annoncent la suppression du choix StorageDirectory : la documentation en ligne peut être antérieure au binaire fourni. Le schéma SQLite réel et les migrations restent à examiner.

Les notes documentent notamment les déplacements d’objets au marteau, changements de texte, explosions, changements de spécialité, peinture et nettoyage. La liste complète des événements et callbacks reste à établir. Ne pas supposer une fonction de restauration.

La documentation des commandes confirme le parent Chronicler, alias Chron, et MyLocation, alias MyLoc, paramètres Radius (5), Page (1), autorisation Admin, RCON No. Donc /chron mylocation 5 2 désigne une recherche autour de la position de l’administrateur, rayon 5, page 2. Syntaxe documentée, pas testée en jeu. Préserver les recherches économiques Chronicler malgré la suppression des pages commerciales EasyServer.

MightyMooseCore fournit Nito.AsyncEx.Coordination.dll, Nito.AsyncEx.Tasks.dll, Nito.Collections.Deque.dll et Nito.Disposables.dll. Versions de ces DLL et dépendances transitives non encore vérifiées.

Le guide Linux signale que SQLite.Interop.dll livré pour Windows ne convient pas à Linux et propose des bibliothèques adaptées ou un environnement Docker. Ne pas copier automatiquement une DLL Windows dans une distribution Linux. Vérifier ABI, architecture, provenance et licences des remplacements.

## NidToolbox Chat Tags et Discord Popup

Archives composées uniquement de DLL. Commandes, événements, persistance, permissions, API et dépendances non encore établis. Ne pas attribuer à Discord Popup les fonctionnalités souhaitées sans preuve. La présence du chemin NidToolbox/Modules suggère une organisation modulaire mais ne prouve pas quelle version du cœur est requise.

## DiscordLink

Sources officielles consultées sur develop. LICENSE.txt contient GNU AGPL version 3. La compatibilité de l’ensemble et les obligations de redistribution doivent être examinées avant intégration ; aucune licence globale MIT n’est retenue.

Le csproj consulté annonce version 4.2.0 et net10.0, DSharpPlus et DSharpPlus.Commands 5.0.0, ConcurrentHashSet 1.3.0, UserSecrets 6.0.1, Logging.Console 8.0.1, Hyperlinq.Abstractions 1.3.0, Nito.AsyncEx.Coordination 5.1.2 et System.Linq.Async 7.0.0. Il référence MightyMooseCore et six assemblages Eco. La branche develop actuelle ne prouve pas la compatibilité avec Eco 0.14.0.0 : sélectionner et épingler une révision V14 vérifiée. Le PostBuild utilise cmd/xcopy, à adapter pour une compilation Linux.

Le README documente relais de chat, affichages, flux, snippets et rôles selon spécialisations, démographies et titres élus. Les villes et la migration des comptes doivent être vérifiées dans les modules et la persistance. Ne pas reprendre un accès administratif distant sans vérification native Eco à chaque action.

## Top Serveurs

Le site officiel renvoie vers https://api.top-serveurs.net/documentation. La documentation dynamique a ensuite été lue dans le navigateur : check-steam, check, check-ip, last, claim-steam et claim-username sont documentés. Les claims concernent une fenêtre de deux heures. Aucun appel authentifié ni versement effectué ; le module reste désactivé jusqu’à validation de l’identité et de la reprise après interruption. Ne pas confondre Top Serveurs avec VoteServeur ou TopGameServers, services différents.

## Sources consultées

- https://mod.io/g/eco/m/easyserver-for-evo-v14
- https://mod.io/g/eco/m/chronicler
- https://mod.io/g/eco/m/mightymoosecore
- https://mod.io/g/eco/m/nidtoolbox-chat-tags-module
- https://mod.io/g/eco/m/discord-popup
- https://mod.io/g/eco/m/discordlink
- https://github.com/MonzUn/MightyMooseDocs/blob/develop/chronicler/Main.md
- https://github.com/MonzUn/MightyMooseDocs/blob/develop/chronicler/Commands.md
- https://forum.play.eco/thread/2217-guide-sqlite-chronicler-on-linux/
- https://github.com/Eco-DiscordLink/EcoDiscordPlugin/blob/develop/LICENSE.txt
- https://github.com/Eco-DiscordLink/EcoDiscordPlugin/blob/develop/DiscordLink/DiscordLink.csproj
- https://github.com/Eco-DiscordLink/EcoDiscordPlugin/blob/develop/ProjectSetup.md
- https://top-serveurs.net/
- https://api.top-serveurs.net/documentation

Les descriptions EasyServer, Chronicler, MightyMooseCore, Chat Tags et Discord Popup ont ensuite été lues dans le navigateur. Les conditions de redistribution restent à établir. Les branches develop sont mobiles et devront être épinglées à des SHA avant toute dépendance de production.

## Complément après lecture des pages dynamiques

### EasyServer

La page mod.io confirme la version 3.4, cible Eco 14.2, auteur Orflash-EcoSim et interface web accessible depuis le menu du jeu. Elle annonce gestion des joueurs et sanctions, objets, propriétés, lois globales, outils Monde, nettoyage, monnaies, messages et sauvegardes. Elle décrit aussi des paramètres généraux à exclure conformément au cahier des charges. Son relais Discord utilise un webhook. Les niveaux owner/super-admin de ce panneau ne sont pas repris comme modèle de permission Sanctuary Core : le rang administrateur natif Eco reste requis. Rien ne démontre une interface native réutilisable telle quelle.

### Chat Tags

La page annonce Eco 13+, dépendance nid-core 1.0.3+ absente du ZIP fourni, configuration Configs/Mods/NidToolbox/ChatTags.json. Création, attribution, révocation, aperçu, couleurs hexadécimales, priorité (0 la plus haute), formatage, infobulles, tags auto-attribuables et OnDuty sont documentés. Les tags Manual et EMGroup sont distincts ; les tags démographiques sont annoncés comme futurs. Les signatures publiées de tag-pri et tag-config présentent des incohérences à résoudre avec le binaire, sans les recopier comme syntaxe garantie. Aucune source C# ni licence de copie identifiée. Auteur visible : nid.

### Discord Popup

La page annonce une fenêtre à la première connexion et les commandes /discord (joueur), /senddiscord <user> (administrateur). Le code d’invitation, sans préfixe discord.gg, est configuré dans Configs/DiscordPopup.eco. Installation de la DLL sous Mods, pas UserCode. Version annoncée 1.0, auteur MrJ0sh. Événement précis, clé persistante première connexion et compatibilité V14 restent à vérifier. Aucun lien natif à DiscordLink n’est établi.

### MightyMooseCore : source publique retrouvée

La page officielle pointe https://github.com/MonzUn/MightyMooseCore. L’arbre develop contient les sources Plugin, Storage, Events, EventConverter, Extensions, Features, Logger, Persistance et Message. Aucun fichier LICENSE détecté dans l’arbre consulté ; accès public et déclaration open source ne suffisent pas à établir les droits. Aucune source copiée dans Sanctuary Core.

Les fichiers consultés décrivent un plugin Eco.Moose utilisant IModKitPlugin, IInitializablePlugin, IShutdownablePlugin, IConfigurablePlugin et IGameActionAware ; initialisation et arrêt, conversion des événements et persistance sont séparés. Message.cs montre des appels à User.Msg, Player.OkBoxLoc et Player.OpenInfoPanel, et un envoi par boîte aux lettres. Ce sont des observations de develop, pas une preuve de compilation avec notre SDK cible. Les TODO de SendChatRaw incluent restrictions de salons et joueurs muets : ne pas reprendre ce chemin sans contrôle d’autorisation. Le csproj du cœur cible également net10.0.

DiscordLink develop observé à d762dbd0dea2cb1e89d53193f5e6cfb59dd5d676 ; ce SHA fixe la référence consultée, sans la qualifier de version V14 validée.

## Périmètre original après audit initial

Les intégrations tiers restent bloquées tant que leurs droits et API ne sont pas établis. Le travail indépendant a commencé sur les API documentées : ChatCommandHandler, ChatCommand avec ChatAuthorizationLevel.Admin, User.StrangeId, Player.IsAdmin, Player.OpenInfoPanel, User.Msg et Player.OkBox. Sources API : docs.play.eco (commandes, User, Player). Le guide Chronicler est un texte original ; il n’exécute pas de recherche. Aucun code tiers lu n’a été transcrit.

Les références de compilation sont acquises via le paquet officiel Eco.ReferenceAssemblies 0.14.2.1-beta-release-1106, .NET 10 ; aucun téléchargement local. Les tests de journalisation portent sur le vrai système de fichiers du runner GitHub, sans simulation du serveur. Le retour utilisateur sur 14.2/14.3 concerne les mods de référence, pas cette nouvelle DLL.

Preuve du premier périmètre, y compris Fly natif : https://github.com/giottin/Sanctuary-Core/actions/runs/49173193095. API Fly(User) et Player.Flying observées dans les docs Eco, compilées contre 14.2.1 ; aucun test en jeu. Les conditions de redistribution des intégrations restent distinctes de la visibilité publique.

## Inspection distante effective des métadonnées

L’outil original tools/SanctuaryCore.Audit et son workflow ont désormais inspecté les cinq archives officielles après concordance avec les empreintes des pièces jointes. Aucun mod exécuté, aucun corps de méthode décompilé ni binaire committé. Résultats : docs/BINARY_AUDIT.md ; preuve https://github.com/giottin/Sanctuary-Core/actions/runs/49174397738 .

Cette preuve complète les limites de l’inspection ZIP initiale : versions, frameworks, références et méthodes annotées de commandes ont été établis. La dépendance binaire Chat Tags est Eco.Nid.Core 2.14.0.0 ; les pages web plus anciennes ne suffisent pas. L’identité de DiscordPopup.dll est OpenLink 1.0.0.0, net8.0. Les quatre autres mods principaux inspectés ciblent net10.0. Schémas, méthodes de sauvegarde, autorisations réelles, événements abonnés et comportement complet restent à auditer et tester. Les métadonnées ne donnent aucun droit de copie.
