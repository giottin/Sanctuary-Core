# Architecture cible corrigée : une seule entité

## Contrat utilisateur

Un projet global, une DLL gérée principale SanctuaryCore.dll, une interface administrative et un seul paquet d'installation. Tous les modules retenus doivent fonctionner sans installation séparée des anciens mods. SQLite et ses composants natifs peuvent être des bibliothèques techniques du même paquet ; ils ne constituent pas une deuxième suite administrative.

Ne pas confondre « une seule installation » et « un guide qui appelle des commandes d'autres mods ». Le moteur d'historique doit enregistrer et interroger les événements depuis le produit lui-même.

## Modules internes requis

Interface ; autorisations natives ; propriétés ; lois ; objets/véhicules ; Monde/météo/temps/météorite/pollution ; nettoyage ; historique de gameplay complet ; monnaies ; notifications/planification ; Chat Tags ; Discord/liaisons/rôles/Popup ; votes ; administration ; sauvegardes ; logs ; inventaire des mods ; localisation.

Le journal administratif et l'historique de gameplay sont des services distincts du même produit. Cette séparation ne justifie aucune installation externe.

## État du code

Seul le socle AdminCommands, Texts et AuditJournal existe aujourd'hui. La capture des événements, SQLite et les recherches de gameplay ne sont pas intégrés. L'alpha 0.1.0 ne doit pas être présentée comme une réalisation de l'architecture cible.

Le panneau de développement indique cette absence. Aucun adaptateur vide, fausse requête ou redirection vers /chron externe ne vaut une implémentation.

## Conditions d'intégration et distribution

Reprendre uniquement du code dont les sources et droits de réutilisation sont établis ; conserver crédits et licences. La fusion binaire à l'aveugle de DLL sans droits ni test ne constitue pas une recompilation maintenable. À défaut de sources autorisées, réimplémenter intégralement et comparer les fonctionnalités réelles.

Le contrat config/distribution-contract.json répertorie les capacités encore absentes. Une release de remplacement ne peut être publiée tant qu'elles sont incomplètes. Le ZIP de développement contient ce manifeste, notre DLL et la documentation ; aucune bibliothèque Eco embarquée.

L'indicateur déclaratif n'est pas une preuve de parité : l'intégration doit aussi posséder code fonctionnel, compilation, tests adaptés et état de validation en jeu explicitement documenté. Les assertions de publication actuelles empêchent de republier le socle comme la suite autonome.

## Persistance et migration

Préserver les bases d'historiques existantes. Établir le schéma réel et la correspondance des identités avant import ; ne pas inventer une migration à partir des seuls noms de commandes. Garantir un écrivain par base et un propriétaire de chaque capture, relais, annonce, nettoyage ou récompense afin d'éviter les doublons.
