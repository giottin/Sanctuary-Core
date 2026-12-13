# Audit des métadonnées des DLL

Exécuté intégralement sur GitHub Actions : https://github.com/giottin/Sanctuary-Core/actions/runs/49174397738 . Les cinq ZIP officiels correspondent exactement aux SHA-256 des pièces jointes. Aucun code tiers exécuté ou décompilé ; PEReader/System.Reflection.Metadata uniquement. Rapport JSON en artefact et synthèse dans le résumé du job. Les sources et l’outil permettent de le régénérer.

| Fichier / assemblage | Version observée | Framework réel |
|---|---|---|
| EasyServer | 3.4.0.0 | .NETCoreApp v10.0 |
| Chronicler | 1.12.0.0 | .NETCoreApp v10.0 |
| MightyMooseCore | 1.5.0.0 | .NETCoreApp v10.0 |
| Eco.Nid.ChatTags | 2.14.0.0 | .NETCoreApp v10.0 |
| DiscordPopup.dll / OpenLink | 1.0.0.0 | .NETCoreApp v8.0 |
| System.Data.SQLite | 1.0.114.0 | .NETStandard v2.1 |
| Nito.AsyncEx.Coordination | 5.1.2.0 | .NETStandard v2.0 |
| Nito.AsyncEx.Tasks | 5.1.2.0 | .NETStandard v2.0 |
| Nito.Collections.Deque | 1.1.1.0 | .NETStandard v2.0 |
| Nito.Disposables | 2.2.1.0 | .NETStandard v2.1 |

## Dépendances importantes

- EasyServer référence Eco.WebServer et ASP.NET Core MVC/Authorization/Routing 10.0.0.0, confirmant une architecture web ; pas une preuve d’interface native réutilisable telle quelle.
- Chronicler référence MightyMooseCore 1.5.0.0 et System.Data.SQLite 1.0.114.0.
- Chat Tags référence **Eco.Nid.Core 2.14.0.0**, Newtonsoft.Json 13.0.0.0 et PropertyChanged 3.4.2.0. Le minimum nid-core 1.0.3+ de la page web n’est pas une preuve de compatibilité binaire.
- MightyMooseCore référence ConcurrentCollections 1.3.0.0, Configuration/UserSecrets/Abstractions 6.0.0.0 et Nito.AsyncEx.Coordination 5.1.2.0.
- Nito.Disposables référence System.Collections.Immutable 1.2.5.0. Le runtime et les autres mods doivent fournir des dépendances compatibles ; elles ne sont pas toutes contenues dans les ZIP.
- OpenLink référence System.Runtime 8.0.0.0 et Eco.Core/GamePlay/Shared ; son identité diffère du nom de fichier DiscordPopup.dll. Vérifier les collisions d’identité et le chargement effectif.

Les versions d’assemblages Eco observées sont 1.0.0.0 : elles ne révèlent pas à elles seules la version complète du jeu. Ne pas déduire une compatibilité 14.3 de ce numéro ou du seul framework.

## Déclarations de commandes

L’outil a trouvé 87 méthodes annotées ChatCommand/ChatSubCommand dans Chronicler, 11 dans MightyMooseCore, 47 dans Chat Tags et 2 dans OpenLink. Aucun résultat de ce filtre ne constitue une liste exhaustive des routes HTTP/RPC. Les noms de méthodes et paramètres ne sont pas des syntaxes de chat garanties : alias, valeurs par défaut, autorisation et comportement doivent être rapprochés des attributs et tests.

Chronicler expose notamment des familles position/joueur pour blocs, objets, inventaires, déchets, arbres, plantes, animaux, propriétés et monnaies ; ainsi que civics, professions, personnages, connexions et ordres de travail. OpenLink déclare SendDiscord(source, target) et Discord(source).

Cette inspection ne prouve ni droit de redistribution, ni schéma SQLite, ni thread d’exécution, ni comportement fonctionnel ou performance en jeu. Les conditions de réutilisation restent dans LICENSE_AUDIT.md.
