# Architecture actuelle

Une DLL originale SanctuaryCore, compilée pour net10.0 avec les références officielles Eco 14.2.1. Aucun composant tiers fusionné ou chargé par réflexion. Aucun site externe ni bot dans cette première version.

## Composants effectivement présents

- AdminCommands : enregistrement de commandes Eco, autorisation native à chaque invocation, panneaux natifs et notifications. Les actions entrantes ne partagent aucune permission basée sur un rôle Discord ou un tag.
- Texts : catalogue de textes FR/EN pour le périmètre implémenté. Le diagnostic utilise des noms techniques conservés.
- AuditJournal : journal JSONL quotidien UTC, identifiants StrangeId, écritures sérialisées et flush disque. Lecture des 256 derniers Kio, au maximum 100 entrées, sans chargement du fichier entier.
- SanctuaryCore.Tests : programme de tests du vrai stockage et de la localisation ; aucune dépendance au runtime Eco.
- build.yml : compilation Linux/Windows, tests, ZIP de notre seule DLL, documentation et empreinte SHA-256.

## Limites et frontières

L’interface est actuellement une fenêtre native à contenu textuel sélectionnée par commande, pas encore les treize onglets administratifs. Le guide Chronicler n’exécute pas de commandes. Le diagnostic liste des assemblages chargés, pas un inventaire exhaustif des mods, ni leur état fonctionnel. Le journal administratif n’est ni la base Chronicler ni un registre transactionnel de monnaie.

La notification enregistre une intention avant envoi et un résultat après. Un défaut d’écriture initial empêche l’envoi ; un défaut après livraison produit une issue incertaine, sans renvoi automatique. Un crash après intention nécessite un rapprochement humain ; aucune garantie de livraison exactement une fois n’est revendiquée. Le texte du message n’est jamais écrit dans le journal.

## Extension prévue

Les modules Propriétés, Lois, Objets, Monde, Nettoyage, Monnaies, Votes, Chat Tags, Discord, Sauvegardes et journalisation des logs Eco nécessitent leurs adaptateurs réels. Chaque adaptateur devra disposer de permissions natives, confirmations et contrôles de cohérence propres ; les opérations du monde doivent respecter le thread Eco. Aucune classe fictive ni adaptateur vide n’est ajouté pour les représenter.
