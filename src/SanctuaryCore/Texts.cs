namespace SanctuaryCore;

public static class Texts
{
    private static readonly IReadOnlyDictionary<string, (string Fr, string En)> Values =
        new Dictionary<string, (string, string)>
        {
            ["denied"] = ("Accès réservé aux administrateurs Eco connectés.", "Online Eco administrators only."),
            ["language"] = ("Langue invalide : fr ou en.", "Invalid language: fr or en."),
            ["section"] = ("Section inconnue : home, chronicler, status ou journal.", "Unknown section: home, chronicler, status or journal."),
            ["home"] = ("Sanctuary Core — version expérimentale\n\nCommandes disponibles :\n/sanctuary chronicler fr : guide Chronicler\n/sanctuary status fr : diagnostic des assemblages chargés\n/sanctuary journal fr : interventions du jour (UTC), 50 dernières\n/sanctuarynotice Joueur, info, Message : notification individuelle\nModes : info, warning, popup.\n\nCe premier module ne fusionne pas les mods tiers. Aucun outil de propriété, loi, objet, vote ou monnaie n’est encore livré.",
                "Sanctuary Core — experimental version\n\nAvailable commands:\n/sanctuary chronicler en: Chronicler guide\n/sanctuary status en: loaded assembly diagnostics\n/sanctuary journal en: latest 50 administrative records for today (UTC)\n/sanctuarynotice Player, info, Message: individual notification\nModes: info, warning, popup.\n\nThis initial module does not merge third-party mods. Property, law, object, vote and currency tools are not delivered yet."),
            ["chronicler"] = ("Guide Chronicler — commandes documentées, à vérifier sur la version installée\n\n/chron : liste des commandes\n/chron mylocation 5 2 : rayon 5 autour de votre position, page 2\n/chron location X Y Z 5 1 : coordonnées, rayon 5, page 1\n/chron user Identifiant 1 : événements d’un joueur, page 1\n/chron me 1 : vos événements, page 1\n/chron ListEventTypes : types d’événements\n\nLes recherches administratives exigent le rang Admin natif. Cette page ne lance pas de recherche et ne lit pas la base SQLite. Exécutez les commandes Chronicler existantes. Aucune restauration n’est proposée.\nDocumentation : github.com/MonzUn/MightyMooseDocs/tree/develop/chronicler",
                "Chronicler guide — documented commands; check your installed version\n\n/chron: command list\n/chron mylocation 5 2: radius 5 around you, page 2\n/chron location X Y Z 5 1: coordinates, radius 5, page 1\n/chron user Identifier 1: a player’s events, page 1\n/chron me 1: your events, page 1\n/chron ListEventTypes: event types\n\nAdministrative queries require native Admin authorization. This guide does not execute queries or read SQLite. Use the existing Chronicler commands. No rollback is provided.\nDocumentation: github.com/MonzUn/MightyMooseDocs/tree/develop/chronicler"),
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
