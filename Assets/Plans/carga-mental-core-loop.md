# Project Overview

- **Game Title:** Carga Mental (Projeto 1)
- **High-Level Concept:** A reflective arcade-sorting game. Text-based "mental load" items (negative thoughts, late tasks, pressure, self-care) fall down the screen Tetris-style; the player drags each one into one of four footer "backpacks" (Resolver, Pausar, Compartilhar, Ignorar). Points reflect the weight the player managed, and their sorting patterns will later reveal one of four reflective profiles.
- **Players:** Single player.
- **Inspiration / Reference Games:** Tetris (falling cadence, rising difficulty), sorting/triage games; reflective/serious-game framing.
- **Tone / Art Direction:** Light, calm, non-judgemental. This milestone uses **no sprites** — colored uGUI panels + TextMeshPro labels only. Palette-by-code so art can be swapped later.
- **Target Platform:** StandaloneWindows64 (per project settings). Input designed so a future mobile/touch port is trivial (uGUI drag works with both mouse and touch).
- **Screen Orientation / Resolution:** Portrait, reference resolution **1080x1920** (falling items + footer backpacks read best in portrait). CanvasScaler set to Scale-With-Screen-Size so this is adjustable. *(Flag: if you prefer landscape for Windows, this is a one-value change — call it out on review.)*
- **Render Pipeline:** URP (2D). UI is Screen-Space Overlay, so pipeline is not a factor for this milestone.

# Game Mechanics

## Core Gameplay Loop
1. Player sees a Start screen with a **"Jogar"** button.
2. On start: items begin spawning at random horizontal positions at the top and fall downward at a steadily increasing speed over a **60-second** round.
3. The player **drags** each falling item into one of four backpacks at the bottom: **Resolver, Pausar, Compartilhar, Ignorar**.
4. **No wrong answers** — every valid drop awards points equal to the item's *weight* (the "carga" managed). Which backpack was chosen is recorded into a distribution tally (foundation for the future 4-profile feedback).
5. If an item reaches the bottom without being sorted, it is **auto-counted as "Ignorar"** (fed into the tally) and removed.
6. When the 60s timer expires, spawning stops, remaining items clear, and the round ends. *(This milestone ends by returning to the Start screen showing the final score; the reflective profile/end screen is a deliberately deferred follow-up.)*

## Difficulty Curve
Both **fall speed** and **spawn frequency** ramp from "start" values to "end" values across the 60s round, driven by an `AnimationCurve` (default ease-in) evaluated on `elapsed / duration`. All values live in a `DifficultySettings` ScriptableObject for tuning without code.

## Controls and Input Methods
- **Drag-and-drop** via uGUI EventSystem (`IBeginDragHandler` / `IDragHandler` / `IEndDragHandler`). Works with mouse now and touch later with zero code changes.
- Requires the EventSystem to use **`InputSystemUIInputModule`** (project uses the new Input System). The plan verifies/creates this.
- Drop resolution: on end-drag, test the item's screen point against each backpack's `RectTransform` via `RectTransformUtility.RectangleContainsScreenPoint`. If none, the item is "released" and keeps falling.

# UI

Screen-Space Overlay Canvas, portrait 1080x1920. Wireframe:

```
+-----------------------------------------+
|  Score: 0            Tempo: 60          |  <- HUD bar (top)
|                                         |
|         [ prazo impossível ]            |  <- falling items
|                                         |     (Image panel + TMP text,
|   [ hidratação ]                        |      draggable)
|                                         |
|                    [ culpa por... ]     |
|                                         |
+-----------------------------------------+
| [Resolver][Pausar][Compartilhar][Ignorar]|  <- 4 backpack drop zones (footer)
+-----------------------------------------+

Start overlay (before play):
+-----------------------------------------+
|            CARGA MENTAL                  |
|                                          |
|             [  JOGAR  ]                  |
|         (last score shown here)          |
+-----------------------------------------+
```

- **HUD:** Score (left) + countdown timer (right), TMP text.
- **Falling item:** `Image` (rounded-ish colored panel) with a child TMP text (word-wrapped, auto-size within bounds), sized ~320x120 px.
- **Backpacks:** four equal-width `Image` panels in a `HorizontalLayoutGroup` footer, each with a TMP label; distinct colors for readability. Each highlights on hover-during-drag (optional polish).
- **Start panel:** full-screen overlay with title, Jogar button, and last-score label.

# Key Asset & Context

**Folders to create**
- `Assets/Scripts/CargaMental/` — all C# scripts (with an assembly definition `CargaMental.asmdef` referencing `Unity.TextMeshPro` and `Unity.InputSystem`).
- `Assets/Data/CargaMental/Items/` — `MentalLoadItemData` assets.
- `Assets/Data/CargaMental/` — `ItemDatabase` and `DifficultySettings` assets.
- `Assets/Prefabs/CargaMental/` — the falling-item prefab.

**Scripts (new)**
- `BackpackType.cs` — `enum BackpackType { Resolver, Pausar, Compartilhar, Ignorar }`.
- `MentalLoadItemData.cs` — `[CreateAssetMenu]` ScriptableObject: `string id`, `string displayText`, `int weight` (points/carga), optional `Color tint`.
- `ItemDatabase.cs` — `[CreateAssetMenu]` ScriptableObject: `List<MentalLoadItemData> items`; `MentalLoadItemData GetRandom()` (avoids immediate repeat).
- `DifficultySettings.cs` — `[CreateAssetMenu]` ScriptableObject: `float roundDuration = 60f`, `float startFallSpeed`, `float endFallSpeed`, `float startSpawnInterval`, `float endSpawnInterval`, `AnimationCurve rampCurve`.
- `FallingItem.cs` — MonoBehaviour on the item prefab. Holds `MentalLoadItemData Data`; `Init(data, fallSpeed)`; falls via `anchoredPosition.y -= speed * dt` each frame while active; implements drag handlers; raises `event Action<FallingItem, PointerEventData> OnReleased`. Exposes `RectTransform` for drop tests. Pauses falling while being dragged.
- `Backpack.cs` — MonoBehaviour on each footer zone. `BackpackType Type`; `bool Contains(Vector2 screenPoint, Camera cam)`; optional highlight methods.
- `ItemSpawner.cs` — spawns `FallingItem` prefabs at random X at the top of the play area; interval and speed queried from `DifficultySettings` via a normalized time (0..1) provided by `GameManager`; supports simple object pooling; wires each item's `OnReleased` to the drop resolver.
- `GameManager.cs` — game state machine (`Idle / Playing / Ended`); owns the 60s timer, current normalized difficulty, score, and a `Dictionary<BackpackType,int>` distribution tally; `StartGame()` / `EndGame()`; resolves drops (score + tally) and handles bottom-fall auto-`Ignorar`; drives `HudView` and shows/hides Start/Game panels.
- `HudView.cs` — updates score + timer TMP labels (subscribes to GameManager or is pushed values).

**Scene wiring (SampleScene.unity)**
- Canvas (Overlay, CanvasScaler = Scale-With-Screen-Size, 1080x1920, match 0.5) + EventSystem (`InputSystemUIInputModule`).
- `StartPanel`, `GamePanel` (PlayArea + HUD + BackpacksContainer with 4 Backpacks), item prefab reference on `ItemSpawner`.
- `GameManager` GameObject holding GameManager + ItemSpawner (or split), referencing the ScriptableObject assets.

**Key API notes**
- `RectTransformUtility.RectangleContainsScreenPoint(rect, screenPoint, camera)` — for Overlay canvas, `camera` is `null`.
- Drag while parented under the play area: reparent the dragged item to the Canvas root during drag so it renders above backpacks, then it's removed on successful drop.

# Implementation Steps

### Step 1 — Data layer (ScriptableObjects)
- **Description:** Create `BackpackType.cs`, `MentalLoadItemData.cs`, `ItemDatabase.cs`, `DifficultySettings.cs`, plus the `CargaMental.asmdef`. Author 15–20 `MentalLoadItemData` assets from the design list (e.g., "mensagem do chefe às 23h", "culpa por descansar", "hidratação", "sono", "prazo impossível", …) with sensible weights, and one `ItemDatabase` + one `DifficultySettings` asset.
- **Assigned role:** developer
- **Dependencies:** None
- **Parallelizable:** Yes (independent of scene work)

### Step 2 — Falling item prefab + drag behavior
- **Description:** Create the item prefab (Image + child TMP) and implement `FallingItem.cs` (init, fall, drag handlers, release event, reparent-to-canvas-during-drag). Verify data binding and drag visuals in isolation.
- **Assigned role:** developer
- **Dependencies:** Step 1 (`MentalLoadItemData`)
- **Parallelizable:** No

### Step 3 — Backpacks + drop resolution
- **Description:** Implement `Backpack.cs` and the drop-hit test. Build the footer `BackpacksContainer` with 4 backpacks in the scene.
- **Assigned role:** developer
- **Dependencies:** Step 2 (needs `FallingItem` rect for hit tests)
- **Parallelizable:** No

### Step 4 — Spawner + difficulty curve
- **Description:** Implement `ItemSpawner.cs`: pooled spawning at random X, interval/speed from `DifficultySettings` via normalized time, wiring item release events to the resolver.
- **Assigned role:** developer
- **Dependencies:** Steps 1–2
- **Parallelizable:** No

### Step 5 — GameManager, timer, scoring, state
- **Description:** Implement `GameManager.cs` (state machine, 60s timer, score, distribution tally, bottom-fall → Ignorar, start/end flow) and `HudView.cs`. Wire Start "Jogar" button → `StartGame()`, and `EndGame()` → back to Start panel showing final score.
- **Assigned role:** developer
- **Dependencies:** Steps 2, 3, 4
- **Parallelizable:** No

### Step 6 — Scene assembly & input module
- **Description:** Build the full Canvas hierarchy in SampleScene, ensure EventSystem uses `InputSystemUIInputModule`, assign all ScriptableObject/prefab references, and connect GameManager ↔ Spawner ↔ HUD ↔ Backpacks.
- **Assigned role:** developer
- **Dependencies:** Steps 1–5
- **Parallelizable:** No

# Verification & Testing

**Compilation**
- Console has zero errors/warnings after each step; asmdef resolves TMP + Input System references.

**Manual play-mode checks**
1. Start screen shows; clicking **Jogar** hides it and begins spawning.
2. Items spawn at varied X positions and fall smoothly downward.
3. Dragging an item lifts it above the backpacks; dropping on a backpack removes it and **increments score by the item's weight**.
4. Dropping in empty space releases the item and it keeps falling.
5. An item that reaches the bottom untouched is removed and **tallied as Ignorar** (log/inspect the distribution dictionary).
6. Over 60s, fall speed and spawn rate visibly **increase**; at 0s spawning stops, field clears, and it returns to Start showing the final score.
7. Distribution tally reflects choices (verify via a temporary debug log — this is the hook for the future profile screen).

**Edge cases**
- Dropping an item exactly on a boundary between two backpacks resolves to exactly one.
- Rapidly dragging multiple items does not double-count or leak pooled objects.
- Timer reaching 0 mid-drag ends cleanly without exceptions.

**Deferred (not in this milestone)**
- 4-profile calculation ("Sobrecarregado / Equilibrado / Procrastinador / Organizado") and the reflective end screen. The `distribution` tally and final score are already produced here so that feature can be layered on without refactoring.
