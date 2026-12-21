# WildForge 3D

A standalone 3D Unity adaptation of the complete WildForge Survival feature set.

## Authoritative feature baseline

The complete feature and behavior baseline is the immutable legacy tag **WildForge-Survival v1.0.0.3.3**. WildForge 3D preserves and adapts all existing player-facing features; it is not a reduced survival prototype. The new project reimplements them for 3D gameplay, Unity architecture, Android performance, and up to four players.

Read [Legacy Feature Adaptation Register](docs/LEGACY_FEATURE_ADAPTATION.md) and [Feature Traceability](docs/FEATURE_TRACEABILITY.md). The traceability file tracks implementation and acceptance evidence; it does not imply that planned systems are already complete.

## Project baseline

- **Project version:** 0.1.0 (foundation)
- **Engine:** Unity 6.7 LTS — Editor `6000.7.1f1`
- **Rendering package:** Universal Render Pipeline (URP) 17.7.0
- **Primary platform:** Android
- **Language:** C#
- **Camera:** switchable first-person / third-person
- **World:** seeded procedural 3D world, chunk streaming, persistent world edits (full target)
- **Multiplayer target:** up to 4 players
- **Single-player:** playable offline

## Current implementation slice

The repository now includes an early runtime scaffold for:
- seeded procedural height sampling, bounded terrain chunk streaming, global-sample seam normals and mesh cleanup;
- keyboard/mouse movement plus an initial Android touch joystick, look drag, jump, interaction and camera-toggle adapter;
- first-/third-person camera switching and third-person obstruction handling;
- simple resource harvesting and stack-based inventory data;
- initial health, hunger, thirst, energy, body temperature and wetness values, plus berry/water recovery interactions;
- a day/night clock with sun/ambient-light updates;
- versioned local persistence for player position, inventory, survival values, day/time and procedural seed, with 30-second autosave and backup recovery;
- in-game prototype HUD for survival and gathered resources, plus an Editor build entry point that creates the bootstrap scene for Android CI.

This is engineering foundation code only. It has not yet been imported, compiled, play-tested in Unity, profiled on Android, or built as an APK. Production touch UI, full content catalogues, persistent chunk edits, complete survival/environment coupling, crafting, AI, and networking are not implemented yet. The initial touch, survival, and time systems are scaffolds awaiting Unity compilation and device testing.

## Important repository boundary

- This repository is the independent 3D implementation.
- The legacy `WildForge-Survival` repository, tags, releases, and APKs remain unchanged.
- Legacy code and documents may be inspected as behavioral references; the Python/Kivy renderer is not a runtime dependency.
- Do not copy third-party code/assets without reviewing provenance and licenses.
- Do not label placeholder systems or design documents as implemented gameplay.

## Opening and preparing the project

1. Install Unity Hub and Unity Editor **6000.7.1f1**.
2. Include Android Build Support, Android SDK & NDK Tools, and OpenJDK.
3. Clone this repository and open its root folder in Unity Hub.
4. Allow Unity Package Manager to resolve packages.
5. In Unity, run **WildForge → Setup First Test Scene** from the top menu.
6. For the current keyboard/mouse scaffold, set Active Input Handling to **Both** or **Input Manager (Old)** in Project Settings → Player, then restart the Editor if prompted.
7. Press Play for an initial Editor smoke test. This is not an Android build validation.

See:
- [Game Design](docs/GAME_DESIGN.md)
- [Technical Architecture](docs/TECHNICAL_ARCHITECTURE.md)
- [Roadmap](docs/ROADMAP.md)
- [Legacy Feature Adaptation Register](docs/LEGACY_FEATURE_ADAPTATION.md)
- [Feature Traceability](docs/FEATURE_TRACEABILITY.md)
- [Runtime Foundation Notes](Assets/_Project/Scripts/README.md)
