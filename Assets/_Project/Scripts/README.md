# Runtime foundation

The first installable prototype slice is being assembled on Unity 6.7.1f1. This is a vertical slice, not the full v1.0.0.3.3 feature migration.

## Included in the current source
- Seeded terrain height sampling in world coordinates and bounded chunk streaming.
- Keyboard/mouse controls in Editor and Android touch controls (movement joystick, look drag, jump, interact and camera toggle).
- First-/third-person camera switching with camera obstruction handling.
- Player capsule, harvestable wood/stone nodes and stack inventory data.
- Berry and freshwater interactions that restore hunger/thirst.
- Health, hunger, thirst, energy, temperature and wetness values; movement and jump consume energy.
- Day/night clock and sun/ambient lighting updates.
- Random world seed generation, seed persistence, 30-second autosave and backup recovery.
- In-game prototype HUD for needs, day/time and gathered wood/stone counts.
- Editor scene setup menu and automated Android ARM64 APK build entry point.

## Prepare the Editor
1. Open the repository root in Unity Hub using Editor 6000.7.1f1.
2. Wait for package resolution and script compilation.
3. Run WildForge → Setup First Test Scene. This also creates and activates the URP asset and Universal Renderer assets.
4. In Project Settings → Player, keep Active Input Handling on Input Manager (Old); the current runtime uses UnityEngine.Input and does not require the new Input System package.
5. Press Play.

## Development controls
- WASD: move
- Mouse: look
- Space: jump (costs energy)
- V: switch first/third person
- E: interact with a resource or consumable
- Esc: release mouse cursor

## Android touch prototype
- Left side: movement joystick
- Right side: drag to look
- Right action cluster: jump, use/interact, camera toggle

The touch overlay and OnGUI HUD are functional prototype UI, not final production UI. Test on a physical Android device before treating the APK as release-ready.

## Current limitations
The Unity project has not yet passed a Unity Editor import/compile, APK build, installation or device play-test. The current world is a single procedural terrain style with temporary primitive meshes. The source v1.0.0.3.3 migration remains the full target: production inventory/bag storage, all item catalogues, biome families, chunk edit persistence, crafting, construction, combat, wildlife, NPCs, farming, archaeology, modes, content mods and four-player networking are still to be implemented in later milestones.
