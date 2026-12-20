# Sanctuary Link upstream

Source: https://github.com/Eco-DiscordLink/EcoDiscordPlugin
Revision: d762dbd0dea2cb1e89d53193f5e6cfb59dd5d676
Authors: MonzUn, R3sist3nt, Spoffy and upstream contributors.
License: GNU Affero General Public License version 3; full text in LICENSE.txt.

All 91 upstream C# files are retained and compiled into SanctuaryCore.dll. There is no separate DiscordLink.dll. Sanctuary modifications rename the displayed plugin and the Eco root command, retain /dl, require a verified account linked to a native Eco administrator for Discord administrative commands, remove the upstream Mod.io developer-secret version check, and correct the login-event unsubscription. No upstream module is removed.

Namespaces, Configs/DiscordLink.eco and Storage/Mods/DiscordLink remain compatible with existing data. Stop and remove the old DiscordLink.dll before installation to avoid starting two clients. Never include a real bot token in source or releases.
