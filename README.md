# 3D Unity Thesis Project — Systems & Optimization Overview

A 3D Unity educational/simulation project engineered with a focus on decoupled event routing, strict ID-backed data validation, and frame-budgeted world/rendering pipelines.

> **Status:** Codebase is frozen for thesis defense/submission. Known architectural trade-offs and refactors are tracked below under **Post-Freeze Backlog** rather than modified in-place.

## Architecture at a Glance
* **Event Communication:** POCO-based `EventHub` for decoupled cross-system signaling.
* **Data Registry (SSoT):** `ItemDatabase` validates an Inspector `List<Item>` in `Awake()` into a `Dictionary<string, Item>` (`itemCheck`) for $O(1)$ lookup and strict existence gating; runtime/save state transfers compact IDs and slot indices rather than full asset payloads.
* **Lazy Hydration & UI:** `InventoryItem` keeps mutable runtime state (`getItemID`, `getAmount`, `durability`); `InventorySlotsUI` hydrates visuals on demand via `ItemDatabase.Instance.GetItem(...)`.
* **Dialogue & Branching (Scoped Ergonomics):** `DialogueManager`, `DialogueChoicesManager`, and `ChoicesSlot` intentionally use direct `ScriptableObject` (`Dialouge`) references instead of a dictionary ID registry so teammates can iterate on multi-branch narratives quickly.

## Performance & Optimization Pillars
1. **Pooling, Streaming & Virtualization (`ObjectPoolManager`, `WorldStreamManager`, `TreeSpawner`):** Pre-warms pooled prefabs with `IPoolable` hooks and cached lists, throttles proximity checks (`0.5s` default), and keeps authoritative ecology/growth state in `virtualTrees` until materialized. (Scarcity scaling was added as a late, scope-constrained revision.)
2. **Tiered Culling (`WorldOptimizer`):** Combines interval-based `Terrain` chunk toggling (`500f` default) with `Camera.main.layerCullDistances` for decoration layers under a fixed single-camera setup. Water culling was deliberately omitted to avoid breaking fish AI behavior.
3. **GPU Instancing (`GPUInstanceTreesManager`):** Improvised during thesis integration after first-pass Blender trees—created under a tight learning curve—pulled performance under 20 FPS. Flattens `forestRoot` renderers into submesh-keyed matrix batches, strips redundant `MeshFilter`/`MeshRenderer` components, gates by `maxDrawDistance` (`150f`), and submits `Graphics.DrawMeshInstanced` batches capped at `1023`. Reached ~100 FPS in **Unity Editor Play mode** (i5-8400, GTX 960 4GB, 16GB RAM) with room for additional trees.

## Documentation
* Detailed system contracts, diagrams, and trade-offs: `docs/architecture.md`

## Post-Freeze Backlog
* **Initialization & Lifecycle Safety:** Guard singletons against post-`Destroy` execution, clear static references on teardown, avoid double readiness registration in `ItemDatabase`, and guard `Camera.main` / `terrainData` / `ProgressionManager` accesses.
* **Decoupling:** Route direct singleton calls in `ChoicesSlot` choice effects through `EventHub` where appropriate.
* **Allocation, Art & Simulation Polish:** Reuse scratch buffers in `GPUInstanceTreesManager.Update()`, restore pool parent transforms on return, replace full `virtualTrees` wipes during scarcity updates with incremental state deltas, evaluate squared-distance checks if scale grows, and pair instancing with mesh decimation/LODs post-defense.

## Team & Responsibilities
- **Garrate, Aey** — Sole Programmer & Core Backend Developer
- **Calaguas, John Bernard** — 3D Assets / Environment / Content Creation / Animation
- **Barce, Joseph Isaac** — Narrative / Dialogue / Research / 3D Assets / Documentation / Animation
- **Sumang, Oleander Jerry Eris** — UI/UX / 2D Assets / Creative Direction / Narrative / Documentation
