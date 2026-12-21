# WildForge 3D — Game Design

## Product definition

WildForge 3D is the full 3D adaptation of **WildForge Survival v1.0.0.3.3**. The legacy release is the authoritative feature baseline. This is not a trimmed remake: all existing systems, content families, modes, tools, progression, and cooperative features remain in scope, redesigned for a 3D world.

The complete traceable feature list and 3D translation rules are maintained in [LEGACY_FEATURE_ADAPTATION.md](LEGACY_FEATURE_ADAPTATION.md). Any feature not listed as implemented and tested there must not be represented as complete.

## Design pillars

1. **Feature continuity:** preserve the complete player-facing feature set from the source release.
2. **Native 3D interaction:** world, caves, construction, combat, wildlife, farming, travel, and UI are designed for 3D rather than mechanically copying 2D tile behavior.
3. **Persistent procedural world:** deterministic seeds, streamed chunks, versioned generation, and durable player modifications.
4. **Player freedom:** survival, building, farming, exploration, trade, combat, creative play, and cooperative play remain valid playstyles.
5. **Mobile-first quality:** touch usability, scalable rendering, memory discipline, thermal awareness, and real-device validation.
6. **Offline-first single-player:** no network connection is required for the solo experience.

## Confirmed platform and project constraints

- Unity 6 LTS + URP, C#.
- Android first.
- Switchable first-person and third-person cameras.
- Procedural 3D world with chunk streaming.
- Maximum four concurrent players.
- Single-player mode works offline.
- The old repository and releases remain untouched.

## Feature families retained from v1.0.0.3.3

The complete feature target includes:
- Infinite seeded world, 12 main + 12 special surface-biome definitions, rivers/lakes/coasts, and biome-specific ecology.
- Five underground layers, procedural caves, fourteen ore types, mining hazards, mine carts, rails, elevators, treasure rooms, and underground bosses.
- Health, hunger, thirst, energy, nutrition, temperature, wetness, illnesses, injuries, treatment, weather, day/night, sleep, shelter, and campfires.
- Gathering, world drops, regrowth, tools/durability, full item catalogue, backpack storage, inventory operations, equipment, armor, weapons, accessories, pets' bags, chests, and shelves.
- Twelve crafting station families, timed recipe queues, smelting/alloys, construction, furniture, roofs, lighting, traps, mechanisms, and home comfort.
- Combat, enemy archetypes, bosses, boss progression, loot, upgrades, rarity, repairs, and alchemy.
- Wildlife ecology, breeding, migration, rare variants, taming, pets, commands, abilities, mounts, genetics, and inheritance.
- NPC professions, villages, dialogue, relationships, quests, trade, village development, and defense.
- Farming, animal husbandry, fishing, cooking, four seasons, weather events, and world events.
- Archaeology, artifacts, museum displays, camping, boats/rafts, character appearance, journal, collections, achievements, and statistics.
- Infinite Survival, Hardcore, Peaceful, Apocalypse, Creative, and Custom World rules/configuration.
- Full source creative editing toolset and undo/redo.
- Main menu, world screens, HUD, minimap, map markers, inventory, crafting, construction, journal, settings, themes, texture styles, appearance packs, and safe data-only content mods.
- Cooperative multiplayer features expanded from the source two-player implementation to a four-player target.

## 3D adaptation principles

- **World:** replace tile coordinates with world-space coordinates and streamed terrain/cave chunks. Retain deterministic generation and persistent edits.
- **Resources:** use 3D resource nodes, hit zones, tool interaction, physics drops, and server-authoritative pickup in multiplayer.
- **Inventory:** preserve source item identities and operations; rebuild the interface for touch and 3D context.
- **Construction:** place objects on terrain/surfaces with rotation, snapping, collision validation, layered building, removal/refund, and saved transforms.
- **Combat:** use 3D targeting, hit detection, animation states, readable telegraphs, navigation, and camera feedback.
- **Creatures/NPCs:** use 3D locomotion, navigation, behavior state machines, schedules, and streamed simulation.
- **Farming/fishing:** use 3D plots, crops, water volumes, fishing spots, tools, and animation while preserving source progression and rules.
- **Underground:** caves and depth layers become connected 3D spaces, with vertical travel and map-layer logic retained.
- **Multiplayer:** host-authoritative world state, explicit ownership, four-player replication, independent movement, late join/reconnect, and shared interactions.
- **Appearance:** convert source visual families into coherent 3D materials, shaders, meshes, lighting presets, and UI skins; do not force sprite sheets into the 3D renderer.

## Delivery policy

Features will ship in dependency-aware milestones. The first build is a technical vertical slice, not a reduction of the final game scope. A system is accepted only after implementation, save/load, UI, performance, and relevant multiplayer tests pass. The feature register tracks each feature from Not Started through Device-Tested and Accepted.
