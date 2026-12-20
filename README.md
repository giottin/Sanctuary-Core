# Sanctuary Core

[Français](README.fr.md)

## Required outcome: one complete standalone mod

The final product must integrate all selected administrative features, including the full gameplay history engine, into **SanctuaryCore.dll**, installed once from one package. No separately installed Chronicler, MightyMooseCore, EasyServer, Chat Tags or DiscordLink mod. Required native components, such as SQLite, may ship with that DLL in the same package.

Administrative and gameplay journals remain distinct internal data services, not separately installed mods.

## The published alpha is incomplete

**v0.1.0-alpha.1 does not meet this goal.** It contains information panels, individual notifications, native administrative flight, a UTC administrative journal and FR/EN text. It neither records gameplay events nor provides `/chron`. Its Chronicler panel was a guide.

The corrected code explicitly reports the missing engine instead of directing players to unavailable commands. No simulated queries or reduced generic logger are described as full Chronicler integration.

Properties, laws, objects/vehicles, world tools, cleanup, complete history, Chat Tags, Discord, currencies, votes, backups, logs and installed-mod inventory remain required.

## Source integration blocker

The supplied Chronicler archives contain compiled DLLs, not its C# source. Its author describes the Eco project as closed source. Public documentation supplies neither that code nor modification/merging/redistribution rights. Reuse rights and source access for several other components remain unresolved.

The valid path is authorized source integration under its terms, or a full independently implemented equivalent verified against the feature matrix. Bundled legacy DLLs or a command guide are not a completed integration.

See [integrated history](docs/CHRONICLER.md), [architecture](docs/ARCHITECTURE.md), [feature matrix](docs/FEATURE_MATRIX.md), [license audit](docs/LICENSE_AUDIT.md) and [distribution contract](config/distribution-contract.json).

## Current evidence

The initial original foundation compiles against Eco.ReferenceAssemblies 0.14.2.1-beta-release-1106 on .NET 10 and passed sixteen filesystem/localization checks on Linux and Windows. This is not game validation, complete feature parity or 14.3 beta certification. Eco references carry Windows platform annotations.

Publishing is blocked while the integration contract is incomplete. Development artifacts include their explicit status manifest. No third-party mod binaries or Eco libraries are included without established rights.

Current commands: `/sanctuary home|chronicler|status|journal fr|en`, `/sanctuarynotice` and `/sanctuaryfly`. The history section reports unavailable; it does not execute queries. Native online administrator authorization is checked server-side.

Storage/Mods/SanctuaryCore/Audit contains only this foundation's administrative records. No legacy history migration is implemented and no existing database is deleted. The historical alpha is not the requested standalone replacement.
