# WildForge 3D — Roadmap

## Source of truth

The complete product target is **WildForge-Survival v1.0.0.3.3** at commit `efdcecf6572859d8bebf38c6f2b4e0776531435b`. The feature-by-feature 3D adaptation register is [LEGACY_FEATURE_ADAPTATION.md](LEGACY_FEATURE_ADAPTATION.md), with implementation status and acceptance evidence in [FEATURE_TRACEABILITY.md](FEATURE_TRACEABILITY.md).

The milestones below sequence implementation by dependency. They do **not** define a reduced game scope. Every source feature remains in the final target unless the register explicitly identifies it as absent or unimplemented in the source.

## 0.1.0 — Project foundation

- [x] Separate Unity project repository created.
- [x] Feature source release pinned.
- [x] Full adaptation register documented.
- [x] Game design and technical architecture baseline recorded.
- [x] Feature traceability and acceptance vocabulary added.
- [x] Initial Unity runtime code scaffold committed.
- [ ] Verify clean Unity Editor import and Android toolchain.\n- [x] Add Unity 6.7.1f1 Android ARM64 CI build entry point and GitHub Actions artifact workflow.\n- [x] Generate and activate mobile-tuned URP pipeline/renderer assets from the Editor setup and CI build entry points.\n- [ ] Add Unity Personal license secrets to repository and run the first CI APK build.\n- [ ] Install and smoke-test the APK on a physical Android device.
- [ ] Compile and play-test the initial runtime scaffold in Unity Editor.

## 0.2.0 — 3D core vertical slice

- [x] Initial keyboard/mouse player controller and first-/third-person camera toggle code committed (not yet Editor-tested).
- [x] Initial seeded height sampling, terrain mesh generation, and bounded chunk streaming code committed (not yet seam/performance-tested).
- [x] Basic resource interaction and harvesting code committed (not yet gameplay-tested).
- [x] Initial stack inventory model and local player/inventory/survival JSON save code committed (not yet migration/recovery-tested).
- [x] Initial health, hunger, thirst, energy, temperature and wetness model, berry/water recovery interactions and in-game prototype HUD committed (not yet balance-tested).
- [x] Day/night world clock, sun/ambient-light cycle and persisted day/time state committed (visual tuning pending).\n- [x] Random procedural world seed generation and persistence added.\n- [x] 30-second autosave and backup recovery added (crash/recovery testing pending).
- [x] Android touch input prototype wired into movement, look, jump, interaction and camera toggle (physical-device test pending).
- [x] Terrain chunk normals use global height samples to reduce visual seams; streamed mesh cleanup added.
- [x] Editor menu command added to generate a test scene and register it in Build Settings.
- [x] Initial Android touch joystick, look drag, jump, interact, and camera toggle prototype committed (device-tested status pending).
- [ ] Production terrain/material setup, biome-aware generation, collision validation, and safe spawn.
- [ ] Full inventory UI, item definitions, pickup feedback, and persistent chunk edits.
- [ ] Android development build and physical-device profiling.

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

- [x] Add first 3D wildlife runtime slice: rabbit, deer, fox and wolf procedural models, baseline populations, roaming, prey flee and wolf pursuit.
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
