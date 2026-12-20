# Historique de gameplay intégré à Sanctuary Core

## Cible obligatoire

Le moteur d'historique doit être interne à Sanctuary Core et distribué dans SanctuaryCore.dll. L'installation finale ne doit pas nécessiter Chronicler.dll, MightyMooseCore.dll ni l'installation d'un deuxième mod. SQLite et ses bibliothèques natives peuvent être des composants techniques du même paquet d'installation.

La séparation entre historique de gameplay et journal administratif est une séparation de données et de responsabilités à l'intérieur du même produit, pas une instruction d'installer Chronicler séparément.

L'intégralité des capacités compatibles de la référence reste requise : enregistrement réel, recherches avancées, filtres joueur/position/zone/période, toutes les familles d'événements, pagination, permissions, persistance, migration et validation Linux. Aucun simple journal générique ne peut être présenté comme un remplacement complet.

## État réel

L'alpha 0.1.0 n'embarque aucun moteur d'historique : son panneau Chronicler est un guide. Elle ne remplit donc pas l'objectif autonome. La suppression de Chronicler externe explique la commande inconnue /chron signalée par l'utilisateur.

Aucune nouvelle release ne doit être présentée comme suite autonome avant l'intégration effective et la vérification des capacités demandées. Le panneau en développement doit afficher l'absence du moteur, sans inviter à exécuter des commandes inexistantes.

## Blocage de reprise intégrale du code

Les archives fournies ne contiennent pas le code C# de Chronicler. La documentation publique est de la documentation, pas ses sources. Le dépôt MonzUn/Chronicler n'est pas accessible (404 lors de la vérification). Le profil professionnel public de l'auteur décrit explicitement ce projet Eco comme closed source.

Sources :
- https://se.linkedin.com/in/daniel-bengtsson-2ba49498
- https://github.com/MonzUn/MightyMooseDocs/tree/develop/chronicler

La reprise/recompilation du code original nécessite des sources utilisables et des droits de modification/fusion/redistribution. À défaut, une réimplémentation originale complète doit être construite et comparée à la matrice ; elle ne doit pas être présentée comme Chronicler réintégré sur la base de quelques commandes.

## Référence technique

Archive 1.12.0, dépendance déclarée MightyMooseCore 1.5.0. Les deux ZIP fournis sont identiques selon SHA-256. L'audit binaire a observé net10.0 et System.Data.SQLite 1.0.114.0. Les versions déclarées dans les notes ne prouvent pas la compatibilité avec toute bêta 14.3.

Les historiques existants doivent être préservés. Ni schéma SQLite deviné, ni migration destructive, ni attribution rétroactive d'événements. Vérifier les divergences documentation/binaire sur StorageDirectory et l'ABI SQLite Linux avant migration.
