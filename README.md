# Sanctuary Core

The target is one Sanctuary Core installation covering the requested administrative functions. The complete project is still in progress.

Alpha.2 compiles all 91 upstream DiscordLink 4.2.0 C# files directly into **SanctuaryCore.dll**, branded **Sanctuary Link**. There is no separate DiscordLink.dll. The existing modules and DiscordLink configuration/storage paths are retained. Eco commands use /sanctuarylink and the /dl alias.

The Windows x64 archive also bundles the unchanged full Chronicler 1.12.0 engine, MightyMooseCore 1.5.0, their supplied dependencies and native SQLite. One archive installs these components; their DLLs have not all been merged into SanctuaryCore.dll.

[French documentation](README.fr.md) · [Installation](docs/INSTALLATION_BUNDLE.md) · [Release notes](docs/RELEASE_NOTES_0.1.0-alpha.2.md)

EasyServer, Nid Chat Tags, Discord Popup and the remaining project features are not included yet. Runtime testing on Eco beta 14.3, real Discord connectivity and Chronicler recording/querying are still required. CI compilation is not a game-server test.

Sanctuary Core with Sanctuary Link is distributed under GNU AGPL v3; upstream attribution and adapted sources are retained in vendor/SanctuaryLink. /sanctuarysource is available to every player. Bundled unmodified third-party binaries retain their own attribution and terms. No More Books is excluded.
