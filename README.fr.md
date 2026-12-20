# Sanctuary Core

Objectif : une seule installation Sanctuary Core réunissant les fonctions administratives retenues. Le projet complet reste en cours.

## Alpha.2 : intégration réelle de Sanctuary Link et historique embarqué

Les 91 fichiers C# de DiscordLink 4.2.0 sont repris et compilés directement dans **SanctuaryCore.dll**, sous le nom **Sanctuary Link**. Aucun DiscordLink.dll séparé n’est nécessaire. Les modules upstream sont conservés ; la commande Eco devient /sanctuarylink avec alias /dl. La configuration et le stockage DiscordLink existants restent compatibles.

Le paquet Windows x64 inclut aussi **le vrai Chronicler 1.12.0**, MightyMooseCore 1.5.0 et SQLite : un seul ZIP à installer. Ces moteurs restent des DLL d’origine à l’intérieur du paquet ; ils ne sont pas encore réécrits dans SanctuaryCore.dll. L’absence de fichiers C# n’empêche pas cet embarquement binaire.

[Installation unique](docs/INSTALLATION_BUNDLE.md) · [Notes alpha.2](docs/RELEASE_NOTES_0.1.0-alpha.2.md) · [Sources upstream](vendor/SanctuaryLink/UPSTREAM.md)

## État et limites

EasyServer, Nid Chat Tags, Discord Popup et les autres fonctions du cahier des charges restent à intégrer. Ne pas confondre cette alpha avec le projet complet. Le journal administratif JSONL de Sanctuary Core reste distinct de l’historique de gameplay SQLite de Chronicler.

Compilation distante sur références officielles Eco 14.2.1, Linux et Windows. La présence des types Sanctuary Link dans SanctuaryCore.dll et l’absence de dépendance à DiscordLink.dll sont contrôlées dans le binaire. Les essais en jeu sur la bêta 14.3, la connexion Discord et les requêtes Chronicler restent à effectuer.

## Sources et attribution

Sanctuary Link est une adaptation de DiscordLink par MonzUn, R3sist3nt, Spoffy et contributeurs, sous GNU AGPL v3. Les sources adaptées sont dans vendor/SanctuaryLink ; /sanctuarysource donne accès au dépôt à tous les joueurs. Sanctuary Core et son intégration Sanctuary Link sont distribués sous cette licence. Les binaires Chronicler/Core et les bibliothèques conservent leurs attributions et conditions propres.

No More Books reste exclu.
