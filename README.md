# WildForge 3D

A standalone 3D open-world sandbox survival project. This repository is independent of the legacy `WildForge-Survival` Android/Kivy project; no legacy files, releases, or commit history are modified.

## Project baseline

- **Project version:** 0.1.0 (foundation)
- **Engine:** Unity 6.7 LTS — Editor `6000.7.0f1`
- **Rendering:** Universal Render Pipeline (URP) 17.7.0
- **Primary platform:** Android
- **Language:** C#
- **Camera:** switchable first-person / third-person
- **World:** seeded procedural terrain streamed in chunks
- **Multiplayer target:** up to 4 players; networking is planned, not part of the first playable prototype

## Current status

This is the project foundation, not a finished game build. The initial milestone is a small, testable forest prototype: player movement, camera switching, terrain, resource gathering, inventory, and local persistence.

See [Game Design](docs/GAME_DESIGN.md), [Technical Architecture](docs/TECHNICAL_ARCHITECTURE.md), and [Roadmap](docs/ROADMAP.md).

## Opening the project

1. Install Unity Hub and Unity Editor **6000.7.0f1**.
2. Include **Android Build Support**, Android SDK & NDK Tools, and OpenJDK in the Unity installation.
3. Clone this repository and open its root folder in Unity Hub.
4. Allow Unity Package Manager to resolve packages.
5. Open the setup instructions in the project documentation before creating the first scene.

## Repository boundaries

- This repository is the 3D successor project only.
- The legacy `WildForge-Survival` repository remains untouched.
- Do not copy third-party project code into this repository. Review licenses and provenance before adopting any external dependency or asset.
- Generated Unity folders such as `Library/`, `Temp/`, and build outputs are excluded from version control.
