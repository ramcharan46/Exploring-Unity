# Exploring Unity

A top-down 2D Unity combat prototype with movement, dodge rolls, mouse aiming, melee attacks, projectiles, and an echo system.

## Open in Unity

1. Install Unity Hub and Unity Editor **6000.2.1f1**, as pinned in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
2. Clone the repository and add its root folder as a project in Unity Hub.
3. Open the project and allow Unity to import assets and resolve [package dependencies](Packages/manifest.json).
4. Open **SampleScene** from [Assets/Scenes](Assets/Scenes) and enter Play mode.

## Controls

| Action | Input |
| --- | --- |
| Move | Horizontal and vertical movement axes |
| Aim | Mouse pointer |
| Dodge | Space |
| Melee | Left mouse button |
| Fire projectile | Right mouse button |

## Project layout

- [Assets/Scripts](Assets/Scripts) contains player movement, crosshair tracking, combat and echo logic.
- [Assets/Scenes](Assets/Scenes) includes SampleScene, Main Menu and New Scene. SampleScene is the enabled scene in the checked-in build settings.
- [Assets/Weapons](Assets/Weapons), [Assets/Animations](Assets/Animations), [Assets/Audio](Assets/Audio) and [GeneratedAssets](GeneratedAssets) contain gameplay and presentation assets. The project uses URP and the Unity Input System.

## Build

Open **File → Build Profiles**, select an installed platform module, and check the scene list before building. Use the start scene above for an end-to-end playthrough.
