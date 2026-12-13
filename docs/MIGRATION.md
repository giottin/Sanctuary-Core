# Migration

Aucune migration des mods de référence dans 0.1.0-alpha.1. Ne supprimer aucune de leurs DLL, configurations ou bases lors de l’installation du module initial. Notre journal est distinct des historiques Chronicler.

Avant une intégration future : inventorier les versions et autres consommateurs MightyMooseCore/NidToolbox, sauvegarder bases et configurations hors ligne, identifier les identités stables et comparer les schémas sur copies de test. Préserver historiques, tags, comptes Discord liés et monnaies existantes. Aucun import destructif en production ni mise à niveau irréversible sans validation.

À la bascule, un seul propriétaire par tâche : écrivain SQLite, capture d’événements, bot/relais, annonce, nettoyage et récompense. Prévenir les doubles opérations. Documenter les mods à retirer seulement quand les adaptateurs réels sont livrés et testés. Aucun retrait de MightyMooseCore sans vérifier tous ses dépendants.
