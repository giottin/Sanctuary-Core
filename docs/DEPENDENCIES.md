# Dépendances et compatibilité

État initial du 13 décembre 2026 : aucune chaîne de compilation Eco validée.

| Élément | Version / preuve | Vérification restante |
|---|---|---|
| Eco Server | 0.14.0.0 déclaré dans les ZIP Chronicler/Core | Version exacte de Sanctuary, OS, architecture, runtime et assemblages officiels |
| Chronicler | 1.12.0, notes du ZIP | API, schéma SQLite, dépendances transitives et droits |
| MightyMooseCore | 1.5.0, Dependencies.txt Chronicler | API et conflits avec autres mods dépendants |
| Nito.AsyncEx.Coordination / Tasks / Deque / Disposables | Quatre DLL dans le ZIP Core | Versions binaires et licences non encore inspectées |
| System.Data.SQLite / SQLite.Interop | Deux DLL dans le ZIP Chronicler | Version et ABI native ; alternative Linux à vérifier |
| EasyServer | Archive easyserver34 | Version d’assemblage, runtime et API Eco non vérifiés |
| Chat Tags | Archive nid-chattags_2140 | Version binaire, cœur NidToolbox requis et API non vérifiés |
| Discord Popup | Archive discordpopup | Version binaire, runtime et références non vérifiés |
| DiscordLink develop | csproj version 4.2.0, net10.0 | Sélectionner une révision V14 compatible, pas la tête mobile par défaut |

## DiscordLink : références déclarées par le projet consulté

Assemblages Eco : Eco.Core, Eco.Gameplay, Eco.Plugins, Eco.Shared, Eco.Simulation, Eco.WorldGenerator. Référence directe MightyMooseCore. Les versions d’assemblage ne sont pas fixées par ce csproj : elles doivent être vérifiées sur les DLL exactes.

NuGet : ConcurrentHashSet 1.3.0 ; Microsoft.Extensions.Configuration.UserSecrets 6.0.1 ; Microsoft.Extensions.Logging.Console 8.0.1 ; NetFabric.Hyperlinq.Abstractions 1.3.0 ; Nito.AsyncEx.Coordination 5.1.2 ; System.Linq.Async 7.0.0 ; DSharpPlus et DSharpPlus.Commands 5.0.0 (ou projets locaux si présents). Ceci n’est pas encore le graphe retenu pour Sanctuary Core.

Source : https://github.com/Eco-DiscordLink/EcoDiscordPlugin/blob/develop/DiscordLink/DiscordLink.csproj

## Acquisition reproductible prévue

Le guide officiel DiscordLink indique le modkit sur Play.Eco. URL exacte du paquet, droits d’accès et redistribution, version V14, SHA-256 et liste des références restent à établir. Aucun SDK récupéré sur la machine personnelle, aucun faux SDK généré et aucune référence propriétaire committée.

Avant compilation : verrouiller la version Eco et les empreintes des références, sélectionner un SDK .NET compatible et documenter une source officielle accessible aux runners GitHub Actions. Si cette source nécessite authentification, utiliser les secrets GitHub, jamais des identifiants dans le dépôt. Ne pas adopter net10.0 uniquement parce que develop l’utilise.

Les workflows futurs devront distinguer contrôle documentaire, tests du noyau indépendant, compilation de l’adaptateur Eco et validation réelle du serveur. Aucun contrôle documentaire réussi ne vaut compilation du mod.

## Linux

SQLite.Interop.dll Windows n’est pas une preuve de compatibilité Linux. Vérifier architecture x64/arm64, ABI, runtime .NET, chargement de la bibliothèque native et permissions. Le PostBuild DiscordLink basé sur cmd/xcopy nécessite un remplacement portable. Ne pas retirer MightyMooseCore d’une installation tant que ses autres consommateurs n’ont pas été inventoriés.

Guide : https://forum.play.eco/thread/2217-guide-sqlite-chronicler-on-linux/

## Acquisition officielle débloquée

Le catalogue officiel NuGet et docs.play.eco confirment Eco.ReferenceAssemblies 0.14.2.1-beta-release-1106, propriétaire StrangeLoopGames, net10.0. Ce paquet exact est désormais référencé par SanctuaryCore.csproj, avec PrivateAssets=all. Les workflows épinglent .NET SDK 10.0.100 et les actions GitHub par SHA. Aucun paquet Eco n’est committé ni inclus dans le ZIP (liste blanche de notre seule DLL). Le fichier de verrouillage restauré est conservé comme preuve dans l’artefact CI ; son intégration au dépôt reste à faire.

https://www.nuget.org/packages/Eco.ReferenceAssemblies/0.14.2.1-beta-release-1106
https://docs.play.eco/api/server/index.html

Le retour utilisateur rapporte les mods de référence fonctionnels sur 14.2 et probablement la bêta 14.3 ; il est distinct de nos tests. Version exacte 14.3 et architecture serveur non identifiées. Compilation sur les références 14.2.1 ne certifie pas 14.3.

## Métadonnées vérifiées sur les ZIP exacts

Voir BINARY_AUDIT.md et le run https://github.com/giottin/Sanctuary-Core/actions/runs/49174397738 . EasyServer 3.4.0.0, Chronicler 1.12.0.0, MightyMooseCore 1.5.0.0 et Chat Tags 2.14.0.0 ciblent réellement .NET 10. DiscordPopup.dll porte l’identité OpenLink 1.0.0.0 et cible .NET 8. Chat Tags référence Eco.Nid.Core 2.14.0.0 (absent), Newtonsoft.Json 13.0.0.0 et PropertyChanged 3.4.2.0. SQLite est 1.0.114.0 ; Nito Coordination/Tasks 5.1.2.0, Deque 1.1.1.0, Disposables 2.2.1.0. Ces versions d’assemblages ne sont pas toutes les versions de paquets NuGet.

La compilation originale avec le vol et les seize contrôles a réussi sous Linux/Windows : https://github.com/giottin/Sanctuary-Core/actions/runs/49173193095 . CA1416 reste signalé ; compatibilité serveur Linux et bêta 14.3 non certifiées.
