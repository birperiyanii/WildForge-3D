# WildForge 3D — Technical Architecture

## Engine baseline

- Unity Editor: **6000.7.1f1** (Unity 6.7 LTS patch release)
- Render pipeline: URP **17.7.0**
- Runtime language: C#
- First shipping target: Android / IL2CPP / ARM64
- Primary input: touch; Editor development adapter: keyboard and mouse
- Multiplayer ceiling: four concurrent players
- Offline single-player must work without network services.

## Architecture principles

1. Domain rules must not depend on scene objects, renderers, UI widgets, or network transport.
2. ScriptableObjects define authored content; stable string/GUID identifiers define persisted content identity.
3. World generation is deterministic from (world seed, generation version, chunk coordinate, feature stream).
4. Generated terrain and player-authored world deltas are stored separately.
5. A chunk is disposable runtime presentation; persistent world identity is its coordinate plus world ID.
6. All world-changing multiplayer commands are host-authoritative and validated before commit.
7. Mobile memory, CPU/GPU frame time, draw calls, shader variants, thermal limits, battery use, and install size are release constraints.
8. No feature is accepted based only on a placeholder, menu entry, or data definition.

## Runtime layers

| Layer | Owns | Must not own |
|---|---|---|
| Domain | Rules, IDs, item stacks, needs, recipes, damage, quests, progression | Unity scene objects, UI, sockets |
| Application | Use cases, commands, validation, save orchestration | Rendering details |
| Content | ScriptableObject definitions, catalogues, balance data | Mutable player/world state |
| World runtime | Chunk generation, streaming, terrain meshes, ecology placement | Persistent source-of-truth state |
| Presentation | Camera, animation, audio, VFX, HUD, menus, interaction feedback | Gameplay authority |
| Infrastructure | Local storage, cloud/relay adapters, telemetry opt-in, platform APIs | Game design rules |
| Multiplayer | Session, host authority, replication, reconciliation, reconnect | Client-trusted world writes |

## Module boundaries

| Module | Responsibility | Dependencies |
|---|---|---|
| Bootstrap | Composition root, startup, scene/service validation | All runtime interfaces |
| Input | Action map, touch controls, keyboard/mouse/gamepad adapters | Application commands |
| Player | Movement, camera modes, equipment visuals, interaction | Input, Domain |
| World | Seed, biomes, chunk coordinates, terrain and structure generation | Content, WorldState |
| WorldState | Player edits, placed objects, depleted nodes, container state | Domain, Save |
| Streaming | Per-player chunk demand, load/unload, pooling, LOD | World, WorldState |
| Interaction | Targeting, range checks, interaction contracts | Player, Items, World |
| Items | Definitions, stacks, inventory, bags, containers, equipment | Content |
| Crafting | Recipes, stations, queues, time jobs, refunds | Items, Time |
| Survival | Needs, temperature, wetness, illness, injury, effects | Time, Environment, Items |
| Combat | Hit validation, weapons, defenses, status, enemy/boss state | Player, Items, AI |
| Ecology | Wildlife population, schedules, reproduction, migration, taming | World, Time |
| NPC & Settlements | Navigation, dialogue, trade, quests, settlement simulation | AI, Items, WorldState |
| Farming & Fishing | Soil, crops, genetics, livestock, fishing tables | Time, Environment, Items |
| Time & Environment | Calendar, day/night, seasons, weather, world events | World, Survival |
| Building | Placement, snapping, validation, structural and comfort rules | Items, WorldState |
| Archaeology & Collections | Excavation, artifacts, museum, journal, achievements | World, Items |
| Save | Versioned local save, snapshots, migrations, backup/restore | Domain, WorldState |
| UI | HUD, inventory, map, journal, crafting, settings, accessibility | Application |
| Content Mods | Signed/validated data-only packages and compatibility metadata | Content |
| Networking | Session, authority, state replication, reconnect, relay adapter | Application, Save |

## World generation and streaming

- Chunk coordinates are integer grid coordinates; a single utility owns world/chunk conversion.
- Generation inputs are world seed + generation version + chunk coordinate + named deterministic random streams.
- Avoid global unseeded random state for any persistent content.
- Terrain generation must be independent from mesh creation. Generation produces data; the main thread creates Unity objects and meshes.
- Generate only the active players' bounded chunk neighborhoods. Multiplayer demand is the union of all active player neighborhoods.
- Use pooling, mesh LOD, collider distance bands, vegetation instancing, and per-biome content budgets.
- Store terrain/player edits as compact chunk deltas. Regeneration must never overwrite saved edits.
- Persist generation algorithm versions and content catalogue versions with every world.
- A deterministic seam test must compare adjacent chunk border heights and normals.

## Save model

World save root includes:
- schema version, game build, content catalogue version, world ID, seed, generation version, world rules, calendar state;
- per-player profile, transform, inventory/bag contents, equipment, needs, effects, skills, journal and progression;
- chunk delta records for edited terrain, harvested/regrown nodes, placed buildings, containers, traps and mechanisms;
- NPC/settlement state, ecology overrides, crop/farm state, archaeology discoveries, world events;
- multiplayer authority metadata and a monotonic world revision.

Writes use a staged temporary file, validation, and atomic replacement where the platform permits. Keep rotating recovery backups. Migrations must be explicit and tested from every supported save schema. A client must never overwrite a newer host revision.

## Four-player multiplayer

Target topology: listen-server/host-authoritative session for player-hosted co-op, with transport abstracted behind a session interface. The chosen transport/relay package is a replaceable infrastructure detail and must be validated against Android, privacy, cost, and licensing before integration.

Authority rules:
- Host validates movement envelopes, interactions, harvesting, crafting, damage, inventory transfer, building placement, NPC trades, quest state and world edits.
- Clients send intent/commands; they do not publish authoritative world state.
- Player-private state (inventory, equipment, health, personal statistics) is private to its owner and host.
- Shared world state has one authoritative revision stream.
- Late join receives a versioned world/player snapshot plus subsequent deltas.
- Reconnect uses player identity + session token; stale commands are rejected.
- Host disconnect policy must be explicit: pause, host migration (only if implemented), or session termination with recoverable save.
- All four players may move independently across streamed surface/underground chunks. Server interest management must avoid replicating the entire infinite world to every client.
- Boss scaling, revive, item transfer, shared markers, chat, emotes, permissions, kick, LAN discovery, invite codes and relay are separate testable capabilities.
- Bluetooth is not a promised transport until real Android device tests prove reliable operation.

## Android performance budgets (initial targets, subject to device matrix)

| Metric | Initial target |
|---|---|
| Frame rate | Stable 30 FPS on minimum supported device; 60 FPS on recommended tier |
| Main-thread frame time | 33.3 ms maximum at 30 FPS target |
| Visible terrain chunks | Configurable; default radius tuned on device |
| Runtime allocations | No recurring per-frame managed allocations in hot loops |
| Draw calls | Use instancing/combining and profile per device tier |
| Save operations | No blocking large-world serialization on the render thread |
| Memory | Track peak memory during chunk travel, cave transitions and multiplayer |

These are engineering targets, not verified results. Device classes and exact budgets will be fixed after the first Android profiling pass.

## Test and acceptance gates

- Unit: item stack operations, inventory overflow, recipes, damage, needs, deterministic random streams, time/calendar.
- Property: same seed/coordinate/version gives identical generated data; chunk borders are continuous.
- Integration: save/load, chunk unload/reload, item transfer, crafting cancellation/refund, world edit persistence.
- Multiplayer: host validation, four-player replication, late join, reconnect, conflict rejection, chunk interest management.
- Performance: Android profiling on minimum and recommended devices, including thermal soak.
- Release: clean clone import, Android IL2CPP build, install, launch, suspend/resume, save recovery, offline mode.

## Current implementation boundary

The repository currently contains an early runtime scaffold: deterministic height sampling, bounded terrain chunk creation with global-sample seam normals, keyboard/mouse and initial Android touch controls, first-/third-person camera switching with camera obstruction handling, simple harvesting, a stack inventory model, initial health/hunger/thirst/energy/temperature/wetness values, berry and freshwater recovery interactions, a day/night clock, an in-game prototype HUD, automatically generated URP pipeline/renderer assets, random seed generation, and versioned local persistence for player position, inventory, survival values, calendar state and seed with periodic autosave and backup recovery. These systems are implementation scaffolds only: they have not been imported, compiled, play-tested, balanced, or profiled in Unity. This is not a verified Unity build or APK. Production touch UI, authored scenes, persistent chunk edits, complete content definitions, full survival/environment coupling, crafting, AI, content mods and multiplayer remain unimplemented and tracked in the full feature register.
