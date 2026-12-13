# Sanctuary Core

[Français](README.fr.md)

An administration suite being developed for Sanctuary on Eco V14. This repository currently contains an initial original implementation, not the complete integration described in the project requirements.

## Current implementation

- Native in-game information panels: home, Chronicler command guide, loaded-assembly diagnostics, and today’s administrative journal.
- Individual info, warning and popup notifications.
- Native Eco administrator authorization checked on the server for every command.
- Durable UTC JSONL administrative journal, serialized writes and bounded tail reads.
- Central French and English text.
- Audited native Fly toggle with actual Flying state.

Properties, laws, object recovery, cleanup, backups, currencies, Discord, tags and vote rewards are not integrated yet. The Chronicler panel is a guide; it does not execute queries. No third-party mod code or binaries are included.

## Compatibility and validation

Build target: official Eco.ReferenceAssemblies **0.14.2.1-beta-release-1106**, .NET 10. User reports existing reference mods working on 14.2 and likely the 14.3 beta; this does not certify Sanctuary Core on 14.3. See GitHub Actions for actual build/test results. No Sanctuary Core feature has been tested on a running Eco server by this project yet.

## Commands

- `/sanctuary home fr` (default section and language)
- `/sanctuary chronicler en`
- `/sanctuary status fr`
- `/sanctuary journal fr` (latest 50 records for the current UTC day)
- `/sanctuaryfly fr`
- `/sanctuarynotice Player, info, Message, fr` (modes: info, warning, popup)

Commands require a connected native Eco administrator. Discord roles and tags do not grant access. Command argument parsing and client presentation still require live-server testing.

## Experimental installation

Only use a successfully built experimental artifact on a test server with backups. Extract its Mods directory into the Eco server root, restart, and try `/sanctuary`. Existing reference mods are not replaced by this initial slice; do not remove them as part of this installation.

Update: stop the server, back up Storage/Mods/SanctuaryCore, replace SanctuaryCore.dll and restart. Uninstall: stop the server and remove Mods/SanctuaryCore/SanctuaryCore.dll. Retain the journal unless intentionally archived; it is never deleted automatically.

The mod writes Storage/Mods/SanctuaryCore/Audit/YYYY-MM-DD.jsonl. Failed intent logging prevents a notification. Delivery followed by a journal failure is uncertain and is never retried automatically. Message content is not journaled. No bot tokens or external service configuration are needed for this slice.

## Development

Development and verification run on GitHub Actions. Restore/build src/SanctuaryCore/SanctuaryCore.csproj and run tests/SanctuaryCore.Tests/SanctuaryCore.Tests.csproj. The test executable exercises real filesystem journal behavior, not an Eco simulation. Official reference assemblies are restored from NuGet and excluded from distributable archives.

Read [source audit](docs/SOURCE_AUDIT.md), [feature matrix](docs/FEATURE_MATRIX.md), [dependencies](docs/DEPENDENCIES.md) and [license audit](docs/LICENSE_AUDIT.md). Public visibility is separate from permission to redistribute third-party components. No blanket open-source license has been assigned pending that audit.

Verified build with Fly: https://github.com/giottin/Sanctuary-Core/actions/runs/49173193095 — Linux/Windows compilation and sixteen independent storage/localization checks passed. Eco Windows platform annotations remain warnings; no live Eco server test has been performed.
