# Audit des licences

Audit initial du 13 décembre 2026. Aucune autorisation de fusion ou redistribution ne découle du seul accès public à un mod. Ce document consigne les preuves disponibles et les points non résolus ; il ne constitue pas un avis juridique.

| Composant | Preuve observée | Décision actuelle |
|---|---|---|
| EasyServer 3.4 | DLL et guide dans le ZIP, aucun fichier de licence identifiable | Ne pas copier le guide ni la DLL ; obtenir les conditions officielles avant adaptation |
| Chronicler 1.12.0 | DLL, modèle, dépendances et notes ; aucun fichier de licence identifiable | Aucune fusion/redistribution ; établir droits, sources disponibles et limites d’inspection |
| MightyMooseCore 1.5.0 | DLL et dépendances Nito ; aucun fichier de licence identifiable | Vérifier les droits propres au cœur et séparément ceux de chaque dépendance |
| NidToolbox Chat Tags | DLL seule | Aucun droit de copie établi ; identifier cœur requis et licences |
| Discord Popup | DLL seule | Aucun droit de copie établi ; demander une autorisation ou étudier une réimplémentation indépendante |
| DiscordLink | LICENSE.txt officiel contient GNU AGPL version 3 | Réutilisation envisageable sous ses conditions, après examen de la combinaison et des éventuelles mentions par fichier |
| Eco SDK / serveur | Compilation distante validée avec Eco.ReferenceAssemblies 0.14.2.1-beta-release-1106 | Références de compilation uniquement ; ne pas committer ni redistribuer les DLL Eco |
| SQLite et Nito | Noms de DLL observés ; provenance/version/licences non encore rapprochées | Ne pas embarquer avant inventaire précis et notices |
| No More Books | Exclu par le cahier des charges | Aucune inspection supplémentaire ni intégration |

Source licence DiscordLink : https://github.com/Eco-DiscordLink/EcoDiscordPlugin/blob/develop/LICENSE.txt

## Conditions avant réutilisation

- Épingler la révision exacte des sources et conserver les textes de licence et mentions des auteurs.
- Vérifier les obligations de fourniture du code correspondant, y compris pour un service réseau modifié, avant de distribuer ou exploiter du code AGPL adapté.
- Ne pas déclarer l’ensemble MIT ; aucune licence globale n’est choisie à ce stade.
- Un dépôt privé ne dispense pas de respecter les droits des tiers.
- Ne pas supposer que la licence des documents MightyMoose couvre les DLL Chronicler ou MightyMooseCore.
- Ne pas confondre permission d’utilisation sur serveur, droit d’inspection, droit de modification et droit de redistribution.
- Une réimplémentation éventuelle doit utiliser des exigences fonctionnelles et des API Eco documentées, sans transcription de code non autorisé.

## État de publication

Aucun binaire tiers, source dérivée ou bibliothèque Eco dans le dépôt. Une alpha de code original a été publiée ; elle ne contient pas les modules tiers et ne satisfait pas encore l’installation unique complète. La fusion des composants tiers et le choix final de licence restent bloqués par les droits non établis. Les auteurs de référence identifiés dans DiscordLink.csproj sont MonzUn, R3sist3nt et Spoffy ; les attributions des autres mods restent à vérifier auprès des sources officielles.


## Correction de la cible d’intégration

La cible est une seule SanctuaryCore.dll contenant tous les modules retenus, sans installation distincte de Chronicler ou MightyMooseCore. Cette exigence ne donne pas les sources ou les droits manquants. Le [profil public de l’auteur](https://se.linkedin.com/in/daniel-bengtsson-2ba49498) décrit Eco Chronicler comme un projet à code fermé. Aucun source Chronicler ni droit de modification/fusion/redistribution n’a été obtenu. Une alternative indépendante doit atteindre la totalité du périmètre fonctionnel retenu ; un journal générique réduit ne constitue pas un remplacement.
