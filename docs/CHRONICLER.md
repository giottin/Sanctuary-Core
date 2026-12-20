# Historique Chronicler embarqué

Correction alpha.2 : le vrai moteur Chronicler 1.12.0, MightyMooseCore 1.5.0, SQLite et les fichiers fournis sont copiés dans le même paquet d’installation Sanctuary Core. L’absence de sources C# n’empêche pas de conserver et d’embarquer le binaire existant.

Le moteur n’est pas encore réécrit ni recompilé dans SanctuaryCore.dll. Ses commandes et sa collecte restent celles du binaire d’origine. /sanctuary chronicler indique si son assembly est chargée ; cela ne prouve pas l’état de SQLite ou de la collecte. Vérifier en jeu une action réelle et sa recherche /chron.

Une réécriture indépendante du moteur à partir de son comportement reste envisageable. La sélection des fonctions à conserver ou retirer doit être fixée avec l’utilisateur avant cette étape. Aucune suppression de fonction Chronicler ni modification du format de sa base n’est effectuée par ce paquet.

[Installation unique](INSTALLATION_BUNDLE.md). Ne pas installer une deuxième copie de Chronicler/Core. Conserver les données existantes.
