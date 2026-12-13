# Contributions

Utiliser des branches et pull requests GitHub, préfixe codex/ pour les branches de développement générées. Décrire le comportement observable, les références Eco exactes, les vérifications exécutées et ce qui reste non validé. Garder les PR en brouillon jusqu’aux contrôles et à la revue.

Ne pas committer DLL Eco, binaires tiers, tokens, données serveur ou code sans droits vérifiés. Une source publique ne suffit pas à autoriser sa reprise ; consulter LICENSE_AUDIT.md.

Compilation et tests sur GitHub Actions. Utiliser le paquet officiel exact du csproj. Toute évolution du journal doit préserver intention durable, séparation des enregistrements, UTC et lecture bornée ; ajouter des tests utiles de persistance et concurrence.

Les actions administratives doivent revérifier le rang natif côté serveur. Les mutations du monde exigent API vérifiée, confirmations, règles de thread et tests en jeu. Aucun bouton inerte, requête fictive ou paiement simulé.
