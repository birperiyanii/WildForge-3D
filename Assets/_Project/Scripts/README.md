# Runtime foundation

The first implementation slice is a Unity 6.7 URP-oriented code scaffold.

## Included
- Seeded terrain height sampling using world coordinates.
- Bounded runtime chunk creation and streaming.
- CharacterController movement with keyboard/mouse in Editor and an initial Android touch adapter (virtual joystick, look drag, jump, interact and camera toggle).
- First-/third-person camera toggle.
- Resource harvesting and a stack-based inventory model.
- Versioned local player/inventory JSON save and load.
- Editor menu command for generating the first test scene and adding it to Build Settings.

## Prepare the Editor
1. Open the repository root in Unity Hub using Editor 6000.7.1f1.
2. Wait for package resolution and script compilation.
3. Run WildForge → Setup First Test Scene.
4. Set Active Input Handling to Both or Input Manager (Old) in Project Settings → Player.
5. Press Play.

## Development controls
- WASD: move
- Mouse: look
- Space: jump
- V: switch first/third person
- E: harvest the targeted resource
- Esc: release mouse cursor

## Android touch prototype
- Left side: movement joystick
- Right side: drag: camera look
- Right action cluster: jump, use/harvest, camera toggle

The current touch controls are a functional prototype overlay, not the final production HUD.

## Current limitations
This is not yet a verified APK or finished playable build. The current input adapter uses Unity's legacy Input API and keyboard/mouse only. The current runtime bootstrap uses temporary primitive geometry for the player and resource nodes.

Touch controls, authored production scenes/prefabs, production materials, inventory UI, bag-specific storage, complete item catalogues, chunk edit persistence, full survival/crafting/combat/ecology/NPC systems, content mods, and multiplayer are not implemented in this slice. They remain in the full feature scope register.
