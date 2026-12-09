# Tactical camera and grid setup

## Inspected project

- Unity: 6000.6.12f1. Universal Render Pipeline: 17.6.0.
- Input System: 1.20.1. Active Input Handling is already Input System Package (New).
- Cinemachine is installed as version `6.6.0`, supplied with this Unity editor. The manifest and Unity-generated lock file now agree on that version. The controller uses the `Unity.Cinemachine` API family originally targeted as Cinemachine 3.x.
- `GridSystem` rounds X/Z coordinates to cell centers, with world origin (0, 0, 0) and Y=0.
- `Testing` previously constructed a 10 by 10 grid with cell size 2. It now uses a `GridSystemComponent` on the same object, with the same defaults and existing logging behavior.
- `UnitActionSystem` exposes `GetSelectedUnit()` and `OnSelectedUnitChanged`; camera code subscribes directly through a serialized reference.
- The saved `Assets/Scenes/SampleScene.unity` now contains configured gameplay and camera objects, including MouseWorld, UnitActionSystem, selectable unit prefabs, Main Camera with CinemachineBrain, Tactical Camera, Camera Target, GridSystem, and Testing. During publication preparation, GridSystemVisual's missing owner reference was assigned to the GridSystemComponent on its own object. Camera dependencies are assigned, and the Brain uses Late Update for both update methods. The saved scene also retains a separate diagnostic grid owner on Testing.

## Package installation

1. Open with Unity **6000.6.12f1**, leave Play mode, and let package resolution and script import finish. This editor supplies Cinemachine **6.6.0** as a built-in package; registry packages still require downloading.
2. Open **Window > Package Management > Package Manager** and verify Cinemachine resolves to **6.6.0**, matching `Packages/manifest.json` and `Packages/packages-lock.json`. If using another editor version, return to the recorded version before changing package dependencies.
3. Check the Console for compilation and shader errors. Do not install the Cinemachine 2.x API version.

The older registry package 3.1.8 was the initial implementation target. The installed editor's built-in package metadata and generated lock file are the basis for the current 6.6.0 version record.

## Existing gameplay prerequisites

The saved SampleScene now includes gameplay wiring. The following describes the prerequisites when rebuilding the scene or diagnosing an incomplete setup:

1. Save your current scene changes before switching scenes.
2. Use `Assets/prefabs/Unit.prefab` for selectable units. This prefab has `Unit`, its Animator reference, and a BoxCollider on the Units layer. The similarly named `Assets/Materials/Unit.prefab` is an older variant without a root collider. The saved scene's bare character-model root is not a configured selectable unit.
3. Put the ground Plane on the **MousePlane** layer (already defined as layer 6). Keep its collider enabled and non-trigger.
4. Create a `UnitActionSystem` object and add `UnitActionSystem`. Assign **Selected Unit** to one unit and **Unit Layer Mask** to Units. Note: the current selection method ignores that mask; this existing behavior was preserved.
5. If no Mouse component exists, create a `Mouse` object and add `Mouse`. Set **Mouse Plane Layer Mask** to MousePlane. A cursor mesh is optional. Keep exactly one Mouse component and one UnitActionSystem.
6. The existing unit prefab collider is a trigger. Preserve the project's **Physics > Queries Hit Triggers** setting as enabled for the existing selection raycast. Grid hover explicitly ignores triggers.

## Grid scene and Inspector configuration

1. On the object containing `Testing`, add **Grid System Component** explicitly. Adding `Testing` anew also adds this dependency. For old scene instances, a missing component is added at runtime to preserve the old diagnostic behavior; add it in Edit mode so the visual can reference it.
2. If the scene does not use Testing, create an empty `Grid` object and add **Grid System Component** to it. Testing is optional and emits per-frame diagnostic logs; leave it disabled for normal play.
3. Set the owner's **Width = 10**, **Height = 10**, **Cell Size = 2**. Use a single owner for this grid. Dimensions and cell size are initialization settings.
4. Add **Grid System Visual** to the same object or another empty object.
5. Assign **Grid System Component** to the owner above, **World Camera** to Main Camera, and **Grid Material** to `Assets/Materials/GridIndicator.mat`.
6. Set **Ground Layer Mask = MousePlane**. Set **Grid Visible = true**, **Grid Color = white**, **Opacity = 0.18**, **Highlight Color = pale cyan**, **Highlight Opacity = 0.65**, **Line Width = 0.025**, **Corner Length = 0.18**, and **Surface Offset = 0.03** (the defaults).
7. Ensure Main Camera's culling mask includes **Ignore Raycast**, which is where the generated indicators render. Leave their generated objects without colliders.

Colors, opacities, and Grid Visible update live. Color alpha multiplies the separate opacity value. Disabling the component hides both renderers. Geometry settings require restarting Play mode. Object position, rotation and scale do not relocate the grid: the existing GridSystem defines world-space coordinates independently of transforms.

## Camera scene and Inspector configuration

Create these three separate root objects:

```text
Main Camera          Camera + AudioListener + CinemachineBrain + existing URP camera data
Tactical Camera      CinemachineCamera + CinemachineFollow + TacticalCameraController
Camera Target        Transform only, identity rotation and scale
```

1. Keep Main Camera tagged **MainCamera**. Add **Cinemachine Brain**. Set **Update Method = Late Update** and **Blend Update Method = Late Update**. Keep the Camera perspective with its existing field of view, or use 60 degrees for the saved scene.
2. Create an empty `Tactical Camera` object. Add **Tactical Camera Controller**; its required CinemachineCamera and CinemachineFollow components are added automatically.
3. In CinemachineCamera, set **Position Control = Follow** and **Rotation Control = None**. There must be no Rotation Composer, Hard Look At, input axis controller, or other component overriding camera rotation. Set its Lens to **Perspective**, **Field of View = 60**, **Near Clip = 0.3**, **Far Clip = 1000**. Disable other Cinemachine cameras during initial validation, or give this one the highest priority.
4. Create an empty root `Camera Target`. Keep it separate from Main Camera, Tactical Camera and units; do not parent any of these objects to each other.
5. In TacticalCameraController, assign **Unit Action System** to the scene's selection system and **Camera Target** to that empty root.
6. Use these starting values:

| Inspector field | Value / units |
| --- | --- |
| Movement Speed | 12 world units/second |
| Rotation Speed | 90 degrees/second |
| Zoom Speed | 2 world units/wheel notch |
| Minimum / Maximum Zoom Distance | 5 / 30 world units |
| Zoom Distance | 15 world units |
| Movement Smoothing | 0.15 seconds |
| Follow Smoothing | 0.3 seconds |
| Zoom Smoothing | 0.15 seconds |
| Pitch / Yaw | 45 / 45 degrees, or your existing tactical angles |
| Middle Mouse Panning | Enabled |
| Pan Speed | 0.025 world units/pointer pixel |
| Scroll Units Per Notch | 120 for a typical Windows mouse; tune for other devices |

The controller assigns Cinemachine's Tracking/Follow Target to Camera Target at startup, clears LookAt, sets Follow binding to World Space, and sets Follow position damping to zero. Do not tune Cinemachine damping separately: smoothing is owned by the controller's target. The proxy position follows the selected unit; selection changes update that logical destination without swapping Cinemachine targets or snapping between units. Initial selection is placed immediately on startup. Cinemachine applies the camera offset and drives Main Camera through its Brain.

Controls use a dedicated Input System action map created once, enabled/disabled with the component and disposed on destruction. This keeps the existing Player input asset unchanged. No PlayerInput component is required. Event subscription is removed on disable and destruction and restored on enable.

## Design decisions and limitations

- `GridSystemComponent` owns one GridSystem; it has no singleton. GridSystem exposes dimensions and bounds but has no rendering side effects. Existing rounding and conversion behavior is unchanged.
- GridSystemVisual batches all small corner quads into one mesh and creates a second reusable hover outline once. Hover raycasts use the explicitly assigned camera and ground mask, and a miss hides the outline rather than using Mouse's last valid hit. Meshes are released when the visual is destroyed.
- Transparent unlit URP rendering uses no depth writes, retains depth testing for environmental occlusion, and applies depth bias plus a small world-space height offset. No indicators participate in physics. Very thin lines may alias at distant zoom levels; increase Line Width if needed.
- The grid matches the current flat Y=0 gameplay plane. It does not conform to hills, elevated platforms or terrain deformation. Surface Offset handles this scene's coplanar depth conflict; it is not terrain projection. Supporting uneven terrain requires sampling surface height when generating the mesh, with a corresponding decision about multi-level grid coordinates.
- Camera Target receives translation only. Unit heading changes cannot rotate the view. The controller updates after ordinary unit/action Update methods; the visual runs after the Brain's LateUpdate so hover uses the latest camera pose.
- WASD and nonzero middle-drag input detach follow mode. Q/E and zoom keep the current follow state. F or a selection event restores following with a smooth translation. Recenter wins if F and movement arrive in the same frame. A null or destroyed selected unit leaves the rig at its last destination until selection changes.
- Movement is relative to the controller's horizontal view direction and remains in XZ. Zoom is perspective camera-to-target distance, not field of view or orthographic size. No camera collision, map bounds, UI input suppression, touch gestures or remapping UI were added.
- The camera owns its pose: use no other scripts to move Main Camera or the CinemachineCamera. Scene dependencies must exist at initialization; dynamically replacing the UnitActionSystem or Camera Target is not supported.
- The existing Mouse implementation assumes a main camera and mouse device; that pre-existing desktop-only limitation remains. Existing UnitSelectedVisual lifecycle and UnitActionSystem selection behavior were left intact.
- Testing's per-frame Debug.Log allocates as before; disable this diagnostic component when profiling. New runtime update loops do not intentionally allocate managed collections or recreate meshes/materials.
- Package resolution has produced a Unity-generated lock file recording Cinemachine 6.6.0. Publication preparation aligned its manifest declaration with the installed built-in version. No generated lock entries were fabricated.

## Validation status

Source, installed package metadata/API, and saved scene reference inspection only. Unity compilation, shader compilation, Play mode, and build testing have **not** been performed as part of this work. The saved scene's missing grid reference was repaired on disk without saving over live editor state. Check for an external-change prompt in Unity before saving the scene again.

## Manual testing checklist

- [ ] Exit Play mode, let Unity resolve Cinemachine and import assets. Confirm no Console compilation or shader errors.
- [ ] Configure dependencies as above and enter Play mode with an initially selected unit. Camera should start centered on it at the chosen tactical angle.
- [ ] Confirm subtle corner markers appear in Game View with Gizmos disabled. Confirm no pink material or z-fighting at near/far zoom distances.
- [ ] Hover cell centers and boundaries, including negative coordinates and beyond the grid. Highlight should track GridSystem rounding and hide on a ground miss/outside the grid or camera viewport.
- [ ] Change Grid Visible, colors and opacity in Play mode; both renderers should respond. Disable/re-enable GridSystemVisual and check visibility restoration.
- [ ] Select multiple units, including moving units. Camera should transition smoothly and track movement without rotating with their facing.
- [ ] Right-click ground to move the selected unit. Confirm unit selection indicators and the original mouse cursor still function, and visuals never block raycasts.
- [ ] Test W/A/S/D separately and diagonally; diagonal speed should match axial speed. Rotate using Q/E and verify movement follows the new horizontal camera direction.
- [ ] Use WASD or middle-drag while following a moving unit. Camera should detach and stay in manual mode after input stops. Q/E and zoom should not detach by themselves.
- [ ] Press F, select another unit, and reselect the same unit. Each should restore following. Confirm transition remains smooth.
- [ ] Scroll both directions to the minimum/maximum distances; verify smooth movement and preserved pitch/heading. Tune Scroll Units Per Notch for the actual device.
- [ ] Toggle the camera controller off/on, then destroy its object during Play mode and select a unit. Check for missing-reference/event errors.
- [ ] Repeat at different frame rates and with focus lost/restored. Inspect the Profiler for new per-frame managed allocations and Hierarchy for stable visual object count.
- [ ] Stop and restart Play mode repeatedly, including the project's domain-reload configuration. Confirm no duplicate visuals or event callbacks.
