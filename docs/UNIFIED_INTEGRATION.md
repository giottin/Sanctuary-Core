# Rectification du périmètre

Le défaut remonté (/chron inconnu après retrait de Chronicler) est cohérent avec le code livré : aucune capture/recherche n'était implémentée et le panneau était seulement un guide. L'alpha ne réalisait pas la demande d'installation unique.

La cible est maintenant écrite sans ambiguïté dans README, ARCHITECTURE, CHRONICLER, MIGRATION et le contrat de distribution : une seule DLL gérée et un seul paquet, aucun ancien mod à installer séparément, SQLite natif permis. Toutes les fonctions demandées restent à intégrer, sans réduction de Chronicler à un journal basique.

Le code de l'interface doit indiquer l'absence du moteur sans proposer ses commandes comme fonctionnelles. Le workflow refuse une nouvelle publication tant que le contrat reste incomplet ; il ne constitue pas un remplacement du code manquant.

Pour une fusion fidèle de l'original, il manque les sources et droits de réutilisation Chronicler. Le profil de l'auteur mentionne explicitement closed source : https://se.linkedin.com/in/daniel-bengtsson-2ba49498 . Le dépôt de documentation n'est pas un dépôt de ce code. La réimplémentation indépendante complète demeure une alternative, avec comparaison de toutes les familles d'événements, requêtes, permissions et migrations.

Aucune nouvelle release autonome complète n'a été produite par cette rectification. Aucun DLL tiers n'a été embarqué sans autorisation et aucun historique existant n'a été modifié.
