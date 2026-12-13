# Installation expérimentale

Code compilé contre Eco 14.2.1, tests du journal réussis, aucune validation en jeu. Utiliser un serveur de test sauvegardé. Cette première version ne remplace pas encore tous les mods administratifs.

1. Obtenir l’artefact SanctuaryCore-experimental-Eco14.2.1 d’un run Actions réussi : ZIP, SHA256SUMS.txt et verrouillage des références.
2. Vérifier l’empreinte du ZIP puis arrêter le serveur.
3. Extraire Mods/SanctuaryCore/SanctuaryCore.dll à la racine du serveur en conservant la hiérarchie. Aucune autre DLL fournie.
4. Autoriser le compte serveur à créer Storage/Mods/SanctuaryCore/Audit.
5. Redémarrer, vérifier les erreurs de chargement, puis /sanctuary comme administrateur natif.

Conserver les mods de référence : leurs commandes, bases et bots ne sont pas remplacés par ce premier périmètre. Vérifier les conflits de noms avec les autres mods.

Mise à jour : arrêter le serveur, sauvegarder notre stockage, remplacer seulement notre DLL et redémarrer. Désinstallation : arrêter le serveur et retirer notre DLL. Aucune suppression de journal ni restauration du monde.

Linux : compilation et journal testés sur Ubuntu, mais API Eco annotée Windows. Le chargement et chaque commande doivent être validés sur le vrai serveur Linux. La bêta 14.3 exacte reste à vérifier.
