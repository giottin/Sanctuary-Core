# Sanctuary Core 0.1.0-alpha.1

Release publiée : https://github.com/giottin/Sanctuary-Core/releases/tag/v0.1.0-alpha.1

Première préversion expérimentale pour essais sur un serveur bêta sauvegardé.

### Téléchargement et installation

Télécharger **SanctuaryCore-v0.1.0-alpha.1-Eco14.2.1.zip** dans les fichiers joints, puis vérifier son empreinte avec **SHA256SUMS.txt**. Les archives « Source code » ne sont pas le paquet d’installation.

1. Arrêter le serveur de test et conserver une sauvegarde.
2. Extraire le dossier **Mods** du ZIP à la racine du serveur : **Mods/SanctuaryCore/SanctuaryCore.dll**.
3. Redémarrer puis utiliser **/sanctuary** avec un compte administrateur Eco.

Conserver les mods de référence : cette première version ne les remplace pas encore.

### Fonctions disponibles

- Panneaux natifs : accueil, guide Chronicler, diagnostic des assemblages et journal administratif.
- Notifications individuelles : information, avertissement et fenêtre.
- Vol administratif natif : **/sanctuaryfly fr**.
- Journal persistant UTC et textes français/anglais.
- Vérification du rang administrateur natif côté serveur à chaque commande.

Le panneau Chronicler est un guide ; les recherches restent celles du mod Chronicler installé.

### Vérifications et compatibilité

Compilation réussie sous Linux et Windows, avec les seize contrôles du journal et de la localisation. [Exécution de publication](https://github.com/giottin/Sanctuary-Core/actions/runs/50670114644).

Références de compilation : **Eco 0.14.2.1-beta-release-1106**, .NET 10. Les API Eco portent des annotations Windows. Aucun test de cette DLL sur serveur Eco en jeu : **la compatibilité de votre bêta 14.3 reste à vérifier par cet essai**.

### Périmètre restant

Propriétés, lois, récupération de véhicules, invisibilité, Monde/nettoyage, sauvegardes, monnaies, votes, Chat Tags et Discord restent à intégrer. Cette alpha constitue le premier module de la future suite.

Aucun binaire de mod tiers ni bibliothèque Eco dans le ZIP. Les licences de réutilisation des intégrations restent à vérifier. Journal : **Storage/Mods/SanctuaryCore/Audit**.
