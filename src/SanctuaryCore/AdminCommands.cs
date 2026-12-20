using Eco.Gameplay.Players;
using Eco.Gameplay.Systems.Messaging.Chat.Commands;
using Eco.Shared.Localization;
using Eco.Shared.Services;

namespace SanctuaryCore;

[ChatCommandHandler]
public static class AdminCommands
{
    private static readonly AuditJournal Journal = new(Path.Combine("Storage", "Mods", "SanctuaryCore", "Audit"));

    [ChatCommand("Ouvre Sanctuary Core. Sections: home, chronicler, status, journal. Langues: fr, en.", ChatAuthorizationLevel.Admin)]
    public static void Sanctuary(User caller, string section = "home", string language = "fr")
    {
        if (!Authorized(caller, language)) return;
        if (!Texts.IsSupported(language)) { Error(caller, "language", "fr"); return; }
        if (section is not ("home" or "chronicler" or "status" or "journal"))
        { Error(caller, "section", language); return; }
        try
        {
            // Every invocation rechecks the live native rank; no cached client authorization.
            Journal.Append(caller.StrangeId, "Interface", "panel.open." + section, null, "requested");
            string content = section switch
            {
                "home" => Texts.Get("home", language),
                "chronicler" => HistoryStatus(language),
                "status" => "Sanctuary Core " + typeof(AdminCommands).Assembly.GetName().Version + "\nEco.Gameplay " +
                    typeof(User).Assembly.GetName().Version + "\n.NET " + Environment.Version + "\n" +
                    string.Join("\n", AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetName())
                        .Where(a => a.Name?.StartsWith("Eco.", StringComparison.Ordinal) == true ||
                                    a.Name is "Chronicler" or "MightyMooseCore" or "DiscordLink" or "DiscordPopup")
                        .OrderBy(a => a.Name).Take(100).Select(a => a.Name + " " + a.Version)),
                "journal" => FormatJournal(language),
                _ => throw new InvalidOperationException()
            };
            caller.Player.OpenInfoPanel("Sanctuary Core", Plain(content), "SanctuaryCore");
            Journal.Append(caller.StrangeId, "Interface", "panel.open." + section, null, "sent");
        }
        catch (Exception)
        { Error(caller, "failed", language); }
    }

    [ChatCommand("Envoie une notification individuelle. Modes: info, warning, popup. Langues: fr, en.", ChatAuthorizationLevel.Admin)]
    public static void SanctuaryNotice(User caller, User target, string mode, string message, string language = "fr")
    {
        if (!Authorized(caller, language)) return;
        if (!Texts.IsSupported(language)) { Error(caller, "language", "fr"); return; }
        if (target?.Player is null) { Error(caller, "offline", language); return; }
        if (mode is not ("info" or "warning" or "popup")) { Error(caller, "mode", language); return; }
        if (string.IsNullOrWhiteSpace(message) || message.Length > 1000)
        { Error(caller, "message", language); return; }
        string action = "notice." + mode;
        try
        {
            // Persist intent before delivery. No message content, tokens or exception messages are logged.
            Journal.Append(caller.StrangeId, "Notifications", action, target.StrangeId, "requested");
            if (!Authorized(caller, language)) return;
            string text = Plain(message);
            switch (mode)
            {
                case "info": target.Msg(Localizer.DoStr(text), NotificationStyle.InfoBox); break;
                case "warning": target.Msg(Localizer.DoStr(text), NotificationStyle.Warning); break;
                case "popup": target.Player.OkBox(Localizer.DoStr(text)); break;
            }
            Journal.Append(caller.StrangeId, "Notifications", action, target.StrangeId, "sent");
            caller.Player.OkBox(Localizer.DoStr(Texts.Get("sent", language)));
        }
        catch (Exception)
        {
            // A delivery followed by a journal failure is ambiguous: do not automatically resend.
            try { Journal.Append(caller.StrangeId, "Notifications", action, target.StrangeId, "uncertain"); }
            catch (Exception) { }
            Error(caller, "failed", language);
        }
    }

    [ChatCommand("Bascule le vol administratif natif Eco. Langues: fr, en.", ChatAuthorizationLevel.Admin)]
    public static void SanctuaryFly(User caller, string language = "fr")
    {
        if (!Authorized(caller, language)) return;
        if (!Texts.IsSupported(language)) { Error(caller, "language", "fr"); return; }
        try
        {
            Journal.Append(caller.StrangeId, "Administration", "fly.toggle", caller.StrangeId, "requested");
            if (!Authorized(caller, language)) return;
            Eco.Gameplay.Systems.Messaging.Chat.Commands.AdminCommands.Fly(caller);
            bool enabled = caller.Player.Flying;
            Journal.Append(caller.StrangeId, "Administration", "fly.toggle", caller.StrangeId,
                enabled ? "enabled" : "disabled");
            caller.Player.OkBox(Localizer.DoStr(language == "en" ?
                (enabled ? "Fly enabled." : "Fly disabled.") :
                (enabled ? "Vol activé." : "Vol désactivé.")));
        }
        catch (Exception)
        {
            try { Journal.Append(caller.StrangeId, "Administration", "fly.toggle", caller.StrangeId, "uncertain"); }
            catch (Exception) { }
            Error(caller, "failed", language);
        }
    }

    private static string HistoryStatus(string language)
    {
        bool loaded = AppDomain.CurrentDomain.GetAssemblies().Any(a => a.GetName().Name == "Chronicler");
        return Texts.Get(loaded ? "history-loaded" : "history-unavailable", language);
    }

    private static bool Authorized(User caller, string language)
    {
        if (caller?.Player is not null && caller.Player.IsAdmin()) return true;
        if (caller is not null) Error(caller, "denied", Texts.IsSupported(language) ? language : "fr");
        return false;
    }
    private static string FormatJournal(string language)
    {
        var entries = Journal.ReadLatest();
        return entries.Count == 0 ? Texts.Get("empty", language) : string.Join("\n", entries.Select(e =>
            $"{e.Timestamp:O} | {e.ActorId} | {e.Module} | {e.Action} | {e.TargetId ?? "-"} | {e.Outcome}"));
    }
    private static void Error(User caller, string key, string language) => caller.Error(Localizer.DoStr(Texts.Get(key, language)));
    private static string Plain(string value) => value.Replace('<', '＜').Replace('>', '＞');
}
