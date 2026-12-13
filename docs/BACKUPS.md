# Sauvegardes

Aucun outil de sauvegarde Eco implémenté dans cette première version. Ne pas confondre le journal JSONL durable avec une sauvegarde du monde ou de SQLite. Aucune sauvegarde existante n’est effacée ni restaurée par Sanctuary Core.

Le futur module doit utiliser le mécanisme officiel compatible avec la version exacte du serveur, présenter état/date/erreurs et assurer la cohérence des bases associées. Une copie pendant écriture ne doit pas être présentée comme restaurable sans preuve. La restauration du monde doit être validée hors ligne sur un serveur de test, pas lancée de manière destructive en cours de jeu.

Avant tout essai de l’alpha, conserver une sauvegarde de test et notre stockage Storage/Mods/SanctuaryCore. Le contenu Chronicler doit être traité avec sa procédure SQLite propre. Les sauvegardes, migrations et restaurations restent des validations obligatoires de la suite complète.
