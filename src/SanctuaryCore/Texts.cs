namespace SanctuaryCore;

public static class Texts
{
    private static readonly IReadOnlyDictionary<string, (string Fr, string En)> Values =
        new Dictionary<string, (string, string)>
        {
            ["denied"] = ("Accès réservé aux administrateurs Eco connectés.", "Online Eco administrators only."),
            ["language"] = ("Langue invalide : fr ou en.", "Invalid language: fr or en."),
            ["section"] = ("Section inconnue : home, chronicler, status ou journal.", "Unknown section: home, chronicler, status or journal."),
            ["home"] = ("Sanctuary Core — alpha.2\n\n/sanctuary chronicler fr : état du moteur historique\n/sanctuarylink (ou /dl) : Sanctuary Link, intégration Discord\n/sanctuary status fr : diagnostic\n/sanctuary journal fr : journal administratif\n/sanctuarynotice Joueur, info, Message : notification\n/sanctuaryfly fr : vol administratif\n/sanctuarysource : code source et licence\n\nLe paquet alpha.2 embarque le moteur Chronicler et ses dépendances. Les autres fonctions du projet restent à intégrer.", "Sanctuary Core — alpha.2\n\n/sanctuary chronicler en: history engine status\n/sanctuarylink (or /dl): Sanctuary Link Discord integration\n/sanctuary status en: diagnostics\n/sanctuary journal en: administrative journal\n/sanctuarynotice Player, info, Message: notification\n/sanctuaryfly en: administrative flight\n/sanctuarysource: source and license\n\nThe alpha.2 bundle includes the Chronicler engine and dependencies. Other project features remain incomplete."),
            ["history-unavailable"] = ("Chronicler n’est pas chargé.\n\nLe paquet alpha.2 inclut son moteur complet et ses dépendances. Vérifiez les erreurs de chargement et l’absence de doublons dans Mods. /chron ne peut fonctionner que si ce moteur démarre correctement.\n\nLe journal administratif Sanctuary Core ne remplace pas l’historique de gameplay.", "Chronicler is not loaded.\n\nThe alpha.2 bundle includes its full engine and dependencies. Check loading errors and duplicate files in Mods. /chron requires this engine to start successfully.\n\nThe Sanctuary Core administrative journal is separate from gameplay history."),
            ["history-loaded"] = ("Assembly Chronicler chargée.\n\n/chron : liste des commandes\n/chron mylocation 5 2 : rayon 5 autour de votre position, page 2\n/chron me 1 : vos événements\n\nCes commandes sont fournies par le moteur Chronicler embarqué. Cette détection confirme le chargement de l’assembly, pas le bon fonctionnement de SQLite ni l’enregistrement des événements : vérifiez une action réelle puis sa recherche.", "Chronicler assembly loaded.\n\n/chron: command list\n/chron mylocation 5 2: radius 5 around your position, page 2\n/chron me 1: your events\n\nThese commands are provided by the bundled Chronicler engine. Assembly detection does not prove SQLite or event recording works: perform a real action and query it."),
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
