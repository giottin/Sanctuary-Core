# Audit distant des archives

L’outil tools/SanctuaryCore.Audit télécharge uniquement les cinq archives de référence épinglées par URL officielle et SHA-256 dans sources.json. Le doublon Chronicler est traité comme une seule source logique. No More Books est absent.

Il compare les empreintes des ZIP puis utilise System.Reflection.Metadata/PEReader pour lire identités/version des assemblages, références, attributs de framework, références aux types Eco et déclarations de commandes. Il ne charge aucune DLL dans le runtime, n’exécute aucun code du mod et ne décompile aucun corps de méthode. Les lectures réseau et ZIP sont bornées ; aucune extraction de chemins d’archive sur disque.

Seul le rapport JSON est conservé comme artefact Actions. Aucun binaire tiers n’est ajouté au dépôt ni à la distribution. Si le téléchargement officiel est refusé ou si l’empreinte diffère, la source est déclarée bloquée et le workflow échoue sans inventer de résultat.

L’inspection des métadonnées ne vaut pas autorisation de réutilisation, description complète du comportement, validation de licence ou test en jeu. Les paramètres de commande listés ne prouvent pas à eux seuls leur sémantique ou autorisation effective.
