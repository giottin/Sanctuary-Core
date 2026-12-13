# Objets et récupération de véhicules

Aucun outil de recherche, déplacement ou récupération d’objet implémenté dans cette première version. Aucune destruction/recréation ni téléportation simulée. La conservation intégrale des fonctions compatibles de la référence reste une exigence.

Avant implémentation : identifier l’objet par une identité stable, ses propriétaires, composants et position réelle ; vérifier les mécanismes natifs de déplacement et les contraintes de thread. Préserver inventaire, contenu, droits, orientation, données et associations. Une opération ne doit jamais provoquer duplication ou perte d’inventaire.

Le formulaire futur doit présenter objet et destination, valider les coordonnées et demander confirmation avant mutation. Tester véhicules vanilla et moddés, machines, stockages, multiblocs et composants particuliers sur un serveur sauvegardé. Si la conservation n’est pas démontrée pour une catégorie, ne pas proposer un déplacement prétendument sûr. Le diagnostic d’assemblages initial ne remplace pas un registre d’objets du monde.
