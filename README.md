# Foundations of War

An original 3D real-time strategy game for PC (Steam). It combines a road-and-carrier settlement
economy, castles you build and besiege, and battles between regiments of hundreds of soldiers.

- Engine: **Unity 6.3 LTS** (6000.3.x) with **Entities (ECS) 1.4**, Burst and **URP 17.3**
- Design and tech plan: https://claude.ai/artifact/UsFcLYr6MXa3YNCLa7fyuh
- Current milestone: **M0 Foundation** (project skeleton, RTS camera, test terrain, soldier stress test)

## Open the project

1. Install **Unity Hub** and the **Unity 6.3 LTS** editor (any 6000.3.x patch).
2. Clone this repository (Git LFS is used for art: run `git lfs install` once).
3. In Unity Hub choose **Add > Add project from disk** and pick the cloned folder.
   Unity downloads the packages from `Packages/manifest.json` on first open (a few minutes).
4. On first open the project setup runs by itself: it creates the URP pipeline asset and the
   `Assets/_Project/Scenes/Main.unity` scene. If anything looks pink, run
   **Foundations of War > Run Project Setup** from the menu bar.
5. Press **Play**.

## M0 stress test controls

| Input | Action |
| --- | --- |
| WASD, arrow keys or mouse at screen edge | Pan |
| Mouse wheel | Zoom |
| Q / E or middle mouse drag | Rotate |
| 1 to 5 | Respawn with 1,000 / 2,000 / 5,000 / 10,000 / 20,000 soldiers |

The top-left panel shows the soldier count and frame rate. The M0 gate is
**2,000 soldiers at 60 fps** on a mid-range PC (RTX 3060 class). Judge it from a Windows
**build** (File > Build Profiles > Build), not the editor, which runs slower.

## Layout

```
Assets/_Project/
  Scripts/Runtime/
    GameBootstrap.cs        builds the test scene from code when Play starts
    PerfHud.cs              fps and unit count overlay
    ECS/                    soldier components, Burst movement system, stress-test spawner
    Rendering/              GPU-instanced soldier renderer, material helper
    World/                  height function, procedural terrain mesh, RTS camera
  Scripts/Editor/
    ProjectSetup.cs         one-time URP + scene setup
Packages/manifest.json      engine packages
```

## How it works

Soldiers are ECS entities (`LocalTransform` + `Soldier` + shared `Team`). A Burst `IJobEntity`
moves them in parallel and samples a pure height function so no physics is needed.
`SoldierRenderer` copies their transforms into instance matrices with a Burst job and draws each
team with `Graphics.RenderMeshInstanced` in batches of 1,023. Later milestones replace the
placeholder capsule with soldiers baked to vertex-animation textures, keeping the same cost.

## Originality

All names, art, maps and UI in this project are original. Do not add assets, names or level
layouts from other games.
