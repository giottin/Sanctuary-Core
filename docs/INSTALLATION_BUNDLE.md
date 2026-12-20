# Installation unique — alpha.2, Windows x64

Cette archive installe Sanctuary Core, Sanctuary Link et le moteur Chronicler complet avec MightyMooseCore et SQLite en une seule extraction. Sanctuary Link est recompilé dans SanctuaryCore.dll. Chronicler et ses dépendances conservent leurs DLL et chemins d’origine : ce n’est pas encore une fusion de tous les moteurs dans une seule DLL.

## Installation

1. Arrêter le serveur et sauvegarder le monde, Configs et Storage. Conserver notamment les fichiers Chronicler et DiscordLink existants.
2. Retirer les anciennes copies des DLL incluses pour éviter les doublons : ancienne SanctuaryCore.dll, DiscordLink.dll, Chronicler.dll, MightyMooseCore.dll et leurs anciennes dépendances. Ne pas supprimer leurs configurations ou leurs bases. Le fichier BUNDLE-MANIFEST.json donne les chemins du nouveau paquet.
3. Extraire une seule fois SanctuaryCore-v0.1.0-alpha.2-Windows-x64.zip à la racine du serveur, à côté de EcoServer.exe. Conserver la hiérarchie. Aucun téléchargement distinct de Chronicler ou de MightyMooseCore n’est nécessaire pour ce paquet.
4. Redémarrer. Examiner les erreurs de chargement, puis tester /chron, /chron mylocation 5 2, /sanctuary status fr et /sanctuarylink (alias /dl).
5. Sanctuary Link réutilise Configs/DiscordLink.eco et Storage/Mods/DiscordLink. Renseigner localement le token de votre bot et l’identifiant Discord, comme dans le plugin original. Le paquet ne contient aucun token. Un seul client doit utiliser ce token.

Les sous-commandes DiscordLink restent disponibles sous /sanctuarylink et /dl. Les 91 fichiers C# du module sont compilés ; aucun module upstream n’a été retiré. Les droits administratifs à distance exigent un compte lié vérifié et le rang administrateur Eco natif ; un rôle Discord seul ne suffit pas.

## Vérification en bêta

Compilation sur les références Eco 14.2.1 ; chargement réel sur votre bêta 14.3, connexion Discord, collecte d’événements et recherches SQLite restent à vérifier. Les tests de journal ne remplacent pas ces essais en jeu. Le paquet contient la bibliothèque SQLite native Windows fournie ; il n’est pas une distribution Linux.

EasyServer, Nid Chat Tags, Discord Popup et les autres fonctions du projet ne sont pas inclus dans cette alpha.2. Elle corrige le moteur Chronicler absent et intègre Sanctuary Link ; elle ne constitue pas encore le projet Sanctuary Core complet.

## Sources

/sanctuarysource est disponible à tous les joueurs. Le dépôt et l’archive CorrespondingSource contiennent Sanctuary Core, les sources adaptées de Sanctuary Link et les scripts de compilation. Chronicler/Core sont embarqués comme binaires d’origine, crédités séparément. Les données existantes ne sont ni migrées ni effacées automatiquement.
