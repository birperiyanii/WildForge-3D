# WildForge 3D — Game Design

## High concept

WildForge 3D is an open-ended, 3D sandbox survival and life-simulation game. Players explore a persistent procedural world and choose their own pace: gather, craft, build, farm, explore, trade, or fight. There is no mandatory linear ending in the core experience.

## Design pillars

1. **Player freedom:** multiple viable playstyles without forcing a single progression route.
2. **A persistent world:** a world seed defines generation; player-made changes survive unloading and reloading chunks.
3. **Readable survival:** hunger, health, and temperature create meaningful pressure without arbitrary punishment.
4. **Discoverable depth:** biomes, resources, creatures, structures, recipes, and secrets reward exploration.
5. **Mobile-first usability:** touch controls, readable interface, scalable graphics, and stable frame pacing.

## Confirmed project constraints

- Android is the first target platform.
- The world is procedurally generated and effectively expandable through chunk streaming.
- Camera can switch between first-person and third-person.
- Multiplayer target is a maximum of four players.
- Single-player must remain playable without an internet connection.
- The 3D project lives in this repository and does not replace or overwrite the legacy 2D project.

## Core gameplay systems

### Survival

- Health, hunger, and body temperature.
- Environmental temperature is influenced by biome, weather, time, and equipment.
- Effects should escalate gradually and communicate their cause to the player.
- Exact rates and thresholds are balancing data, not hard-coded design assumptions.

### World and exploration

The long-term world plan includes forest, meadow, mountain, desert, snow, swamp, tropical, coast, and volcanic environments. The first playable milestone uses one forest biome only.

World generation must be deterministic from a seed. Chunk loading/unloading must not erase player modifications. Generation and persistence are separate responsibilities.

### Gathering, crafting, and building

- Resources are gathered through contextual interaction.
- Inventory capacity and item stacking are data-driven.
- Recipes are data assets, not hard-coded UI rules.
- Building should support placement validation, rotation, and persistent ownership/world state.

### Creatures and world activity

The broader design may include passive, neutral, and hostile wildlife; villages and NPCs; bosses; farming; animal husbandry; fishing; seasons; weather; archaeology; and discoverable structures. These systems are staged after the core loop is proven.

## First playable prototype scope

1. One forest environment with seeded terrain.
2. Player movement and first-/third-person camera toggle.
3. Basic touch-friendly controls.
4. A small set of gatherable trees and rocks.
5. Resource collection and a basic inventory.
6. A simple local save/load path.
7. Android development build and device performance test.

Anything outside this list is deferred until the prototype is stable.
