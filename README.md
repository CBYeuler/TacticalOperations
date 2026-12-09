# TacticalOperations

A Unity real-time tactics prototype focused on selecting individual units, issuing movement orders, and navigating a battlefield through a tactical camera. The project uses modular C# components, Unity's Input System, Universal Render Pipeline (URP), and Cinemachine.

**Status:** early prototype. Systems are implemented in source and wired into the saved sample scene. Publication checks cover source, serialized references, metadata, and repository contents; they do not establish successful Unity compilation, runtime behavior, or a working player build.

## Gameplay concept

Command individual soldiers from an elevated tactical perspective. Select a unit, issue a destination on the ground, and inspect the environment using a camera that can either follow the selected unit or move independently. A subtle runtime grid and mouse-cell highlight support spatial awareness.

This is currently a movement and interaction prototype. Combat, squad orders, objectives, and a complete gameplay loop are planned rather than implemented.

## Implemented mechanics

- Raycast-based world-space mouse interaction against a configurable ground layer.
- Individual unit selection and right-click movement commands.
- Event-driven selected-unit visualization.
- Movement-facing rotation and walking/idle animation switching.
- World-to-grid and grid-to-world conversion using cell-center coordinates.
- Runtime corner-marker grid visualization and a mouse-cell outline, independent of editor Gizmos.
- Cinemachine tactical camera with a separate target transform.
- Smooth selected-unit following and transitions between selections.
- Independent camera translation, yaw rotation, smooth distance zoom, and optional middle-drag panning.
- Follow restoration through selection changes or the recenter key.

Animation files for additional actions exist in the project; their presence does not imply implemented combat or reloading mechanics.

## Technical architecture

| Component | Responsibility |
| --- | --- |
| `Unit` | Moves toward an ordered world position, rotates toward travel, and updates the walking animation parameter. |
| `Mouse` | Converts the pointer into a world-space ground hit and updates the world cursor. |
| `UnitActionSystem` | Handles selection and movement commands, stores the selected unit, and raises `OnSelectedUnitChanged`. |
| `UnitSelectedVisual` | Updates the selection mesh in response to the selection event. |
| `GridPosition` | Stores integer X/Z cell coordinates. |
| `GridSystem` | Owns coordinate conversion, dimensions, and bounds validation without rendering responsibilities. |
| `GridSystemComponent` | Provides scene ownership and Inspector configuration for a grid instance. |
| `GridSystemVisual` | Generates grid meshes once, updates appearance, and positions the reusable hover outline. |
| `TacticalCameraController` | Owns camera input, follow/manual state, target smoothing, yaw, and zoom distance. |
| `Testing` | Optional grid-coordinate diagnostic logging. |
| `GridIndicator.shader` | Draws transparent, unlit URP grid indicators with depth testing and depth bias. |

The camera follows a dedicated proxy target rather than changing unit movement code. Manual translation detaches that target from the selected unit; F or a selection event restores following. Cinemachine applies the offset and drives Main Camera through its Brain. The controller removes its event subscription on disable and destruction.

Grid geometry comes from `GridSystem` coordinates. Generated indicators have no colliders, do not block selection, and reuse their meshes during normal updates.

## Unity version and dependencies

Open with **Unity 6000.6.12f1**, recorded in `ProjectSettings/ProjectVersion.txt`. Use this exact editor version for the first import.

| Package | Project version |
| --- | --- |
| Universal Render Pipeline | 17.6.0 |
| Input System | 1.20.1 |
| Cinemachine | 6.6.0, supplied with this Unity editor |
| Unity UI | 2.6.0 |
| Unity AI Assistant | 2.23.0-pre.1 |
| Unity Inference | 2.6.1 |

The project also references Unity Version Control and IDE integration packages. `Packages/manifest.json` records direct dependencies, and `Packages/packages-lock.json` records Unity's resolved dependency graph. Package caches are intentionally excluded from Git. AI tooling is present as an editor dependency; no AI gameplay system is implemented.

The earlier camera setup targeted the Cinemachine 3.x API family. This editor supplies package version 6.6.0 with the `Unity.Cinemachine` API used by the controller; the manifest matches the installed package and lock file.

## Installation and opening the project

1. Install Unity Hub and Unity **6000.6.12f1**, including build support for your intended platform.
2. Clone the repository:

   ```sh
   git clone https://github.com/CBYeuler/TacticalOperations.git
   ```

3. In Unity Hub, choose **Add > Add project from disk** and select the repository root containing `Assets`, `Packages`, and `ProjectSettings`.
4. Open the project with the recorded editor version. Allow Unity to resolve packages and rebuild `Library`; an internet connection is needed for registry packages.
5. Check the Console for compilation, package, and shader errors before entering Play mode.
6. Open `Assets/Scenes/SampleScene.unity`. This is also the enabled scene in Editor Build Settings.
7. Confirm the assigned initial unit, ground collider, grid owner, Main Camera, camera target, and selection system. Then enter Play mode and focus the Game View.

Do not regenerate or discard asset `.meta` files: scene and prefab references depend on their GUIDs. Do not copy another checkout's `Library`, `Temp`, or local editor settings into the project.

See [the camera and grid setup guide](Documentation/TacticalCameraAndGrid.md) for exact Inspector values and a manual testing checklist, and [the publication review](Documentation/PublicationReview.md) for the serialized scene audit.

## Controls

| Input | Action |
| --- | --- |
| Left mouse button | Select an individual unit. |
| Right mouse button | Move the selected unit toward the ground hit. |
| W / A / S / D | Translate the camera along XZ relative to its current horizontal orientation; enter manual mode. |
| Q / E | Rotate the camera around world Y. |
| Mouse wheel | Smoothly change the camera-to-target distance within the configured limits. |
| Middle mouse drag | Pan the camera when enabled; enter manual mode. |
| F | Restore smooth following of the selected unit. |
| Select a unit | Restore following, including when reselecting the same unit. |

Rotation and zoom preserve the current follow/manual state. Movement, rotation, zoom, panning, and smoothing values are exposed in the Inspector. Scroll sensitivity may need adjustment for a trackpad or a different mouse.

## Current limitations

- Unity compilation, Play mode, and player-build testing have not been performed as part of repository preparation. No automated gameplay test suite or CI build is configured.
- Units move directly toward destinations without navigation, pathfinding, avoidance, or obstacle-aware movement.
- The grid is a flat, world-origin-aligned Y=0 grid; indicators do not conform to hills or elevated platforms. Moving the grid owner does not move its coordinates.
- Grid dimensions and geometry are initialized once; changing geometry settings requires restarting Play mode.
- The camera has no collision avoidance, map boundaries, or orthographic zoom implementation.
- Desktop mouse and keyboard input is assumed. UI input blocking, touch controls, and a remapping interface are absent.
- The existing selection code does not apply its serialized unit layer mask. Trigger-based unit selection depends on Physics **Queries Hit Triggers** being enabled.
- `Testing` logs coordinates every frame when enabled. The saved scene also has a separate diagnostic grid owner with the same default dimensions.
- There is no combat, damage, squad management, turn system, persistence, multiplayer, or mission flow.
- Third-party asset rights are separate from access to this repository; see the notices below.

## Planned features

The following are possible development directions, not delivery commitments:

- Navigation and obstacle-aware movement.
- Multi-unit selection, squad commands, and command feedback.
- Combat actions, targeting, health, and tactical encounters.
- Camera boundaries and environmental collision handling.
- Terrain-aware grid visualization and grid-based movement validation.
- Input/UI coordination, accessibility settings, and configurable bindings.
- Repeatable Unity compilation, gameplay tests, and build automation.

## Screenshots and gameplay demonstrations

No screenshots or gameplay recordings are included yet. Add real captures after validating the scene:

| Capture | Suggested content | Status |
| --- | --- | --- |
| Tactical overview | Battlefield, units, and subtle grid indicators. | Pending |
| Selection and movement | Selection ring, movement order, and character animation. | Pending |
| Camera demonstration | Follow transition, manual pan, rotation, zoom, and recenter. | Pending |

Store approved media under `Documentation/Media/` and link it here. Do not present mockups as captured gameplay.

## Asset rights and source licensing

The project contains Synty POLYGON Prototype art, animation FBXs, and a cursor texture. Before publication, the maintainer confirmed explicit permission to publish these raw files in this public repository. That confirmation is recorded in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md); the written permission instrument and original animation/texture provenance were not supplied for inspection.

Public availability does not establish a permissive license for the game code or third-party assets. No blanket open-source license is granted by this README. Obtain the appropriate rights before reusing or redistributing third-party content.

Repository: [CBYeuler/TacticalOperations](https://github.com/CBYeuler/TacticalOperations) · Maintainer: [CBYeuler](https://github.com/CBYeuler)
