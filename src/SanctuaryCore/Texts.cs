namespace SanctuaryCore;

public static class Texts
{
    private static readonly IReadOnlyDictionary<string, (string Fr, string En)> Values =
        new Dictionary<string, (string, string)>
        {
            ["denied"] = ("Accès réservé aux administrateurs Eco connectés.", "Online Eco administrators only."),
            ["language"] = ("Langue invalide : fr ou en.", "Invalid language: fr or en."),
            ["section"] = ("Section inconnue : home, chronicler, status ou journal.", "Unknown section: home, chronicler, status or journal."),
            ["home"] = ("Sanctuary Core — alpha incomplète\n\nFonctions présentes :\n/sanctuary status fr : diagnostic\n/sanctuary journal fr : journal administratif\n/sanctuarynotice Joueur, info, Message : notification\n/sanctuaryfly fr : vol administratif\n\nLe moteur d’historique de gameplay n’est PAS intégré à cette alpha. /chron n’est pas fourni. L’objectif final est une seule installation Sanctuary Core contenant tous les modules, sans autre mod administratif à installer.", "Sanctuary Core — incomplete alpha\n\nImplemented functions:\n/sanctuary status en: diagnostics\n/sanctuary journal en: administrative journal\n/sanctuarynotice Player, info, Message: notification\n/sanctuaryfly en: administrative flight\n\nThe gameplay history engine is NOT integrated in this alpha. /chron is not provided. The final target is one Sanctuary Core installation containing every module, without separately installed administrative mods."),
            ["history-unavailable"] = ("Historique de gameplay : NON INTÉGRÉ\n\nCette version ne capture pas les événements du monde et ne fournit pas /chron. Le panneau de l’alpha initiale était seulement un guide, pas un moteur d’investigation.\n\nLa cible obligatoire est un moteur complet interne à SanctuaryCore.dll, avec sa persistance et toutes les recherches, sans Chronicler.dll ni MightyMooseCore.dll séparés. SQLite peut rester une dépendance native du même paquet.\n\nAucun enregistrement ni résultat de recherche n’est simulé. Le journal administratif concerne uniquement les actions déjà réalisées depuis Sanctuary Core.", "Gameplay history: NOT INTEGRATED\n\nThis version does not capture world events and does not provide /chron. The initial alpha panel was only a guide, not an investigation engine.\n\nThe required target is a full engine inside SanctuaryCore.dll with persistence and every query, without separately installed Chronicler.dll or MightyMooseCore.dll. SQLite may remain a native dependency in the same package.\n\nNo recording or query results are simulated. The administrative journal covers only actions already performed through Sanctuary Core."),
            ["offline"] = ("Le destinataire doit être connecté.", "The recipient must be online."),
            ["mode"] = ("Modes acceptés : info, warning, popup.", "Supported modes: info, warning, popup."),
            ["message"] = ("Le message doit contenir de 1 à 1000 caractères.", "The message must contain 1 to 1000 characters."),
            ["sent"] = ("Notification transmise au client. Lecture par le joueur non confirmée.", "Notification sent to the client. Player acknowledgement is not confirmed."),
            ["failed"] = ("Opération interrompue. Vérifiez le journal et les droits d’écriture du stockage avant de réessayer.", "Operation interrupted. Check the journal and storage write permissions before retrying."),
            ["empty"] = ("Aucune intervention enregistrée aujourd’hui (UTC).", "No administrative records today (UTC).")
        };
    public static bool IsSupported(string language) => language is "fr" or "en";
    public static string Get(string key, string language) => language == "en" ? Values[key].En : Values[key].Fr;
}
