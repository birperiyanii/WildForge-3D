# WildForge 3D

A standalone 3D Unity adaptation of the complete WildForge Survival feature set.

## Authoritative feature baseline

The complete feature and behavior baseline is the immutable legacy tag **WildForge-Survival v1.0.0.3.3**. WildForge 3D preserves and adapts all existing player-facing features; it is not a reduced survival prototype. The new project reimplements them for 3D gameplay, Unity architecture, Android performance, and up to four players.

Read [Legacy Feature Adaptation Register](docs/LEGACY_FEATURE_ADAPTATION.md) first. It records the full feature inventory, adaptation rules, multiplayer expansion, and known source limitations.

## Project baseline

- **Project version:** 0.1.0 (foundation)
- **Engine:** Unity 6.7 LTS — Editor `6000.7.0f1`
- **Rendering:** Universal Render Pipeline (URP) 17.7.0
- **Primary platform:** Android
- **Language:** C#
- **Camera:** switchable first-person / third-person
- **World:** seeded procedural 3D world, chunk streaming, persistent world edits
- **Multiplayer target:** up to 4 players
- **Single-player:** playable offline

## Important repository boundary

- This repository is the independent 3D implementation.
- The legacy `WildForge-Survival` repository, tags, releases, and APKs remain unchanged.
- Legacy code and documents may be inspected as behavioral references; the Python/Kivy renderer is not a runtime dependency.
- Do not copy third-party code/assets without reviewing provenance and licenses.
- Do not label placeholder systems or design documents as implemented gameplay.

## Development status

The current commit establishes project documentation and the Unity package/editor baseline. It is **not yet a playable game or APK**. Development milestones will be ordered by system dependencies, but the full legacy feature set remains the target.

See:
- [Game Design](docs/GAME_DESIGN.md)
- [Technical Architecture](docs/TECHNICAL_ARCHITECTURE.md)
- [Roadmap](docs/ROADMAP.md)
- [Legacy Feature Adaptation Register](docs/LEGACY_FEATURE_ADAPTATION.md)

## Opening the project

1. Install Unity Hub and Unity Editor **6000.7.0f1**.
2. Include Android Build Support, Android SDK & NDK Tools, and OpenJDK.
3. Clone this repository and open its root folder in Unity Hub.
4. Allow Unity Package Manager to resolve packages.
5. Follow the implementation and setup notes in the docs before creating or modifying scenes.
