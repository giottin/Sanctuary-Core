# Permissions

Sanctuary, SanctuaryNotice et SanctuaryFly portent ChatAuthorizationLevel.Admin. Elles revérifient caller.Player.IsAdmin côté serveur ; un joueur hors ligne ou une console ne peut les exécuter. Le rang est revérifié immédiatement avant l’envoi ou la bascule du vol après journalisation de l’intention. Aucun rang mémorisé côté client.

Une erreur d’écriture initiale empêche l’action. Le journal utilise StrangeId comme identité d’acteur/destinataire. Tags, pseudonymes, rôles Discord et titres gouvernementaux ne sont jamais des critères d’autorisation.

La compilation ne prouve pas l’impossibilité de contourner le parseur ni la révocation en jeu. Tester ordinaire/admin/démotion, invocation directe, déconnexion et affichage selon TESTING.md. Les futures méthodes réseau devront contrôler chaque action et non seulement la visibilité des boutons.
