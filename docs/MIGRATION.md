# Installation et données existantes

Alpha.2 réunit Sanctuary Core, Sanctuary Link et les binaires Chronicler/Core dans un seul paquet. [Procédure](INSTALLATION_BUNDLE.md).

Arrêter et sauvegarder le serveur avant remplacement. Retirer les anciennes copies des DLL incluses, y compris DiscordLink.dll, pour empêcher le double chargement. Conserver les configurations et Storage. Les emplacements d’origine Chronicler et DiscordLink restent utilisés ; aucune conversion ni suppression automatique de base n’est effectuée.

Ne pas retirer les autres mods dont les fonctions ne sont pas incluses dans cette alpha. Si d’autres mods consomment MightyMooseCore, conserver une seule copie compatible du Core et de ses dépendances.

Après installation, vérifier les erreurs de chargement, l’accès à une ancienne recherche et l’enregistrement d’un événement nouveau. Pour Discord, vérifier le maintien des liaisons, la réception du chat et les rôles. N’utiliser qu’un client pour le token du bot.

Une future réécriture Chronicler devra définir et tester sa compatibilité avec les données existantes avant de remplacer le moteur actuel.
