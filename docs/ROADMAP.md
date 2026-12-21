# WildForge 3D — Roadmap

## Source of truth

The complete product target is **WildForge-Survival v1.0.0.3.3** at commit `efdcecf6572859d8bebf38c6f2b4e0776531435b`. The feature-by-feature 3D adaptation register is [LEGACY_FEATURE_ADAPTATION.md](LEGACY_FEATURE_ADAPTATION.md).

The milestones below sequence implementation by dependency. They do **not** define a reduced game scope. Every source feature remains in the final target unless the register explicitly identifies it as absent or unimplemented in the source.

## 0.1.0 — Project foundation

- [x] Separate Unity project repository created.
- [x] Feature source release pinned.
- [x] Full adaptation register documented.
- [x] Game design and technical architecture baseline recorded.
- [ ] Verify clean Unity Editor import and Android toolchain.

## 0.2.0 — 3D core vertical slice

- [ ] Player controller and first-/third-person camera switching.
- [ ] Mobile touch input and camera controls.
- [ ] Seeded terrain, chunk coordinates, streaming, and safe spawn.
- [ ] Basic forest environment, collision, interaction, gathering, and resource drops.
- [ ] Minimal inventory loop and local save/load.
- [ ] Android development build and device profiling.

## 0.3.0 — World and survival foundations

- [ ] Deterministic world generation and persistent chunk deltas.
- [ ] Surface biome framework and climate model.
- [ ] Day/night, weather, health, hunger, thirst, energy, temperature, wetness, illness, injury, and treatment.
- [ ] Resource ecology, regrowth, wildlife foundation, and world interaction.
- [ ] Map, compass, minimap, coordinates, discovery, and markers.

## 0.4.0 — Inventory, crafting, construction, and combat

- [ ] Full item definitions, bags, inventory operations, equipment, containers, durability, rarity, upgrades, and repair.
- [ ] Crafting recipes, queues, all source station families, smelting, and alloys.
- [ ] 3D building, furniture, shelter, lighting, storage, traps, and mechanisms.
- [ ] Weapons, armor, combat, enemy AI, alchemy, bosses, loot, and progression.

## 0.5.0 — Underground and exploration

- [ ] Five connected underground depth layers and procedural cave systems.
- [ ] All source ore families, hazards, treasures, abandoned mines, mine carts, rails, and elevators.
- [ ] Underground creatures, special caves, bosses, and per-layer maps.

## 0.6.0 — Living world and settlement systems

- [ ] Complete wildlife ecology, population, migration, breeding, genetics, and rare variants.
- [ ] Taming, pets, commands, abilities, equipment, mounts, and pet storage.
- [ ] NPC professions, schedules, dialogue, relationships, villages, quests, trade, development, and defense.

## 0.7.0 — Farming, seasons, and life systems

- [ ] Crops, soil, watering, fertilizer, disease, harvest, and plant genetics.
- [ ] Farm animals, animal products, fishing, bait, fish catalogue, and cooking.
- [ ] Seasons, weather families, world events, camping, home comfort, boats/rafts, archaeology, museum, and collections.
- [ ] Character appearance, journal, achievements, and statistics.

## 0.8.0 — Modes, creative tools, customization, and mods

- [ ] Infinite, Hardcore, Peaceful, Apocalypse, Creative, and Custom World modes.
- [ ] Full world creation, seed/share code, saved-world management, and safe settings.
- [ ] Full creative toolset, entity/NPC placement, time/weather control, flight, undo/redo.
- [ ] Source visual style families, UI themes, texture/material presets, and accessibility settings.
- [ ] Safe data-only content mod manager and per-world mod pinning.

## 0.9.0 — Four-player cooperative networking

- [ ] Host-authoritative session and world simulation.
- [ ] LAN, invitation/IP, relay-ready internet path, host approval, permissions, kick, reconnect.
- [ ] Four-player movement and world replication across independently streamed regions/layers.
- [ ] Chat, emotes, item transfer, healing/revive, shared markers, cooperative cave travel, and boss scaling.
- [ ] Save ownership, late join, conflict resolution, and content compatibility checks.

## 1.0.0 — Feature parity candidate

- [ ] Every source feature in the adaptation register implemented or explicitly resolved.
- [ ] Automated regression, persistence, deterministic generation, and multiplayer tests.
- [ ] Android device compatibility, performance, memory, thermal, and battery validation.
- [ ] Clean build from a fresh clone and release artifact verification.
- [ ] Release notes map each source feature to its 3D implementation and test evidence.

## Acceptance status vocabulary

Not Started → In Progress → Implemented → Automated-Tested → Device-Tested → Accepted.

A UI placeholder, design note, or untested code path is not an accepted feature.
