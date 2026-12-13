# Chronicler

Archive de référence 1.12.0, dépendance déclarée MightyMooseCore 1.5.0, cible déclarée Eco 0.14.0.0. Le retour utilisateur rapporte un fonctionnement en 14.2 et probablement bêta 14.3 ; il ne remplace pas une validation de notre adaptateur. Les deux ZIP fournis sont identiques selon SHA-256.

Chronicler doit rester le système d’historiques de gameplay. Le journal administratif Sanctuary Core est distinct. Les événements économiques Chronicler ne sont pas supprimés avec les pages commerciales EasyServer. Les commandes et recherches avancées restent des exigences, sans restauration supposée.

Le panneau /sanctuary chronicler contient un guide original FR/EN ; il ne lit pas SQLite et n’exécute aucune recherche. Conserver Chronicler installé pour ses véritables commandes. Aucun enregistrement ou résultat n’est simulé.

Le modèle fourni expose RecordEvents, PerformanceCounterInterval, LogLevel et DatabaseName. La documentation en ligne et les notes divergent sur StorageDirectory : vérifier le schéma/configuration réels avant migration. Sous Linux, la bibliothèque native SQLite fournie doit être rapprochée du runtime et de l’ABI.

Documentation officielle : https://github.com/MonzUn/MightyMooseDocs/tree/develop/chronicler ; guide Linux : https://forum.play.eco/thread/2217-guide-sqlite-chronicler-on-linux/ . Les droits de copie et l’API de l’adaptateur restent à établir.
