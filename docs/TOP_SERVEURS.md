# Votes Top Serveurs — audit de l’intégration

Documentation officielle dynamique lue le 13 décembre 2026 : https://api.top-serveurs.net/documentation (version affichée 1.0.4). Aucun appel authentifié effectué, aucun vote consommé ni récompensé.

## Routes réellement documentées

| Route GET sous https://api.top-serveurs.net/v1/ | Paramètres | Usage documenté |
|---|---|---|
| votes/check-steam | server_token, steam_id, standard_http_code optionnel | Vérification via SteamID64 ; retourne notamment duration en minutes |
| votes/check | server_token, playername | Vérification par pseudo |
| votes/check-ip | server_token, ip | Vérification par adresse IP |
| votes/last | server_token | Votes de l’heure courante ; tableau votes, détails ip/datetime annoncés |
| votes/claim-steam | server_token, steam_id, standard_http_code optionnel | Réclamation d’un vote des deux dernières heures |
| votes/claim-username | server_token, playername | Réclamation par pseudo sur deux heures |
| servers/:server_token/players-ranking | type optionnel current ou lastMonth | Classement ; cache de quinze minutes |

Les réponses de réclamation documentent code, success, claimed et message. Les valeurs claimed sont 0 (absent), 1 (réclamable selon le libellé officiel), 2 (déjà réclamé). Le comportement atomique exact et celui d’un timeout après réclamation doivent être vérifiés avant tout versement. Un HTTP 200 ne doit jamais suffire à déclarer un vote valide.

Le token provient de l’administration du serveur Top Serveurs. Les URL l’incluant sont sensibles : ne jamais les journaliser, exposer dans l’interface ou committer. Aucun plafond chiffré d’appels, webhook signé ou identifiant unique de vote n’a été établi dans la page consultée. Ne pas déduire leur existence.

## Architecture retenue pour la suite

Privilégier l’API officielle plutôt qu’un salon Discord. SteamID64 est une piste d’identité stable seulement si la plateforme prouve le lien avec le votant ; un SteamID saisi librement peut être usurpé. Un pseudo seul ou une IP partagée ne prouve pas l’identité Eco. La liaison Discord existante ne transforme pas un message arbitraire en preuve.

Avant activation, vérifier le schéma réel votes/last, la preuve d’identité, une clé durable de déduplication et la reprise après interruption entre la réclamation distante et le versement natif Eco. Une transaction SQLite locale ne rend pas atomiques ces deux systèmes. En cas d’issue incertaine, mettre en attente pour rapprochement au lieu de renvoyer automatiquement des crédits.

Le service monétaire doit pouvoir rapprocher une opération par identifiant stable. Le changement de pseudo, les joueurs hors ligne, l’échec après débit/crédit et un redémarrage doivent être couverts. Une fenêtre de collecte limitée à l’heure courante peut perdre des votes après une indisponibilité prolongée : ne pas promettre un rattrapage illimité.

État : API documentée, module non implémenté, désactivé ; aucun versement simulé ou réel. Le journal administratif initial n’est pas un registre monétaire transactionnel.
