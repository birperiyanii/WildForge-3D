# Feature Traceability — v1.0.0.3.3 to WildForge 3D

Source of truth: WildForge-Survival tag v1.0.0.3.3  
Target: WildForge 3D, Unity 6.7 LTS, Android first, four-player co-op.

This document links every legacy feature family to its 3D implementation area and acceptance gate. It is a delivery tracker, not a declaration that these systems are already complete.

## Status definitions

- **Not Started:** no implementation exists.
- **In Progress:** code or content is actively being built.
- **Implemented:** runtime behavior exists, but required tests may be missing.
- **Automated-Tested:** automated tests pass.
- **Device-Tested:** tested on declared physical Android devices.
- **Accepted:** gameplay, persistence, UI, performance and multiplayer behavior (where relevant) pass acceptance.

## Current foundation slice

| Feature | 3D destination | Current status | Acceptance evidence still required |
|---|---|---|---|
| Seeded height sampling | World generation | In Progress | deterministic automated test |
| Source-parity biome classification, original per-tile flora tables, sprite prefabs, multi-drop nature data and saved regrowth | World generation, art, interaction and persistence | In Progress | Unity compile, source seed parity tests, per-tile placement checks, drop/bonus tests, timed regrowth, save/load, chunk reload and Android profiling |
| Terrain mesh chunk creation | World runtime | In Progress | scene/play-mode test and seam test |
| Bounded chunk streaming | Streaming | In Progress | travel/unload/reload test, profiling |
| CharacterController movement | Player | In Progress | collision, slopes, mobile device test |
| First/third-person camera toggle | Player presentation | In Progress | camera obstruction and device test |\n| Android touch joystick, look drag, jump, interact, camera toggle | Input and Player | In Progress | multi-touch behavior, safe-area layout, physical device test |
| Resource node harvesting | Interaction | In Progress | tool gates, hit feedback, persistence |
| Item stack inventory model | Items | In Progress | split/merge/swap/capacity tests |
| Versioned player/inventory/survival JSON | Save | In Progress | recovery, migration and corruption tests |\n| Health, hunger, thirst, energy, body temperature, wetness baseline | Survival | In Progress | balance, environmental coupling, illness/injury and device tests |\n| Day/night cycle and persisted day/time | Time and Environment | In Progress | lighting visual test, calendar progression, save migration and device tests |\n| Random world seed persistence and autosave backup recovery | World and Save | In Progress | restart, corruption recovery, world identity and device tests |\n| Berry and freshwater consumables | Survival and Interaction | In Progress | interaction reach, depletion, balance and device tests |\n| Android touch controls and development needs HUD | Input and UI | In Progress | safe-area, multi-touch, readability and physical device tests |\n| Android ARM64 APK build pipeline | Build and Release | In Progress | Unity license activation, successful CI build, APK installation and device smoke test |

## Full feature traceability

| Legacy feature family | Unity 3D subsystem | Acceptance requirements | Status |
|---|---|---|---|
| Infinite seeded world, 12 main + 12 special biomes, rivers, lakes, coasts, terrain variety | World generation, biome content, streaming | deterministic seed tests, natural transitions, biome distribution tests, chunk seam tests | In Progress |
| Original item catalog, item-specific stack limits and 32 timed recipes with station gates | Inventory and crafting | In Progress | source parity, queue save/load, material consumption, output overflow and workbench range tests |
| Original 18 crops, five farm-animal product profiles, 17 fish and 14 ore definitions | Farming, fishing and mining | In Progress | runtime field growth, seasons, animal production, habitat fish selection, depth-weighted ore generation and interaction tests |
| Five underground layers, caves, mines, ore veins, rails, elevators, hazards, treasures | Underground world, traversal, mining | layer transition, cave navigation, ore persistence, transport and hazard tests | Not Started |
| Health, hunger, thirst, energy, nutrition, temperature, wetness, illness, injury, poisoning | Survival and status effects | rate/balance tests, treatment tests, save/load, co-op authority | Not Started |
| Weather, day/night, sleep, shelter, campfire, seasonal climate | Time and environment | calendar determinism, environmental effect tests, save/load | Not Started |
| Full item catalogue, tools, drops, durability, stack rules, bag-specific storage | Items, inventory, equipment | catalogue audit, move/merge/split/sort/drop, bag ownership and overflow tests | Not Started |
| Armor, shields, accessories, rings, necklace, bracelet, talisman, cloak, belt, brooch, pet gear | Equipment | slot compatibility, stat calculation, appearance and persistence tests | Not Started |
| Chests, shelves, containers, storage and transfer | World containers | ownership, transfer, persistence and concurrent access tests | Not Started |
| Twelve crafting station families, queues, timed jobs, refunds, smelting, alloys | Crafting | recipe coverage, station gating, queue cancellation/refund tests | Not Started |
| Building, roofs, floors, walls, doors, beds, furniture, lighting, traps, mechanisms | Building and mechanisms | 3D placement, collision, snapping, structural validation, persistence | Not Started |
| Weapons, combat roles, damage types, dodge, block, enemies, bosses, phases and gates | Combat and AI | hit validation, animation/telegraph, loot, progression and co-op scaling | Not Started |
| Wildlife routines, ecology, breeding, genetics, migration, taming, pets, mounts | Ecology and companion systems | lifecycle simulation, population bounds, taming, mount and persistence tests | In Progress (baseline four-species spawner and simple flee/predator behaviors committed; full source ecology remains open) |
| NPC professions, schedules, stories, relations, quests, trade and settlements | NPC, quest and settlement systems | navigation, schedule, dialogue, economy, defense and save tests | Not Started |
| Crops, 18-crop baseline, genetics, farming, livestock | Farming | growth/season/soil/water tests, harvest and persistence | Not Started |
| 17 fish, bait, 20 meals, cooking, food buffs | Fishing and cooking | biome/time/season tables, recipe and effect tests | Not Started |
| Four seasons, nine weather-event families, eight world-event families | Time and environment | event scheduling, deterministic replay, effect and save tests | Not Started |
| Archaeology, artifacts, museum displays, camping, boats/rafts | Exploration and collections | discovery, display, retrieval, travel and persistence tests | Not Started |
| Character customization, journal, collections, 36 achievements, 26 statistics | Character and progression | unlock conditions, profile persistence, UI and migration tests | Not Started |
| Survival, Hardcore, Peaceful, Apocalypse, Creative, Custom World | Modes and world rules | mode-specific rule enforcement, world creation and save compatibility | Not Started |
| Fourteen creative editing tools, radius selection, 60-step undo/redo | Creative tools | edit correctness, undo/redo limits, world save tests | Not Started |
| Main menu, world management, HUD, inventory, map, settings, accessibility, themes | UI and accessibility | touch target, safe-area, text scale, localization and usability tests | Not Started |
| Twelve visual families, eleven interface themes, five texture resolutions | Art direction and UI skin system | 3D material/UI skin coverage and device performance | Not Started |
| Data-only Content Mod Manager | Content pipeline and mod manager | manifest validation, integrity, enable/disable, world pinning, no executable code | Not Started |
| LAN, direct IP, room codes, permissions, chat, transfer, revive, markers, relay | Four-player networking | four-device tests, late join, reconnect, host authority and conflict tests | Not Started |

## Delivery policy

- All rows remain release-scope requirements. Milestones sequence the work; they do not remove features.
- No row may be marked Accepted until its listed acceptance requirements pass.
- Any source-to-3D behavior change must be recorded here with rationale and equivalent player-facing capability.
- Legacy repository, tags, releases and APKs remain unchanged.


## 3D wildlife foundation update — 2026-12-21

- Added `WildlifeSystem` to the runtime bootstrap.
- Added low-poly 3D procedural meshes for rabbit, deer, fox and wolf.
- Added source-baseline population defaults (16 rabbits, 9 deer, 5 foxes, 4 wolves).
- Added basic roaming, player-proximity flee behavior for prey, wolf pursuit and timed contact damage.
- This is a first runtime slice only. It does **not** yet port the complete source ecosystem: species-specific prey hunting, feeding, breeding, genetics, migration, taming, pets, mounts, death/loot, persistence, animation, and biome-aware spawn tables remain open.
- The Unity validation workflow ran for the bootstrap commit but failed before Unity import/compilation: GameCI attempted to open the masked `UNITY_LICENSE` value as a file path (`ENOENT`). The repository secret must be corrected to the license payload format expected by GameCI. No C# compile, automated test, APK build, or physical-device test has therefore been completed. Status remains In Progress.
