# Sécurité

Version expérimentale non validée sur un serveur Eco fonctionnel. Utiliser un serveur de test sauvegardé. Aucun secret Discord ou Top Serveurs n’est requis par les fonctions présentes.

L’accès passe par l’autorisation des commandes Eco et Player.IsAdmin à chaque invocation. Les appels console/hors ligne sont refusés. Une intention est journalisée avant notification ou vol ; aucun renvoi automatique après résultat incertain. Aucun contenu de message ni token n’est enregistré, seulement identifiants stables et codes d’action contrôlés.

Restreindre le stockage au compte serveur. Conserver une copie des journaux et bases avant migration. Aucune suppression automatique des journaux. Ne pas publier bases, secrets ou logs sensibles dans les issues. Utiliser le signalement privé GitHub s’il est disponible et expurger les rapports publics.

Restent à vérifier en jeu : révocation du rang, invocation forgée, parseur/UI/RPC, déconnexion des cibles et tous les futurs adaptateurs de monde/économie. Les tests de fichiers ne prouvent pas ces propriétés du runtime Eco.
