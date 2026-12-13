# Tests et preuves

La compilation incluant le vol natif a réussi sur Ubuntu 24.04 et Windows Server 2022 : https://github.com/giottin/Sanctuary-Core/actions/runs/49173193095 (commit 7d4ab5e3722d4c2d5d40652edb8a5f6b1642d029).

Seize contrôles du stockage réel et de la localisation sont passés : réouverture durable, UTC, deux cents écritures concurrentes, intégrité JSON, limites et unicité, reprise après enregistrement interrompu, rejet des caractères de contrôle et des requêtes trop grandes, lecture au-delà de 256 Kio, retours à la ligne et textes FR/EN. Aucun serveur Eco simulé. Le run précédent 49173081778 expose les seize PASS.

Références : Eco.ReferenceAssemblies 0.14.2.1-beta-release-1106 ; SDK .NET 10.0.100. Le ZIP vérifie que notre DLL est la seule bibliothèque embarquée. Les annotations Windows des références Eco provoquent CA1416 : le support serveur Linux reste à valider malgré la compilation réussie.

## Validation en jeu requise, non effectuée

- Charger sur un serveur Eco de test sauvegardé ; vérifier enregistrement des commandes et panneaux FR/EN.
- Tester chaque commande comme joueur ordinaire, administrateur, puis après démotion ; tester invocation directe et console/hors ligne.
- Vérifier les trois notifications, entrées invalides et déconnexion durant l’envoi ; distinguer livraison au client et lecture.
- Basculer le vol deux fois ; comparer mouvement, Flying et journal.
- Retirer les droits d’écriture du stockage : une intention non journalisée doit empêcher l’action. Rapprocher les résultats incertains avant toute répétition.
- Redémarrer et vérifier persistance, changement de jour UTC et lecture bornée.
- Refaire sur le véritable serveur Linux et le numéro exact de bêta 14.3.

Aucun test en jeu de cette nouvelle DLL. Les autres intégrations ne sont pas livrées. Le retour utilisateur sur les mods de référence est distinct de ces preuves.
