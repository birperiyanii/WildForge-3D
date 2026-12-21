# WildForge 3D — Technical Architecture

## Baseline

- Unity Editor: **6000.7.0f1** (Unity 6.7 LTS)
- Render pipeline: **URP 17.7.0**
- Runtime language: C#
- Initial target: Android / IL2CPP
- Input: Unity Input System supplied with the 6.7 editor; keep platform input behind an input abstraction.
- Multiplayer: architecture-ready, but no network dependency in the first offline prototype.

## Architectural rules

- Keep gameplay/domain logic independent of scene presentation where practical.
- Prefer composition and small focused components over deep inheritance.
- Use ScriptableObjects for authored definitions (items, recipes, biomes, creatures, tuning).
- Use stable IDs for saved entities; never use scene instance IDs as persistent identity.
- Keep world generation deterministic and separate from world-state persistence.
- Avoid loading the entire world. Stream chunks around the active player(s).
- Treat mobile memory, draw calls, shader cost, thermal throttling, and battery use as first-class constraints.

## Proposed modules

| Module | Responsibility |
|---|---|
| Bootstrap | Startup, service composition, game state |
| Input | Device-independent actions; touch and gamepad/keyboard adapters |
| Player | Movement, interaction, camera modes |
| World | Seed, biome selection, chunk coordinates, generation and streaming |
| WorldState | Player modifications and persistent chunk deltas |
| Interaction | Target detection and interaction contracts |
| Items | Item definitions, stacks, inventory |
| Crafting | Recipe definitions and crafting validation |
| Survival | Health, hunger, temperature and status effects |
| Save | Versioned local save data and migration |
| UI | HUD, inventory, settings, touch controls |
| Networking (later) | Session, authority, replication, reconnect handling |

## World generation and streaming

- Chunk coordinates are integer grid coordinates; world-space conversion belongs to one utility.
- Generation inputs are seed + chunk coordinate + generation version.
- Use deterministic noise and seeded random streams. Never use an unseeded global random source for persistent world content.
- Generate terrain and static placement data off the main thread only where Unity API constraints permit; create Unity objects and meshes on the main thread.
- Load a bounded neighborhood around each active player and unload distant chunks.
- Persist player edits as compact chunk deltas, not full copies of generated terrain.
- Version generation algorithms so future updates can migrate or preserve existing worlds.

## Multiplayer direction

The target is four concurrent players. Before networking implementation, define host authority, world ownership, save authority, late join, disconnect/reconnect, and conflict resolution. Do not assume that a single-player save format is automatically safe for concurrent writes.

## Quality gates

- Deterministic generation test: same seed + coordinates produce the same output.
- Persistence test: edits survive chunk unload/reload and app restart.
- Performance test: measure on real Android devices, not only in the Editor.
- Build test: clean Android build from a fresh clone.
- Compatibility test: save migration across declared project versions.
