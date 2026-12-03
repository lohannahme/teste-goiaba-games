# Little Monsters — Getting Started

## Requirements

Developed using Unity 6000.5.9f1 and Universal Render Pipeline. Tested versions and builds are listed in the accompanying release report. LTS compatibility has not been verified yet.

Required Unity Registry packages: Universal RP 17.6.0, Input System 1.20.0, Unity UI 2.5.0 (includes TextMeshPro). Package creation additionally uses 2D Sprite 1.0.0. Use compatible versions if importing into another Unity release. The runtime requires no paid dependency, online service, Workshop login or Addressables installation.

## Import and run

1. Start with a Unity 6 URP 2D project and install the listed packages through Package Manager.
2. Import the complete character `.unitypackage`, including the shared runtime and demos.
3. Run **Tools → Rubys Studio → Configure Demos** in a demo project. This changes the project's render pipeline and input backend and replaces its build scene list with the three demo scenes. Unity may require restarting after an input backend change.
4. Open `Monster Atelier/Demo/Shared/Demo Menu.unity` and press Play.

Each pack is independently usable. Importing additional packs adds their characters and projectiles to both demos automatically. Shared files deliberately have identical paths and GUIDs. Keep shared files from one coordinated release version when updating several packs.

To remove a pack, stop Play mode and remove only its folder under `Little Monsters`. The next launch rebuilds the roster from remaining manifests. Do not remove common files while another installed pack still uses them.

## Using the assets in your own game

Character prefabs include a SpriteRenderer and Animator. Animator states are named `idle`, `happy`, `cry`, `walk`, `attack`, `jump`, `hit`, `death`; Idle is the default. Call `Animator.Play("attack")`, for example. Death is non-looping and holds its final pose. Controller transitions and game behavior are intentionally controlled by your game.

Each character also has a `CharacterDefinition` with exact sequenced sprite frames, FPS and loop flags. Character atlas slicing uses the supplied JSON cell dimensions and pivot. Uniform scale is 160 pixels per world unit. Empty atlas cells are excluded.

Character atlases retain full source resolution. Desktop and desktop WebGL platform overrides use high-quality Crunch/DXT5 to reduce build size and runtime memory. Original PNG files are unchanged; disable these platform overrides in the Texture Inspector if your own project needs uncompressed GPU textures. Mobile WebGL is outside the tested target.

Projectiles include the original 256×256 transparent individual PNGs, a ten-projectile pack atlas, sliced sprites, visual prefabs and `ProjectileDefinition` assets. They face right with a center pivot and rotate around that pivot. Flight and hit behavior in Mini Survivor is implemented in `SurvivorGame`; projectile prefabs themselves are reusable visual prefabs, without a forced physics or damage framework. No animated impact frames are supplied.

## Extending the catalog

Create a `CharacterPackManifest` under any folder named `Resources/RubysGameStudio/Packs`. Use unique stable IDs. Its entries contain small portraits and Resources paths to definitions and projectile definitions. Store full definitions below a Resources directory at the corresponding paths. Example path: `RubysGameStudio/Data/skeleton/Character` (no file extension).

`MonsterCatalog` reads all manifests in builds, deduplicates by character ID, and loads full definitions only when requested. Entries must supply all eight animation names, a portrait and a standard projectile. Keep new pack content self-contained and avoid referencing another pack's files.

The demo `SurvivorBalanceConfig` and eleven `UpgradeDefinition` assets are editable in the Inspector. Runtime gameplay code is isolated from UnityEditor. Definition types are separate from demo scene controllers.

## Content and attribution

Original character and projectile artwork, and new arena/UI/XP artwork, were generated with AI assistance and prepared for Unity. The included audio is original deterministic synthesis; it does not use third-party recordings or music. Text is live TextMeshPro, not baked into generated images.

Liberation Sans is provided under its included SIL Open Font License. TextMeshPro shader resources retain their Unity package notices. See `Third Party Notices.md` and the font license supplied in the shared demo resources. Product licensing is described by the applicable product listing and distribution terms.
