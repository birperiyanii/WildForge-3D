# Legacy source audit and 3D port record

## Immutable source of truth

- Repository: https://github.com/birperiyanii/WildForge-Survival
- Release: `v1.0.0.3.3`
- Commit: `efdcecf6572859d8bebf38c6f2b4e0776531435b`
- Linked as a Git submodule at `Assets/_LegacySource`.
- Unity CI checks out recursive submodules so the original art library is present during import/build.

The legacy Python/Kivy runtime is reference material only. Gameplay rules, data and content are being ported to Unity C#; Python modules are not executed by the 3D game.

## Source inventory verified at the pinned commit

- 2,933 tracked files.
- 2,691 PNG images, 66 audio files and 4 font files.
- Gameplay modules include biomes, world generation, nature, entities, ecosystem, combat, bosses, inventory, items, recipes, equipment, farming, fishing, underground layers, ores, archaeology, seasons, transport, villages, NPCs, genetics, creative tools, mods, multiplayer and save migration.
- Automated source tests include core, biome, underground, multiplayer, mod, item-version and save-related suites.

## First C# ports

| Legacy source | 3D destination | Port state |
|---|---|---|
| `game/biomes.py` | `BiomeCatalog.cs` | 24 exact surface biome identities, source climate centers, weights, rarity gate, special-biome classification and source palette ported |
| `game/biomes.py` flora tables | `LegacyBiomeContentCatalog.cs` | Per-biome, per-ground flora probabilities ported for surface biomes, including shared rocky/sand tables and special ground variants |
| `game/world.py` world noise, climate, tile classification and natural object placement | `LegacyWorldNoise.cs`, `WorldStreamer.cs` | CRC32-derived seed streams, hash2/value-noise/FBM, calm-start climate, jittered 4×4 biome cells, biome-specific water/river/terrain classification and per-tile flora rolls ported |
| `game/nature.py` resource lifecycle | `LegacyNatureCatalog.cs`, `HarvestableNode.cs`, `WorldStreamer.cs` | Surface object hit points, guaranteed multi-drops, bonus-drop probabilities and regrowth intervals ported; save/load tracks scheduled regrowth |\n| `game/items.py` | `LegacyItemCatalog.cs`, `PlayerInventory.cs` | All 69 item identities, categories and source stack limits ported; inventory now applies item-specific stack caps |
| `game/recipes.py` | `LegacyRecipeCatalog.cs`, `PlayerCrafting.cs`, `LegacyCraftingStation.cs` | All 32 recipes, ingredient costs, craft durations, workbench range gate, five-job queue and discovered-recipe state ported; queue is saved |
| `game/farming.py` | `LegacyCropCatalog.cs` | All 18 crop definitions and five farm-animal product intervals ported as runtime data; field simulation and animal behavior remain open |
| `game/fishing.py` | `LegacyFishCatalog.cs` | All 17 fish, habitat, rarity, size, seasonal/night restrictions and catch constants ported as runtime data; fishing interaction remains open |
| `game/ores.py` | `LegacyOreCatalog.cs` | All 14 ore types, HP, yield ranges, depth weights, biome multipliers and vein sizes ported as runtime data; underground vein generation remains open |
| Legacy source assets | `Assets/_LegacySource`, `LegacyAssetImportPipeline.cs` | Pinned art library imported into Unity Sprite assets and 3D billboard prefabs; runtime factories use those prefabs with primitive fallbacks |

## Important parity requirements still open

- Source world generation: continent-scale + local height fields, river centerlines, lakes, coasts, spawn safety and biome-revision stability.
- Natural object lifecycle: exact multi-item drops, tool gates, damage/hit points, stump/log transitions, regrowth timers and chunk-persistent modified state.
- All five underground layers, biome regions, ore veins, cave portals, mine corridors, elevators, rails, hazards and loot tables.
- Full item/recipe/equipment catalogs and station-gated timed crafting queues.
- Combat, creature AI, population/ecology, taming, breeding, genetics, pets and mounts.
- Farming, fishing, cooking, seasons, weather/world events, NPCs/villages/quests, archaeology, modes, creative editing, mod management and four-player networking.
- Original sprites/audio/fonts must be mapped into Unity materials, billboards, animation, UI and sound systems; source assets are not themselves finished 3D models.

A port is not considered complete because a source file is linked or a data table exists. Each feature requires a Unity runtime implementation and the corresponding acceptance tests.
