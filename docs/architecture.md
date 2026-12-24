# System Architecture & Technical Design

Game Engine: Unity | Language: C#

## 1. High-Level Overview
This document outlines the core runtime architecture, data pipelines, and performance optimizations built for the project. The codebase prioritizes **decoupled communication**, **data-driven content creation**, and **minimal per-frame CPU/GC overhead**.

---

## 2. Core Architecture & Event Flow

### Global Event Hub (`EventHub.cs`)
Instead of tight coupling via direct singleton references across managers, systems communicate through static C# delegates/events in a POCO C# class.

- **Publishers:** `QuestManager`, `TimeManager`, dialogue narrative control (e.g., `ChoicesSlot`), player controls (e.g., `PickupItem`), and environment events (e.g., mob defeat, trap harvest, crafting, trading).
- **Subscribers:** `QuestManager`, `EnvironmentListener`, and NPC controllers (e.g., `NPCIdentity`).

**Example Flow (NPC Dialogue Change Based Player Progression):**

[QuestManager] ──► Fires GameEvents.TriggerQuestTurnedIn(QuestID)
                              │
                              ├──► NPCIdentity: Checks if it contains a Dialogue matching the QuestID and what state is it(E.g: Accept, Complete)
                                    └── If true, loads stage dialogue via NPCStageHelper

## 3. Data Registry, Lightweight ID Pipeline & Lazy Hydration

Rather than passing heavy asset references across runtime systems or duplicating full `ScriptableObject` definitions inside inventory state, the project combines a **runtime Single Source of Truth (SSoT)** registry with **on-demand hydration**.

### Registry & Validation (`ItemDatabase.cs`)
`ItemDatabase` hydrates a `Dictionary<string, Item>` (`itemCheck`) from an Inspector-assigned `List<Item>` during `Awake()`:

* **Singleton & Registration Guards:** Enforces a single `Instance`, destroys duplicates, and skips `null` entries, empty/null `item.getItemID` values, or duplicate IDs with error/warning logs.
* **SSoT & Strict Existence Gate:** `GetItem(string id)` uses `itemCheck.TryGetValue(...)` so unregistered IDs cannot resolve as live objects.
* **Typed Extraction:** `GetCropData(string id)` resolves the `Item` first and verifies `Item.ItemType.Plantable` before returning `item.getCropData`.
* **Startup Handshake:** Registers readiness with `GameInitializer.Instance.RegisterSystemReady()` and binds to `GameEvents.OnGameInitialized`.

### Lazy Resolution & Lightweight Transfer
* **Compact State at Rest:** `InventoryItem` holds mutable runtime fields (`getItemID`, `getAmount`, `durability`) rather than full `Item` payloads.
* **Deferred Hydration:** Systems pass lightweight `string` IDs or `slotIndex` values across events/interactions and resolve full definitions only when needed (e.g., rendering UI, planting crops, or executing weapon/combat actions).
* **Lookup Trade-Off:** Constant-time $O(1)$ dictionary lookups keep queries fast, while hot combat/action paths should still hold local references rather than re-querying inside tight inner loops.

### Inventory UI Integration (`InventorySlotsUI.cs`)
`InventorySlotsUI` implements Unity's pointer and drag-and-drop interfaces (`IBeginDragHandler`, `IDragHandler`, `IEndDragHandler`, `IDropHandler`, `IPointerClickHandler`, `IPointerEnterHandler`, `IPointerExitHandler`) on top of the registry:

* **On-Demand Visual Sync (`UpdateSlot`):** Pulls `ItemDatabase.Instance.GetItem(item.getItemID)` only when refreshing the slot, updating icons, stack counts, and durability fill/color (`lowDurColor` to `highDurColor` via `Color.Lerp`), or falling back to `ClearSlot()` for invalid/missing IDs.
* **ID- & Index-Driven Interactions:** Dragging, stacking/swapping, right-click `ActionMenu` calls, and `ItemToolTip` lookups operate on `slotIndex` and `item.getItemID` instead of heavy object references.

| Layer / Component | Responsibility | Data Exchanged |
| :--- | :--- | :--- |
| `ItemDatabase` | Validates & indexes `List<Item>` into `itemCheck` (SSoT) | `string` ID $\rightarrow$ `Item` / `CropData` |
| `InventoryItem` | Stores mutable per-slot runtime state | `getItemID`, `getAmount`, `durability` |
| `InventorySlotsUI` | Hydrates visuals & routes drag/click/tooltip events | `slotIndex`, `item.getItemID` |

### Documented Caveats (Post-Freeze Backlog)
* `RegisterSystemReady()` runs in `Awake()` and is also subscribed to `GameEvents.OnGameInitialized` in `OnEnable()`, risking duplicate readiness counts if the event fires post-init.
* `ItemDatabase.Instance` is not cleared on destroy, and `GetCropData()` logs `"Item not Plantable"` on the `null` return path after `GetItem()` has already logged a missing-ID error.
* `OnDisable()` guards `ItemToolTip.Instance`, while `OnBeginDrag()`, `OnPointerClick()`, and `OnPointerEnter()` assume `InventoryManager.Instance`, `ItemToolTip.Instance`, and `ActionMenu.Instance` are already active.
* `ClearSlot()` resets `amountText.text` without toggling `amountText.enabled`.

### Dialogue & Branching Pipeline (`DialogueManager`, `DialogueChoicesManager`, `ChoicesSlot`)
Unlike items and world entities—which enforce strict `string` ID lookups via `ItemDatabase`—narrative content intentionally uses **direct `ScriptableObject` (`Dialouge`) references** rather than a centralized dictionary registry.

* **Why a Separate Pattern (Authoring Ergonomics):** Dialogue trees contain many interconnected branches and lines. Allowing teammates to link `nextDialogue` assets directly in the Unity Inspector removes ID-management overhead, eliminates manual dictionary registration steps, and prevents broken string-key typos during heavy narrative iteration.
* **Runtime Playback:** `DialogueManager` enqueues `DialogueLine` entries, resolves `{Playername}` and `{narrator}` tokens, maps avatar placeholders via `mcAvatars` (`ResolvePortrait`), and toggles portrait, background, and item-display slots.
* **Dynamic Choice Spawning:** `DialogueChoicesManager` rebuilds choice buttons from `choicePrefab` and hydrates each `ChoicesSlot` with `targetID`, `nextDialogue`, and `ChoiceEffect`.
* **Action Dispatch:** `ChoicesSlot.onClick()` executes the selected `ChoiceEffect` (`QuestAccept`, `QuestTurnIn`, `Trade`, `Craft`, `Teleport`, `Submit`, `EndGame`) and either chains directly to `nextDialogue` or closes the conversation.

| Domain | Storage / Lookup Strategy | Rationale |
| :--- | :--- | :--- |
| **Items & World Entities** | Dictionary SSoT (`ItemDatabase`) + `string` IDs | Strict validation, $O(1)$ lookup, compact runtime/save state (`InventoryItem`). |
| **Dialogue & Branching** | Direct `ScriptableObject` (`Dialouge`) references | Faster non-programmer authoring across large, multi-part dialogue trees without maintaining a separate ID registry. |

## 4. Performance & Optimization Systems

### 4.1 Object Pooling, Throttled Streaming & Virtualized State (`ObjectPoolManager`, `WorldStreamManager`, `TreeSpawner`)
Rather than instantiating/destroying foliage on demand or keeping every zone physically active, the world separates **simulation state** from **scene materialization**.

* **Pool Lifecycle & Reuse (`ObjectPoolManager`):** Maintains `Dictionary<string, Queue<GameObject>>` pools under grouped parent transforms, supports optional runtime expansion, invokes `IPoolable` callbacks, and reuses `poolableCache` to avoid temporary list allocations during spawn/recycle calls.
* **Throttled Proximity Streaming (`WorldStreamManager`):** Polls registered `IProximityStreamable` spawners on a `checkInterval` cadence (`0.5s`) using `SpawnerBounds` expanded by `loadMargin * 2f`, toggling stream state only on transitions.
* **Virtual-to-Physical Materialization (`TreeSpawner`):** Stores authoritative state in `virtualTrees` (growth, harvesting capacity loss, scarcity adjustments, and save/load cloning), spawning pooled `HarvestableTree` instances only while in range.

**Trade-offs (Post-Freeze Backlog):** `InitializePool()` runs in `Start()` rather than `Awake()`; duplicate singleton guards omit `return`; `ReturnToPool()` does not restore container parenting; `MaterializeTreesFromPool()` recycles and re-materializes the full set on refresh; `GetRandomTreeConfig()` assumes positive weight sums; `ScarcitySystem()` couples directly to `ProgressionManager.Instance`.

### 4.2 Tiered Culling & Chunk Toggling (`WorldOptimizer.cs`)
Complements proximity streaming by reducing active terrain and decoration rendering cost as distance grows.

* **Terrain Chunk Culling (Tier 1):** Runs an interval-based coroutine (`checkInterval`, default `1s`) evaluating terrain chunk centers against `terrainCullDistance` (`500f`), mutating `terrain.enabled` only on transitions.
* **Layer Distance Culling (Tiers 2–3):** Configures `Camera.main.layerCullDistances` during `Start()` for `SmallDecoration` (`40f`) and `BigDecoration` (`150f`) under a fixed single-camera assumption.
* **Scope Note — Water Culling Omitted:** Water culling was intentionally excluded from this tier after testing revealed conflicts with fish AI behavior, preserving simulation integrity over aggressive rendering cutoffs.

**Trade-offs (Post-Freeze Backlog):** Missing `Camera.main` and `terrain.terrainData` null guards; only two decoration layers are currently mapped in `SetupLayerCulling()`; revisit water culling only alongside decoupled/spatial fish AI state.

### 4.3 GPU Instancing & Distance-Gated Batching (`GPUInstanceTreesManager.cs`)
Reduces draw-call and scene-graph submission overhead for high-detail forest canopies by collapsing child renderers into submesh-keyed matrix batches submitted via `Graphics.DrawMeshInstanced`.

* **Pipeline Context & Benchmark:** First-time Blender assets delivered during a compressed thesis timeline carried high geometric detail that dropped frame rates below 20 FPS upon placement. Runtime instancing raised throughput to ~100 FPS with headroom for denser tree placement.
  * **Test Environment:** Unity Editor Play mode (not a standalone release build) on an Intel Core i5-8400, NVIDIA GeForce GTX 960 4GB, and 16GB RAM.
* **Batch Keying & Component Stripping (`ProcessForestHierarchy`):** Collects child `MeshFilter` / `MeshRenderer` pairs under `forestRoot`, enables `mat.enableInstancing`, keys `TreeMatrixData` by `meshInstanceID_materialInstanceID_submeshIndex`, and destroys the original `MeshRenderer` and `MeshFilter` components.
* **Culled Chunked Submission (`Update`):** Filters matrices against `maxDrawDistance` (`150f`) using camera-to-matrix translation checks, chunks visible sets at `BATCH_SIZE = 1023`, and emits `DrawCommand` entries with shadows disabled (`ShadowCastingMode.Off`, `receiveShadows = false`).

**Trade-offs (Post-Freeze Backlog):** `Update()` allocates `List<Matrix4x4>` and `Matrix4x4[]` buffers per frame; runtime `mat.enableInstancing` mutation assumes compatible shaders; `Destroy()` on render components is one-way; `Vector3.Distance` can be replaced with squared-distance checks; high-poly asset decimation/LODs remain a future art-pipeline fix alongside instancing.