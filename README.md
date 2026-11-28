# Farm Manager 2027 2D

A 2D port of **Farm Manager 2027**, rebuilt with **Unity 6** and procedurally
generated 2D sprites (no 3D models or Blender needed).

A farm worker plants a tree, the tree grows from a barren sapling into a lush,
fruit-bearing tree, and the worker then harvests the apples and carries them to
an old wooden warehouse — on repeat. The gameplay loop is identical to the
original 3D game, just rendered from a top-down 2D view.

## What's inside

### 2D models
- `Assets/Scripts/ArtFactory.cs` — draws every 2D sprite ("model") at runtime
  using the same stylised colour palette as the original. It generates the
  soil, apple, farm worker, old wooden warehouse, and all nine tree growth
  stages.
- `Tools/generate_sprites.py` — a standalone, dependency-free script that
  exports those same 2D models as PNG files (to `Tools/preview/` by default)
  so you can view them as images. The game prefers a matching PNG under
  `Assets/Resources/Sprites/` if present, and otherwise falls back to the
  procedural art, so it always runs.

### Unity game
- `Assets/Scripts/GameManager.cs` — builds the farm at runtime and drives the
  endless loop (plant → grow → harvest → store → repeat).
- `Assets/Scripts/Tree.cs` — swaps growth-stage sprites and spawns/picks apples.
- `Assets/Scripts/Worker.cs` — procedural walk + planting animation.
- `Assets/Scripts/Warehouse.cs` — counts stored apples and grows a visible pile.
- `Assets/Scripts/CameraController2D.cs` — mouse + keyboard camera movement.
- `Assets/Editor/SceneBuilder2D.cs` — one-click scene generation and a headless
  smoke test (`Farm Manager 2D > Build Scene`, `Verify Sprites`, `Smoke Test`).

## Controls

- **WASD / arrow keys** — pan the view.
- **Right / middle mouse drag** — pan the view.
- **Mouse wheel** — zoom in / out.
- **Q / E** — zoom out / in.

## How to run

1. Open this folder as a project in **Unity Hub** (Unity 6000.6.5f1 or newer).
2. If `Assets/Scenes/Main.unity` is missing, run `Farm Manager 2D > Build Scene`
   from the editor menu.
3. Open `Assets/Scenes/Main.unity` and press **Play**.

The scene runs automatically — no input required.

## Regenerate the 2D model PNGs

```powershell
python Tools/generate_sprites.py Assets/Resources/Sprites
```
