# Matrice des fonctionnalités

## Mise à jour alpha.2

Sanctuary Link reprend les 91 fichiers C# DiscordLink et compile son moteur dans SanctuaryCore.dll. Chronicler 1.12.0, Core 1.5.0, SQLite et les fichiers d’origine sont embarqués dans le même paquet. Ces deux changements remplacent la situation de l’alpha initiale décrite ci-dessous. Le moteur historique n’est pas encore réécrit dans notre assembly. Les autres intégrations du tableau restent à réaliser. Voir INSTALLATION_BUNDLE.md et RELEASE_NOTES_0.1.0-alpha.2.md.

## Périmètre et état initial

État au 13 décembre 2026. Décision fonctionnelle et état technique sont distincts. Un premier périmètre original est implémenté : panneaux natifs accueil/diagnostic/journal et état explicite de l’historique absent et notifications individuelles, avec journal JSONL et textes FR/EN. Compilation Linux/Windows et seize contrôles de stockage/localisation réussis. Aucun test en jeu effectué. Les autres intégrations ci-dessous ne sont pas livrées. Les lignes ci-dessous restent dans le périmètre même lorsqu’elles sont bloquées.

| Module / fonction | Décision demandée | Réutilisation / validation restante |
|---|---|---|
| Accueil, navigation, joueurs et confirmations | Conserver et adapter | Interface native Eco à établir ; EasyServer décrit un panneau web |
| Propriétés, recherche, ajout de propriétaire administrateur | Conserver | API native, contrôle serveur, confirmation et audit à vérifier ; aucun transfert automatique |
| Lois actives et globales | Conserver | Création, modification, activation selon API réelle ; audit obligatoire |
| Events EasyServer | Supprimer | Remplacer par le moteur historique interne complet ; éviter doubles enregistrements |
| Trades, échanges, historiques de fabrication EasyServer | Supprimer | Ne pas supprimer les événements économiques Chronicler |
| Configuration générale Eco et règles de progression | Supprimer | Aucun éditeur indirect de configuration Eco |
| Page Outils et page promotionnelle Mods et Plugins | Supprimer | Déplacer seulement les outils explicitement requis |
| Objets : recherche, propriétaire, position, téléportation | Conserver intégralement si compatible | Sources autorisées et SDK exact nécessaires ; tests réels |
| Déplacement et récupération de véhicules | Conserver et améliorer | Identité, inventaire, composants, multiblocs et véhicules moddés à tester ; aucune destruction/recréation non vérifiée |
| Monde : météo, temps, météorite, pollution | Conserver | API à confirmer ; pollution uniquement sur action volontaire ; confirmation des actions sensibles |
| Nettoyage manuel et automatique des débris | Conserver et améliorer | Exclusions objets joueurs/véhicules/déchets ; estimation et traitement borné à vérifier |
| Notifications nettoyage avant/après, aperçu et choix affichage | Modifier | Modes réellement supportés par Eco uniquement ; service partagé Messages |
| Étoiles initiales des nouveaux joueurs | Étudier puis conserver si compatible | Désactivé par défaut ; attribution unique persistante ; aucun effet rétroactif |
| Monnaies natives et crédits administratifs | Conserver et améliorer | Création sans crédit initial imposé, destinataire stable, persistance et rapprochement après interruption |
| Messages manuels, automatiques et annonces | Conserver | Modes Eco réels, horaires et destinataires ; service commun |
| Annonces de redémarrage | Améliorer | Europe/Paris et heure été/hiver ; annonce distincte du redémarrage réel optionnel |
| Administration : Fly, Invisible, modération, téléportations | Conserver autant que possible | Inventaire complet EasyServer restant ; autorisation native à chaque invocation |
| Sauvegardes, logs, mods installés | Conserver | Sauvegarde native et cohérence SQLite ; logs bornés et secrets masqués ; aucun effacement automatique |
| Chronicler événements, commandes, filtres et persistance | Conserver sans réduction | Documentation disponible ; schéma et API réels, droits, Linux et performances à vérifier |
| Recherches graphiques Chronicler | Étudier / réimplémenter si possible | Aucun résultat simulé ; conserver commandes fonctionnelles si GUI impossible |
| Aide intégrée FR/EN de l’historique | Intégrer au moteur complet | L’aide doit décrire les commandes réellement fournies par Sanctuary Core |
| MightyMooseCore | Intégrer seulement le nécessaire autorisé | Archive 1.5.0 cible 0.14.0.0 ; droits et conflits transitifs à résoudre |
| Chat Tags : édition, attribution, couleurs et priorités | Conserver et intégrer | Capacités et dépendance NidToolbox à vérifier ; tag visuel sans permission |
| DiscordLink : comptes, chat, rôles professions/villes | Conserver et centraliser | AGPL v3 ; révision V14, API et migrations à établir ; pas de permission admin dérivée de Discord |
| Discord Popup : fenêtres et invitations | Intégrer | DLL seule ; fonctions exactes non établies ; première connexion/fréquence sont des améliorations souhaitées |
| Infrastructure Discord commune | Réimplémenter / adapter | Un seul propriétaire de connexion/relais ; empêcher boucles et doublons |
| Votes Top Serveurs et récompenses | Nouveau module désactivé | API officielle, identité, preuve, idempotence et rapprochement monétaire à établir |
| Permissions, journal administratif, modules, localisation | Infrastructure commune | Séparée de Chronicler ; révocation admin immédiate ; aucun secret dans les logs |
| Migration et coexistence temporaire | Prévoir | Copies de sécurité, un seul écrivain SQLite, pas de double récompense ni annonce |
| No More Books | Exclusion absolue | Aucun code, binaire ou changement de gameplay à reprendre |

## Incompatibilités ou risques constatés

- La DLL SQLite native Windows ne constitue pas un support Linux.
- La branche develop actuelle de DiscordLink cible net10.0 ; aucune compatibilité V14 déduite.
- Le panneau web décrit par EasyServer ne satisfait pas, à lui seul, l’exigence d’une interface native Eco.
- Absence de licence identifiable dans les archives : copie, fusion et redistribution non autorisées à ce stade.

Voir [audit des sources](SOURCE_AUDIT.md). Aucun bouton, adaptateur vide ou résultat simulé n’est livré.

## Installation finale obligatoire

Un seul paquet Sanctuary Core et une seule assembly gérée SanctuaryCore.dll. Toutes les fonctions conservées ci-dessus doivent être internes ; aucune installation séparée de Chronicler, MightyMooseCore, EasyServer ou Chat Tags n’est une condition acceptable. Des dépendances natives SQLite peuvent accompagner le même paquet. Cette intégration complète reste à réaliser.

## Premier périmètre implémenté

- /sanctuary : panneau natif OpenInfoPanel ; sections home, chronicler, status, journal, langues fr/en. Ce n’est pas encore la navigation administrative complète par onglets.
- /sanctuarynotice : envoi réel à un joueur connecté, modes info/warning/popup ; aucune émission externe.
- Rang administrateur natif réévalué côté serveur ; aucune autorisation dérivée de tags/rôles.
- Journal d’intention et de résultat, identifiants StrangeId, UTC, écriture durable et lecture bornée à 256 Kio/100 résultats.
- Tests automatisés du stockage réel, de la concurrence, des enregistrements incomplets et de la localisation ; aucune simulation Eco.

État des preuves : voir GitHub Actions et README. Le journal administratif n’est pas un système de sauvegarde ou de paiement.

Le vol natif /sanctuaryfly est implémenté et compilé ; invisibilité et autres outils Administration restent à intégrer. Preuve : https://github.com/giottin/Sanctuary-Core/actions/runs/49173193095. Aucun test de permissions ou d’action Eco n’a été exécuté dans un vrai serveur.
