# Sanctuary Link upstream

Source: https://github.com/Eco-DiscordLink/EcoDiscordPlugin
Revision: d762dbd0dea2cb1e89d53193f5e6cfb59dd5d676
Authors: MonzUn, R3sist3nt, Spoffy and upstream contributors.
License: GNU Affero General Public License version 3; full text in LICENSE.txt.

All 91 upstream C# files are retained and compiled into SanctuaryCore.dll. There is no separate DiscordLink.dll. Sanctuary modifications rename the displayed plugin and the Eco root command, retain /dl, require a verified account linked to a native Eco administrator for Discord administrative commands, remove the upstream Mod.io developer-secret version check, and correct the login-event unsubscription. No upstream module is removed.

Namespaces, Configs/DiscordLink.eco and Storage/Mods/DiscordLink remain compatible with existing data. Stop and remove the old DiscordLink.dll before installation to avoid starting two clients. Never include a real bot token in source or releases.

Dependency adaptation: DSharpPlus and DSharpPlus.Commands are pinned together to 5.0.0-nightly-02619, confirmed by official NuGet metadata to target net10.0. The obsolete gateway controller override is replaced by DSharpPlus's built-in reconnecting gateway with MaxReconnects enabled. Package versions are fixed, not selected dynamically during builds.
