# Migration vers le mod unique

La cible est une seule installation Sanctuary Core et la suppression du besoin d'installer séparément les anciens mods administratifs. Les recommandations de conserver les anciens mods concernaient uniquement l'alpha incomplète, pas l'architecture finale.

Aucune migration opérationnelle n'existe dans 0.1.0-alpha.1. Cette version ne peut donc pas encore remplacer Chronicler ni conserver seule la collecte d'événements. Ne pas supprimer leurs données. Le journal JSONL initial n'est pas la base de gameplay.

Avant une future bascule complète : sauvegarder les bases/configurations, inventorier les autres consommateurs de MightyMooseCore/NidToolbox, vérifier schémas et identités sur copies de test, importer sans pertes, vérifier les historiques après redémarrage, puis désactiver les anciens enregistreurs. Aucun accès concurrent incompatible aux bases.

Les comptes Discord liés, tags, monnaies et historiques doivent être préservés. Un seul propriétaire par flux/bot/tâche/récompense. Le retrait des anciens mods ne pourra être documenté comme procédure valide qu'une fois le remplaçant complet construit et vérifié.

Le blocage de source et les capacités manquantes sont dans CHRONICLER.md, LICENSE_AUDIT.md et config/distribution-contract.json. Aucun ancien mod ne devient une dépendance finale par défaut.
