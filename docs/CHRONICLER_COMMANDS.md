# Guide Chronicler — base du panneau natif

Syntaxes documentées, non testées par ce projet dans un serveur Eco :

| Exemple | Français | English |
|---|---|---|
| /chron | Liste des commandes | Command list |
| /chron mylocation 5 2 | Rayon 5 autour de l’administrateur, page 2 | Radius 5 around the administrator, page 2 |
| /chron location X Y Z 5 1 | Coordonnées, rayon 5, page 1 | Coordinates, radius 5, page 1 |
| /chron user Identifiant 1 | Événements d’un joueur, page 1 | Player events, page 1 |
| /chron me 1 | Vos événements, page 1 | Your events, page 1 |
| /chron ListEventTypes | Types d’événements disponibles | Available event types |

Parent : Chronicler, alias Chron. MyLocation, alias MyLoc : Radius par défaut 5 et Page par défaut 1 ; Admin, pas RCON selon la documentation consultée. Le rayon n’est pas une durée ; le second nombre est la page.

Les variantes par catégories et joueur doivent rester disponibles dans le mod original ; ne pas réduire l’adaptateur à ces six exemples. Recherches avancées et éventuelle restauration ne doivent être exposées qu’après vérification de leur comportement réel et des permissions.

Source : https://github.com/MonzUn/MightyMooseDocs/blob/develop/chronicler/Commands.md . Les textes du panneau sont centralisés dans Texts.cs et rédigés pour Sanctuary Core. Le guide ne lance pas les commandes.
