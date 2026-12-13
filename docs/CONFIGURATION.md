# Configuration actuelle

Le module initial ne crée aucun fichier de configuration Eco et ne modifie aucun réglage général du serveur. Aucun token ni service distant nécessaire.

Section et langue sont des paramètres explicites de /sanctuary ; fr par défaut. Les notifications individuelles acceptent info, warning ou popup et une cible connectée. Le journal est fixé sous Storage/Mods/SanctuaryCore/Audit, au format UTC quotidien. L’interface montre cinquante entrées du jour, sans suppression automatique. Ces limites ne sont pas encore éditables.

Les paramètres futurs de modules, horaires Europe/Paris, nettoyage, Discord, votes, étoiles et monnaie restent à implémenter. Ils ne doivent pas recréer un éditeur général des fichiers Eco. Les fonctions automatiques devront rester désactivées tant qu’elles ne sont pas explicitement configurées et validées. Aucun exemple contenant un secret n’est livré.
