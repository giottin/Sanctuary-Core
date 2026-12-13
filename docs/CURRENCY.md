# Monnaies et crédits administratifs

Aucune création de monnaie, consultation de solde ou transaction implémentée dans l’alpha. Aucun crédit fictif ni versement automatique. Le journal JSONL initial n’est pas un registre monétaire transactionnel.

Le futur service doit employer les monnaies natives Eco et des identifiants stables pour monnaie, compte et opération. Il doit permettre une monnaie administrative nommable sans distribution initiale non voulue, versements et retraits autorisés, confirmations et audit.

Avant de récompenser des votes : établir comment vérifier une opération native après un crash. Une transaction SQLite locale ne rend pas atomique un transfert Eco ni un claim Top Serveurs. Une issue incertaine doit être rapprochée avant toute nouvelle tentative, sans présumer un échec ni renvoyer automatiquement des crédits.

Les nouveaux joueurs ne doivent pas recevoir de monnaie sans configuration explicite. Aucun joueur ordinaire ne doit pouvoir déclencher un versement administratif. Les tests de journal ne valident pas ces propriétés monétaires.
