using Eco.Gameplay.Players;
using Eco.Gameplay.Systems.Messaging.Chat.Commands;
using Eco.Shared.Localization;

namespace SanctuaryCore;

[ChatCommandHandler]
public static class SourceCommands
{
    [ChatCommand("Sources et licence de Sanctuary Core / Sanctuary Link.", ChatAuthorizationLevel.User)]
    public static void SanctuarySource(User caller)
    {
        caller.Player.OpenInfoPanel("Sanctuary Core — sources",
            "Sanctuary Link est une adaptation de DiscordLink (MonzUn, R3sist3nt, Spoffy et contributeurs).\nGNU AGPL v3 — aucune garantie. Redistribution selon cette licence.\nSources et compilation : https://github.com/giottin/Sanctuary-Core\nLicence : https://github.com/giottin/Sanctuary-Core/blob/main/LICENSE.txt",
            "SanctuaryCoreSources");
    }
}
