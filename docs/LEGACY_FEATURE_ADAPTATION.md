# WildForge 3D — Legacy Feature Adaptation Register

## Binding source baseline

**Source repository:** `birperiyanii/WildForge-Survival`  
**Source tag:** `v1.0.0.3.3`  
**Source tag commit:** `efdcecf6572859d8bebf38c6f2b4e0776531435b`  
**Source design references:** `GAME_DESIGN.md`, `CHANGELOG.md`, `PROGRESS.md`, `ARCHITECTURE.md`, `MASTER_PLAN.md`, `MODS.md`, `MULTIPLAYER_SETUP.md`, `TEST_REPORT.md`.

This register defines the feature-parity target for WildForge 3D. It supersedes any interpretation that the 3D project is a reduced redesign containing only a small forest survival loop.

## Non-negotiable adaptation rule

All player-facing systems and content present in the source tag are in scope for WildForge 3D. They must be **re-designed and re-implemented for a 3D Unity game**, not copied mechanically from Kivy/Python and not silently omitted.

- Preserve the purpose, player-facing capability, meaningful content, progression, and interactions of each source feature.
- Replace 2D tile/sprite implementation with appropriate 3D world, physics, animation, navigation, camera, UI, and persistence systems.
- Improve or extend implementation where required by the agreed 3D target, mobile performance, world streaming, save safety, or four-player networking.
- If a source feature cannot be translated one-to-one, document its 3D equivalent and acceptance criteria before treating it as complete.
- Do not mark a feature complete merely because a placeholder UI or data record exists.
- Keep the legacy repository and all its branches, tags, releases, and APKs unchanged.

## Adaptation categories

### 1. World generation, biomes, and exploration

Carry forward:
- Seeded, deterministic, effectively infinite procedural world generation.
- Natural/regional/balanced distribution controls; world seed entry, random seed, and shareable world configuration code.
- Safe starting-area selection and configurable starting biome(s).
- Twelve main and twelve special surface-biome definitions from the source design, including the later Savanna, Tundra, and ten special surface regions.
- Natural biome borders and transitions, biome-specific climate, terrain, resources, vegetation, wildlife, and structures.
- Rivers, lakes, coasts, hills, cliffs, mountains, forests, rare regions, and biome-dependent wood species.
- Chunk streaming, generation-versioning, deterministic object placement, and persistence of player changes.
- Five underground depth layers, procedural caves and tunnels, crystal/frozen/mushroom/ancient/lava/water cave variants, abandoned mine corridors, hidden rooms, ruins, treasure chests, secret recipe scrolls, and layer-specific maps.
- Fourteen ore/resource types, veins, depth and biome distribution, depletion/persistence, mine carts, rails, elevators, ropes, and underground hazards.
- Surface and underground map exploration, compass, coordinates, minimap, quick markers, custom colored markers, discovered layer switching, and navigation tracking.

3D adaptation examples: continuous terrain meshes or optimized terrain patches, 3D cave volumes, vertical shafts and traversable entrances, world-space landmarks, 3D navigation paths, and chunk-level save deltas. Preserve the gameplay meaning, not the old tile dimensions.

### 2. Survival, health, environment, and time

Carry forward:
- Health, hunger, thirst, energy, nutrition, body temperature, wetness, healing, and derived status effects.
- Environmental temperature affected by biome, day/night, weather, shelter, water, fire, and equipment.
- Illnesses, injuries, infection, poisoning, stomach illness, hypothermia, overheating, treatment items, bandages, medicines, antidotes, and health-status explanations.
- Rain, storms, snow, fog, heat/cold waves, drought, sandstorms, ash rain, spore clouds, and other authored weather events.
- Day/night cycle, sleep, beds, respawn points, shelter checks, campfires, heating, and indoor comfort.
- Balanced survival settings and difficulty controls.

All source balancing values are reference data; they must be play-tested and retuned for 3D travel distances, action timing, animation, and multiplayer without deleting the underlying survival systems.

### 3. Gathering, items, inventory, equipment, and storage

Carry forward:
- Resource nodes, tool-gated harvesting, hit points, tool durability, regrowth, world drops, item attraction/pickup, stacking, and full-inventory protection.
- The complete source item catalogue and its categories, identities, descriptions, stack rules, durability, use effects, placement behavior, and rarity.
- Inventory operations: move, merge, swap, split, sort, drop, drag-and-drop, search, categories, quick slots, and item transfer.
- The source backpack/bag-specific 4×6 storage behavior introduced in v1.0.0.3.3; bag contents remain attached to that bag item.
- Equipment slots and wearable gear, including armor pieces, shields, accessories, rings, necklace, bracelet, talismans, cloak, belt, brooch, spare slots, and pet equipment where applicable.
- Chest, shelf, storage, equipment, pet bags, saddlebags, and all container transfer rules.
- Item durability, repair, rarity, upgrade paths, and preservation of item identity/attributes when upgraded or repaired.
- Food, drink, medicine, potions, ammunition, projectiles, tools, weapons, building pieces, furniture, decorations, artifacts, and collectibles.

The 3D inventory UI must retain the source operations and item data while receiving a new mobile-friendly layout.

### 4. Crafting, stations, building, and mechanisms

Carry forward:
- Crafting recipes, quantities, timed jobs, queues, cancellation/refund rules, search, categories, station requirements, and output overflow behavior.
- All twelve source crafting station families: workbench, furnace, anvil, weapon bench, armor bench, leatherworking bench, loom, stonecutter, jeweler, alchemy table, mechanical bench, and crystal table.
- Ore smelting, ingots, alloys, and all source material progression.
- Construction mode, placement preview, validity feedback, rotation, snapping/alignment, removal, material selection, layer ordering, roofs, floors, walls, doors, beds, furniture, lighting, storage, and shelter/comfort calculations.
- Building damage and dismantling/refund rules.
- Traps, pressure plates, mechanical doors, rails, mine carts, elevators, and other non-automated mechanisms present in the source.
- Home comfort and decorative furnishing benefits.

3D equivalents must use world-space placement, surface/terrain validation, collision/overlap checks, rotation and snapping, structural visualization, and persistence of placed objects. Do not reduce construction to a flat 2D grid.

### 5. Combat, enemies, bosses, and progression

Carry forward:
- All source weapons and combat roles: sword, battle axe, dagger, spear, hammer, bow, crossbow, staff, shield, and ammunition/projectiles.
- Armor, defensive stats, damage types, range, attack cadence, critical hits, weaknesses, dodge/invulnerability windows, blocking, durability, upgrades, and repairs.
- Enemy archetypes and AI behaviors: charging, heavy telegraphed attacks, ranged attacks, area attacks, retreat, pursuit, and biome/depth-specific threats.
- All three surface/major bosses and underground bosses, their phases, telegraphs, weaknesses, loot, altars, respawn rules, and player-count scaling.
- Boss progression gates and all source boss-related world settings.

3D adaptation must include 3D hit detection, navigation, animation/state machines, attack telegraphs, camera feedback, and multiplayer authority.

### 6. Wildlife, ecology, pets, genetics, and mounts

Carry forward:
- Passive/neutral/aggressive wildlife, biome-specific species, daily routines, feeding, drinking, sleeping, herding, predator/prey relationships, scavenging, migration, population recovery, breeding, offspring, and rare variants.
- Taming/trust systems, pet health/loyalty/hunger/thirst/energy, commands, abilities, pet inventory, revival/return behavior, and pet management UI.
- Mounts and riding, including horses/camels and other applicable species.
- Pet equipment and accessories: collars, leads, harnesses, saddlebags, scarves, and their gameplay effects.
- Animal genetics and inheritance: size, speed, resilience, yield, temperature adaptation, color variants, and rare mutations.
- Plant seed lineage and inherited growth/yield/resistance properties.
- Farm animal products and husbandry systems.

### 7. NPCs, settlements, quests, economy, and social systems

Carry forward:
- Seed-generated biome-specific villages and special communities.
- NPC professions, schedules, personalities, stories, families/friendships, dialogue, trust, gifts, and relationships.
- Quest types, daily offers, active quest limits, rewards, and journal tracking.
- Trading, buying/selling/barter, currency, daily stock and purse limits.
- Village needs, donations, projects, construction, repairs, defense, guards, towers, attacks, and settlement growth.
- NPC and pet pathfinding around buildings, fences, and obstacles.

### 8. Farming, fishing, cooking, seasons, weather, and world events

Carry forward:
- Soil preparation, crop planting, growth stages, climate/season suitability, watering, rain, fertilizer/compost, crop disease, pruning, harvest tools, regrowth, and all source crop varieties (including the 18-crop baseline).
- Farm animals, breeding and product cycles.
- Fishing across the source water environments, all 17 fish types, bait, season/time/biome tables, bite timing, and collection.
- All source meals (including the 20-meal baseline), recipes, cooking stations, food buffs, potions, and non-stacking effect rules.
- Four seasons, seasonal climate/visual changes, nine weather-event families, and eight world-event families.
- Seasonal migration, flowering/harvest/festival events, rare wildlife events, meteor showers, and seasonal fishing.

### 9. Archaeology, collections, museum, camping, travel, and character

Carry forward:
- Excavation sites, artifact discovery, collectible records, milestone rewards, museum displays, glass cases, display shelves, aquariums, pedestals, and artifact placement/retrieval.
- Camp kits, tents, campfires, flags, sleep, shelter, home comfort, and map markers.
- Rafts and boats, water traversal, boarding/disembarking, wear, and repair.
- Character appearance customization, layered appearance/color choices, clothing, unlockable cosmetics, and character profile.
- Exploration journal, collections, 36 source achievements, and 26 source statistics, with their progression and rewards.

### 10. Game modes, world configuration, and creative tools

Carry forward the five core modes and the separate Custom World option:
- Infinite Survival.
- Hardcore/permadeath with run archive and new-run flow.
- Peaceful.
- Apocalypse with safe/dangerous/deadly regions, abandoned settlements, and altered world conditions.
- Creative with free building/editing and flight.
- Custom World with configurable world generation and gameplay rules.

Carry forward world creation and saved-world management: world name, seed, share code, starting biome(s), world size/distribution controls, resource and structure density, difficulty, needs rates, weather, seasons, day length/time speed, threats, bosses, starting equipment/currency/time/season, and safe-edit restrictions.

Creative mode must retain all fourteen source editing tools, radius selection, place/delete/fill/clear/raise/lower/flatten/paint/biome change/water add-remove/vegetation placement/move/copy operations, time and weather control, entity/NPC placement and editing, flight, and up to sixty undo/redo operations subject to the source change cap.

### 11. UI, accessibility, appearance, and content mods

Carry forward the complete functional surface:
- Main menu, world creation, saved worlds, pause, character, inventory, equipment, crafting, construction, health, map, journal, achievements, pets, NPC dialogue/trade, settings, market, multiplayer lobby/chat, mod manager, and creative UI.
- HUD needs/status bars, minimap, coordinates, quick slots, contextual action buttons, touch joystick/control customization, left-handed layout, keyboard/mouse support where applicable, remapping, interface scale, text scale, graphics quality, brightness, FOV, FPS cap, chunk/view distance, and audio controls.
- The 12 visual style families, 11 interface themes, and 5 source texture resolutions are feature targets. Their visual assets may be rebuilt as native 3D materials, meshes, shaders, icons, and UI skins; do not force 2D sprite packs into 3D unchanged.
- The source coin market and cosmetic unlock structure must be represented in the product design. No real-money purchase implementation is authorized by this feature-parity register; monetization and platform compliance require a separate explicit decision.
- Content Mod Manager: safe data-only mod packages, manifest/catalog, install/remove/enable/disable, per-world pinned mod definitions, integrity validation, and no arbitrary executable code loading. Multiplayer mod compatibility requires content/version handshake.
- Keep UI readable, responsive, safe-area aware, and operable on phone and tablet.

### 12. Multiplayer and cooperative play

The source implementation supports two players in its documented baseline. The WildForge 3D target is **up to four players**.

Carry forward and extend:
- Host-authoritative world state and server-side validation of world-changing actions.
- LAN discovery and direct IP joining, invitation/room codes, host approval, kick/permissions, reconnect handling, and session state.
- Internet relay/server path as a deployable service (not falsely described as publicly hosted until a service is actually deployed).
- Bluetooth/local connection is a platform-specific option only if it can be implemented and tested reliably on supported Android devices.
- Chat, quick messages, emotes, selected-item transfer, healing/revive, shared map markers, player positions, cooperative cave/layer transitions, and boss scaling.
- Separate player inventory/health/personal statistics and explicit ownership rules for shared world state, quests, achievements, pets, NPC interactions, and trading.
- Four-player synchronization, independent movement across streamed regions/layers, late join, reconnect, conflict handling, save authority, and host disconnect policy.

The four-player target supersedes the legacy two-player cap. The source multiplayer features remain in scope; the 3D implementation must define and test four-player behavior.

## Explicit source limitations and exclusions

These are not to be silently misrepresented as completed source features:
- The source v1.0.0.3.3 tag's APK/device verification status must be preserved accurately; a 3D implementation needs its own tests.
- Legacy real-device multiplayer/Bluetooth and 60 FPS were not fully verified in the source report. They require fresh device testing.
- The source intentionally did not implement a pollution system. Do not add it as a claimed inherited feature unless separately approved.
- Source guest restrictions (NPC dialogue/trading, shared quest/achievement ownership, etc.) must be reviewed and improved where the 3D multiplayer design allows; do not perpetuate a limitation without documenting it.
- A separate crane was not present in the source status register; vertical transport used elevators. Do not claim a crane exists.
- Monetization details must not be inferred from the legacy coin-market UI.

## 3D implementation and release policy

- All categories above are part of the product target. They will be implemented in dependency-aware milestones, not all in the first prototype.
- Early playable builds may expose only completed systems, but the feature register remains the full acceptance baseline.
- Every feature is tracked as: Not Started / In Progress / Implemented / Automated-Tested / Device-Tested / Accepted.
- A feature is **Accepted** only after its gameplay behavior, save/load behavior, UI, performance impact, and (where relevant) multiplayer replication have been tested.
- Unity code, assets, scenes, prefabs, shaders, and UI must be authored for the 3D project. The old Python/Kivy renderer is not a runtime dependency.
- Legacy source files may be consulted as behavioral references. Third-party asset/code licensing and provenance must be checked before reuse.
