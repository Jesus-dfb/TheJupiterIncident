# The Jupiter Incident

A **2.5D spaceship game built with Unity 6**. Pilot a ship through three levels, avoid obstacles, manage health and ammunition, and reach each landing pad to advance.

The game combines physics-based thrust with shooting and defensive mechanics. Movement takes place on a gameplay plane, while 3D models and a perspective camera give the environments depth.

## Controls

| Input | Action |
| --- | --- |
| Hold **W** | Activate the thruster |
| **A / D** | Rotate the ship |
| Hold **Space** | Stabilize the ship |
| **Left mouse button** | Shoot |
| Hold **Right mouse button** | Activate the projectile shield, available from Level 2 |
| **Esc** | Pause or resume |

Menus use mouse navigation. Floating instructions introduce movement in Level 1 and the shield in Level 2.

## Main mechanics

### Stabilizer

Holding Space stops the ship's movement and suspends gravity. The player can still rotate and shoot, making it easier to aim. Releasing Space restores the previous gravity setting and position constraints.

### Projectile shield

Holding the right mouse button activates a shield that blocks enemy projectiles. Its charge is displayed in the HUD and drains while active. Release the button to recharge after a delay; exhausting the charge requires releasing the button before using it again.

The player cannot shoot while using the shield. It protects against projectiles, while contact hazards and explosive mines remain dangerous. The shield and its HUD are disabled in Level 1.

### Enemy shooting

Enemies fire straight-moving projectiles at configurable intervals. They can use one or two firing points, sharing a cooldown. Projectile direction comes from the firing point, while a separate rotation offset controls the model's appearance.

Bullets use object pooling and deactivate after a collision or when their lifetime expires.

## Other features

- **Three playable levels**, with automatic progression through landing pads.
- **Health and ammunition pickups**.
- **Damage feedback** through blinking and temporary invulnerability.
- **Level restart on player death**.
- **Explosive mines** that can be destroyed by shooting and instantly kill the player on contact.
- **Moving, rotating and scaling obstacles**.
- **Enemy spawn groups in Level 3**, activated as the player advances, with pooled flying enemies that float, chase and return to their spawn area.
- **HUD** showing health, ammunition and shield charge where available.
- **Main menu, level selector and credits** with 3D scenery in the background.
- **Pause menu** displaying a frozen frame of gameplay.
- **Audio settings** for master, music and sound effects volume, available from the main menu and during pause.
- **Separate music tracks** for menus, gameplay and pause.
- **Local progress saving**: Play resumes the last opened level from its beginning. Health, ammunition and the exact ship position are not saved.

## Open the project

### Requirements

- **Unity 6000.6.3f1**, the Editor version recorded in `ProjectSettings/ProjectVersion.txt`.
- **Unity Hub**.
- **Web Build Support** for browser builds, or the appropriate platform support for a desktop build.

### Setup

1. Clone or download this repository.
2. In Unity Hub, select **Add project from disk** and choose the folder containing `Assets`, `Packages` and `ProjectSettings`.
3. Open it with Unity **6000.6.3f1**.
4. Allow Unity to import assets and restore the packages listed in `Packages/manifest.json`.
5. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

The project uses **Universal Render Pipeline (URP)**. Keep the project's render pipeline settings when opening it so its materials render correctly.

## Build the game

1. Open **File → Build Profiles**.
2. Select or add a **Windows** or **Web** profile, then switch to it.
3. Verify that these scenes are enabled, with **MainMenu first**:

   ```text
   MainMenu
   Level1
   Level 2
   LevelSelector
   Level3
   Credits
   ```

4. For a release, disable **Development Build**.
5. Select **Build** or **Build And Run** and choose an output folder outside `Assets`, such as `Builds/Windows` or `Builds/WebGL`.

For a Windows release, distribute the executable together with its generated data folders and libraries.

For a browser release, test through **Build And Run**. To upload it to itch.io, ZIP the generated web build contents with `index.html` at the ZIP root, select **HTML** as the project type, and mark the upload as playable in the browser. A starting configuration is **Gzip** compression with **Decompression Fallback** enabled in the Web Player's Publishing Settings.

## Project structure

```text
Assets/
├── Audio/          Music, sound effects and the Audio Mixer
├── Editor/         Level creation and camera tools
├── EnemyData/      Enemy variant configuration assets
├── Material/       Project materials
├── Prefabs/        Player, projectiles, enemies, pickups and UI
├── Scenes/         Menus, credits and the three levels
└── Scripts/        Gameplay, UI, audio and progression logic
Packages/           Package dependencies
ProjectSettings/    Unity project configuration
```

## Code overview

| Script | Responsibility |
| --- | --- |
| `PlayerMovement` | Thrust, rotation, input and stabilization |
| `PlayerShooting` | Player firing, ammunition and shooting audio |
| `PlayerHealth` | Health, invulnerability and damage blinking |
| `PlayerShield` | Shield activation, charge, recharge and projectile protection |
| `PlayerHUD` | Health, ammunition and shield display |
| `EnemyShooting` | Enemy firing points, timing and projectile launch |
| `BulletController` | Projectile collisions, damage, effects and lifetime |
| `ObjectPool` | Reuse of projectiles and spawned enemies |
| `EnemySpawner` / `FlyingEnemy` | Spawn groups and flying enemy behaviour |
| `EnemyData` / `EnemyHealth` | Enemy statistics and health |
| `LandingRestart` | Progression to the next level after landing |
| `CollisionManager` | Player collision feedback and restart after death |
| `LevelProgress` | Last played level persistence using `PlayerPrefs` |
| `GameAudio` / `AudioSettingsUI` | Music, SFX and saved mixer settings |
| `MainMenu` / `LevelSelector` / `CreditsMenu` / `PauseMenu` | Menu navigation |
| `WorldSpaceHint` | Keeps the floating control instructions facing the camera |

## Technology

- Unity **6.6 / 6000.6.3f1** and C#.
- Universal Render Pipeline **17.6.0**.
- Unity Input System **1.20.0**.
- Cinemachine **6.6.0**.
- Unity UI (uGUI), 3D physics, particle systems and Audio Mixer.
- DOTween for obstacle animation.
- `PlayerPrefs` for local progress and volume settings.

## Credits

| Role | Credit |
| --- | --- |
| Game director | **Jesús de Federico** |
| Sound provider | **FreeSound** |
| Development assistance | **ChatGPT** |

The project also uses third-party models, effects and assets imported from Unity Asset Store packages.
