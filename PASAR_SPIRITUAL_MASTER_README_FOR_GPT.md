# PASAR SPIRITUAL — MASTER README & TECHNICAL GROUND TRUTH (FOR CHATGPT)

**Last Verified:** 8 December 2026  
**Canonical Unity Project:** `PasarSpiritual` (`c:\Users\Vincent\IT Project\GameDev\PasarSpiritual`)  
**Engine & Pipeline:** Unity `6000.6.0f1` (`f7f8ed4d1e24`) · **Built-in Render Pipeline** (`m_CustomRenderPipeline: {fileID: 0}` — **DO NOT** migrate to URP/HDRP)  
**Genre & Inspiration:** Cozy Nusantara Spirit Market Town Builder (inspired by *Oboro no Ichi*)  
**Primary Gameplay Scene:** `Assets/Scenes/GameplayDemo.unity` (Build Index `1`, after `MainMenu.unity` Index `0`)  
**Backups & Staging:**
- `Assets/Scenes/_Backup_GameplayDemo_Flat.unity` (safe flat-terrain backup)
- `Assets/Scenes/_Staging_GameplayDemo_SacredValley.unity` (archived Phase 2 Sacred Valley staging — **paused**, not replacing `GameplayDemo.unity`)
- Git branch: `feat/phase0b-stabilize` · Baseline tag: `baseline-phase0-bdf9bd0` · Automated EditMode Tests: **`27 / 27 PASSED`** (`0` Console errors)

> **CRITICAL RULE FOR FUTURE COLLABORATION:**  
> This document is the **single technical source of truth** for what is ALREADY implemented in `PasarSpiritual`. Do **not** assume a feature is missing if listed as `Implemented` below, and do **not** propose rebuilding the terrain or creating a new gameplay scene — **Roadmap Direction v2** focuses strictly on **non-terrain gameplay mechanics, catalog/placement polish, living world NPCs/fauna, story/quests, economy, atmosphere, and release polish** on the existing `GameplayDemo.unity` scene.

---

## 1. Strategic Direction (Roadmap v2 — Non-Terrain Focus)

1. **Main Terrain Stays in `GameplayDemo.unity`:** We keep the existing flat/custom terrain in `GameplayDemo.unity` and enrich it with non-terrain assets (buildings, bamboo, trees, benches, signposts, landmarks, bridges) from Phase 2 and new catalog additions.
2. **Priority Order:**
   - **Priority 1 — Phase 3: Build Catalog & Placement Polish** (add Phase 2 non-terrain props/trees/bamboo/landmarks into Build Catalog + thumbnails, polish placement/snapping/bounds/move/rotate/upgrade Lv 1–3/drag-to-paint).
   - **Priority 2 — Phase 4: Living World Integration** (Blender → FBX → Unity Prefabs for approved `NPC_Kitsune`, `NPC_Kodama`, `Fauna_KoiFish` OrangeWhite & Golden, `Fauna_Frog`, `Fauna_Tanuki`, with scale normalization, animations, ambient AI, and interactions).
   - **Priority 3 — Phase 5: Guided Story & Quest ("The Last Lantern")** (5-chapter progression, quest tracker UI, dialogue, rewards linked to market gameplay).
   - **Priority 4 — Gameplay & Economy Improvements** (Spiritual Energy, Appeal, production/stock clarity, visitor variety/behaviors, unlock progression).
   - **Priority 5 — Phase 6: Time-of-Day Polish** (enhance existing `TimeOfDayController` with smooth lighting, ambient audio/BGM shifts, lantern emission at night).
   - **Priority 6 — Phase 7: Balancing, Save Schema v2 & Release** (economy tuning, Save Schema v2 migration, regression tests, performance & build prep).

---

## 2. Scale Standard (CRITICAL FOR ANY NEW 3D ASSET)

`PasarSpiritual` uses a **cozy miniature world scale** anchored to `GridManager.tileSize = 2.0m`. Any new Blender/OBJ model **MUST** target these dimensions (or be normalized in Blender before FBX export):

| Asset Category | Reference Existing Prefab | Verified Unity Bounds (`W × H × D` in meters) | Target Scale Rule for New Assets |
|---|---|---|---|
| **Visitor / Spirit NPC** | `NPC_Visitor_Builder`, `NPC_Merchant_Chef` | `0.42 × 0.47 × 0.28` / `0.42 × 0.51 × 0.21` | Humanoid spirits: **`0.45–0.65m` tall** (`Kitsune` ~`0.55m`, `Kodama` ~`0.38m`) |
| **Small Fauna** | *(Phase 4 target)* | — | `Tanuki` ~`0.32m` tall, `Frog` ~`0.12m` tall, `Koi` ~`0.22m` long |
| **Small Prop / Cart** | `Buildable_Cart`, `Buildable_LampuJalan` | `0.84 × 0.59 × 0.51` / `0.21 × 1.23 × 0.70` | Benches ~`0.65m` tall, Signposts ~`1.25m` tall, Flower bushes ~`0.45–0.55m` tall |
| **Market Stall** | `Buildable_Warung_kerajinan` | `1.21 × 1.50 × 1.20` | Stalls: `1.2–1.6m` footprint, `1.5–1.8m` tall |
| **House / Pavilion** | `Buildable_Rumah_Joglo`, `Buildable_Pendopo` | `2.40 × 2.27 × 2.40` / `3.83 × 2.95 × 3.83` | Major buildings: `2.4–4.2m` footprint, `2.3–3.0m` tall |
| **Trees & Bamboo** | *(Phase 2 normalized)* | `2.95 × 3.55 × 2.16` / `2.55 × 3.74 × 2.21` | Canopy trees & bamboo clusters: **`3.2–4.0m` tall** |
| **Bridge / Path** | `Buildable_Wooden_Bridge`, `Buildable_PathBatu` | `2.00 × 0.53 × 1.80` / `0.30 × 0.02 × 0.30` | Bridges: deck width `1.6–1.8m`, rail height `0.5–0.9m` |

---

## 3. Complete Implemented Codebase Architecture (`33` C# Scripts)

All scripts reside under `PasarSpiritual/Assets/Scripts/`:

### A. Core & Gameplay Loop (`Scripts/Core/`)
- **`GridManager.cs`**: Grid system (`gridWidth=10`, `gridHeight=10`, `tileSize=2f`, `maxWidth=20`, `maxHeight=20`, symmetric `Expand(step=2)`, `worldOffset` support, `ActiveWorldBounds()`, `CanPlaceBounds()` with 2cm flush tolerance, `pathGrid` tracking, auto-spawns `LockedAreaFog`).
- **`GridPath.cs`**: Weighted A* pathfinding across grid cells (`0.65f` cost on `Path` tiles vs `1.0f` on grass).
- **`GroundSampler.cs`**: Non-alloc downward raycast helper `SampleY(x, z, fallbackY)` sampling terrain/bridge surfaces while ignoring NPCs, fog, and non-walkable buildings (falls back cleanly to `0f` in flat scenes/tests).
- **`CurrencyManager.cs`**:
  - Currency: **Energi Spiritual** (`startEnergy = 40`, `winEnergy = 100`).
  - **Reputation** (`0–100`, `startReputation = 100`, lose condition if `Reputation <= 0` or `Energy <= 0` with no production building).
  - **Milestones**: Escalating energy targets (`100`, `200`, `350`, `550`, then `Energy + 100`).
  - **Market Level & XP**: `MarketLevel` starts at `1`, `XpToNextLevel = 50 * MarketLevel`, gains XP on every `Earn()`.
- **`MarketState.cs`**: Open/Close market toggle (`IsOpen`), simulation speed toggle (`1×` / `2×`), `TotalAppeal`, and Manhattan-distance Appeal bonus multiplier (`CalculateRewardMultiplier`, `RewardMultiplierForCell`). Missed-sale reputation penalties only apply while market is open.
- **`TimeOfDayController.cs`**: 4-phase dial (`Pagi`, `Siang`, `Senja`, `Malam`) with `NextPhase()`, `ToggleLock()`, sun color/intensity and fog adjustments (designed so `Malam` stays cozy and readable).
- **`SaveManager.cs`**: JSON persistence (`pasar_save.json` in `Application.persistentDataPath`) using **Save Schema v1** (`PasarSaveData`: `version=1`, `gridWidth`, `gridHeight`, `energy`, `reputation`, `milestone`, `served`, `marketLevel`, `marketXp`, `buildings[]` with `buildingId`, `cellX`, `cellY`, `posX`, `posZ`, `hasWorldPos`, `yaw`, `level`).
- **`GameSession.cs` & `GameFlow.cs`**: Session start gate (`Started` flag) and scene transitions (`MainMenu` ↔ `GameplayDemo`).
- **`CameraController.cs`**: WASD pan, scroll zoom, middle-drag orbit, Q/E rotate, R/F tilt, Home reset.
- **`TweenJuice.cs` & `DiagProbe.cs`**: Pop-in animation juice on placement and runtime diagnostics.

### B. Buildings & Production (`Scripts/Buildings/`)
- **`Building.cs`**: Base component (`buildingId`, `cost`, `sizeX`, `sizeY`, `placed`, `isWalkablePath`, `appealBonus`, `appealRadius`).
- **`BuildingPlacer.cs`**:
  - Holds `Def[] catalog` (`19` items currently).
  - Fluid `0.25m` micro-snap placement, `90°` rotation (`T`), right-click sell (`40%` refund), left-click pick-up / move (`BeginMove`), cleaning mode (`Bersihkan`, cost `5`), and Drag-to-Paint (`0.75m` spacing) for Path/Canal/Kolam/Bridge.
  - `GroundSampler.SampleY` integration for placement, moving, and `SpawnSaved()`.
  - Default Appeal values hardcoded in `DefaultAppealFor`: `Pendopo Agung (+20)`, `Pendopo / Menara (+15)`, `Gazebo / Kolam (+12)`, `Lampu / Lampion / Lantern / Sumur (+8)`.
- **`ProductionBuilding.cs`**:
  - Supports 3 `ItemType` values: `Sesaji`, `Batik`, `Dupa`.
  - Auto-produces stock up to `maxStack = 2` (`productionTime = 9f`), toggles `stockVisuals[]`.
  - **Upgrade Lv 1 → Lv 3**: `UpgradeCost = Max(10, cost * level)`, `RewardMultiplier = 1 + (level-1)*0.25` (`1.0×`, `1.25×`, `1.50×`), `EffectiveProductionTime` speeds up by `15%` per level (min `0.7×`).

### C. NPCs & Visitors (`Scripts/NPC/`)
- **`VisitorSpawner.cs`**: Spawns random prefabs from `visitorPrefabs` (`6` prefabs assigned) every `6s` up to `maxConcurrent = 6` at `Gate.SpawnPoint()` when `GameSession.Started && MarketState.IsOpen`.
- **`Visitor.cs`**: State machine (`Idle`, `Walk`, `Dwell`, `Buying`, `Leaving`). Picks a produced item, wanders 2–3 stops or buys up to 2 times, moves `+35%` faster on `Path` tiles, snaps Y via `GroundSampler`, pays `baseReward × upgradeMult × appealMult`, triggers `SpiritSpeechBubbleUI` + `+2` bonus energy on click (10s cooldown).

### D. World, UI & Audio (`Scripts/World/`, `Scripts/UI/`, `Scripts/Audio/`)
- **World:** `Gate.cs`, `LockedAreaFog.cs`, `PasarWorld.cs`, `PropSpawner.cs`, `TerrainProp.cs`.
- **UI (Programmatic `UIKit`):** `HudUI.cs` (5-tab Build Catalog: `Building`, `Stalls`, `Decor`, `Paths & Water`, `Lights`; top HUD; BGM mini-player; Save button; Expand button), `StallUpgradeCardUI.cs` (click stall to view stock, upgrade Lv 1–3, or Move, with gold selection wireframe), `CodexUI.cs` (3-tab guide modal: `Bangunan`, `Roh Nusantara`, `Tips`), `SpiritSpeechBubbleUI.cs`, `FloatingText.cs`, `StartPanelUI.cs`, `EndScreenUI.cs`, `MainMenuUI.cs`, `SettingsUI.cs`.
- **Audio:** `AudioManager.cs` with 2 BGM tracks (`Angin_Malam_Pasar.wav`, `Gamelan_Senja.wav`) and 6 SFX (`sfx_place`, `sfx_purchase`, `sfx_sell`, `sfx_spirit_arrive`, `sfx_ui_click`, `sfx_upgrade`).

---

## 4. Complete Asset Inventory

### A. Current `GameplayDemo.unity` Build Catalog (`19` Items — All Have Thumbnails in `Assets/Resources/Thumbnails/`)
| # | Label | Kind | Cost | Production / Item | Reward | Unlock Lv | Prefab |
|---:|---|---|---:|---|---|---:|---|
| 0 | Warung kerajinan | Essential | 25 | Yes (`Kain Batik`) | 6–11 | 1 | `Buildable_Warung_kerajinan` |
| 1 | Pendopo | Dekoratif | 35 | No (+15 Appeal) | 3–7 | 1 | `Buildable_Pendopo` |
| 2 | Monumen Teleport Pengunjung | Essential | 35 | Gate (`true`) | 3–7 | 1 | `Buildable_Monumen_Teleport_Pengunjung` |
| 3 | Gazebo | Dekoratif | 25 | No (+12 Appeal) | 3–7 | 1 | `Buildable_Gazebo` |
| 4 | Hut | Dekoratif | 25 | No | 3–7 | 1 | `Buildable_Hut` |
| 5 | Stand Sesaji | Essential | 15 | Yes (`Sesaji Bunga`) | 3–7 | 1 | `Buildable_Stand_Sesaji` |
| 6 | Cart | Dekoratif | 10 | No | 3–7 | 1 | `Buildable_Cart` |
| 7 | Sumur | Dekoratif | 10 | No (+8 Appeal) | 3–7 | 1 | `Buildable_Sumur` |
| 8 | Lampu Jalan | Dekoratif | 8 | No (+8 Appeal) | 3–7 | 1 | `Buildable_LampuJalan` |
| 9 | Warung Dupa | Essential | 20 | Yes (`Dupa`) | 4–8 | 1 | `Buildable_WarungDupa` |
| 10 | Path Batu | Jalan | 3 | Walkable (+35% speed) | 0 | 1 | `Buildable_PathBatu` |
| 11 | Lampion Gantung | Dekoratif | 12 | No (+8 Appeal) | 0 | 1 | `Buildable_LampionGantung` |
| 12 | Kolam Air | Dekoratif | 18 | No (+12 Appeal) | 0 | 1 | `Buildable_KolamAir` |
| 13 | Menara Kentongan | Dekoratif | 30 | No (+15 Appeal) | 3–7 | 1 | `Buildable_Menara_Kentongan` |
| 14 | Rumah Joglo | Dekoratif | 35 | No | 3–7 | 1 | `Buildable_Rumah_Joglo` |
| 15 | Pendopo Agung | Dekoratif | 45 | No (+20 Appeal) | 3–7 | 1 | `Buildable_Pendopo_Agung` |
| 16 | Wooden Bridge | Dekoratif | 20 | Walkable | 3–7 | 1 | `Buildable_Wooden_Bridge` |
| 17 | Water Canal | Dekoratif | 5 | Paintable | 3–7 | 1 | `Buildable_Water_Canal` |
| 18 | Floating Lantern | Dekoratif | 12 | No (+8 Appeal) | 3–7 | 1 | `Buildable_Floating_Lantern` |

*(Note: All 19 items currently have `unlockLevel = 1` — level-gated unlocking is wired in `Def` but not yet configured/enforced in `HudUI`!)*

### B. Existing NPC & VFX Prefabs (`Assets/Prefabs/`)
- **NPCs (`9` prefabs):** `NPC_Merchant_Chef`, `NPC_Merchant_Farmer`, `NPC_Merchant_Wizard`, `NPC_Visitor_Builder`, `NPC_Visitor_Magician`, `NPC_Visitor_Maid`, `NPC_Visitor_Ninja`, `NPC_Visitor_Nun`, `NPC_Visitor_Pirate` (plus FBX `Roh_Leluhur.fbx`, `Roh_Pedagang.fbx`).
- **VFX (`4` prefabs):** `VFX_BuildDust`, `VFX_IncenseSmoke`, `VFX_PurchaseSparkle`, `VFX_SpiritAura`.

### C. Ready-to-Reuse Phase 2 Non-Terrain Prefabs (`Assets/Environment/SacredValley/Prefabs/`)
Already Blender-validated, FBX-exported, Built-in RP materialized (`31` materials), collider-equipped, and **scale-normalized** to match `PasarSpiritual`! Ready to be added to `GameplayDemo.unity` / Build Catalog without using the Sacred Valley terrain:
- **Trees & Nature:** `Tree_ValleyCanopy_01` (scale `0.45`), `Prop_BambooCluster` (scale `0.45`), `Prop_FlowerBush` (scale `0.35`), `Prop_TallGrass_Clump` (scale `0.35`), `Prop_RockCluster` (scale `0.45`).
- **Market Props & Landmarks:** `Bench_Rest_Spirit` (scale `0.35`), `Signpost_SacredValley` (scale `0.38`), `Landmark_SacredEntrance_Gate_v2` (scale `0.50`), `Landmark_AncestorPavilion_v2` (scale `0.50`), `Bridge_Modular_Wood_6m` (scale `1.0, 0.48, 0.60`).
- *(Archived / Not used for main scene: `Terrain_SacredValley_Final_120m_v1_1`, `Water_SacredRiver_and_Pond_Continuous_v0_2`, `Path_Stone_Valley_MainRoutes`.)*

### D. Phase 4 Approved Living World Source Pack (Pending Blender → FBX → Unity Integration)
Located at `C:\Users\Vincent\Downloads\brainstorming chatgpt\Pasar_Spiritual_Phase4_Living_World_Asset_Pack_v0.1\Models_OBJ\`:
- `NPC_Kitsune.obj/.mtl` (`1,834` tris, raw height `1.5m` → normalize to `~0.55m`)
- `NPC_Kodama.obj/.mtl` (`1,308` tris, raw height `0.962m` → normalize to `~0.38m`)
- `Fauna_KoiFish_OrangeWhite.obj/.mtl` & `Fauna_KoiFish_Golden.obj/.mtl` (`1,018` tris each, raw length `0.45m` → normalize to `~0.22m`)
- `Fauna_Frog.obj/.mtl` (`1,434` tris, raw height `0.25m` → normalize to `~0.12m`)
- `Fauna_Tanuki.obj/.mtl` (`2,238` tris, raw height `0.75m` → normalize to `~0.32m`)

---

## 5. Known Gaps & Next Feature Targets (Summary for GPT Consultation)

1. **Build Catalog & Placement (Phase 3):**
   - `unlockLevel` exists in `BuildingPlacer.Def` (`all = 1`) but `HudUI` does not yet display locked state or gate selection by `MarketLevel`.
   - `10` normalized Phase 2 props/trees/bamboo/landmarks are not yet registered in `BuildingPlacer.catalog` and need catalog thumbnails in `Assets/Resources/Thumbnails/`.
   - `HudUI` currently has 5 tabs (`Building`, `Stalls`, `Decor`, `Paths & Water`, `Lights`) — adding a `Nature` tab (or mapping trees/bamboo/flowers/rocks cleanly into `Decor`) + showing cost/appeal/production stats on catalog cards will greatly improve UX.
   - `StallUpgradeCardUI` only triggers on `ProductionBuilding`; decorative buildings can't be inspected for Appeal bonus/radius yet.
2. **Living World (Phase 4):**
   - Phase 4 OBJ/MTL pack (`Kitsune`, `Kodama`, `Koi` x2, `Frog`, `Tanuki`) is NOT yet exported to FBX or prefabbed, has no animations/behaviors, and is not yet placed/spawned in `GameplayDemo.unity`.
   - Existing `NPC_Merchant_*` prefabs exist in `Assets/Prefabs/` but aren't automatically assigned to stalls.
3. **Story & Quest ("The Last Lantern" — Phase 5):**
   - **Not Implemented:** No `QuestManager`, no 5-chapter progression data, no quest tracker HUD, no NPC story dialogue modal (only random one-liners in `SpiritSpeechBubbleUI` and static tips in `CodexUI`).
4. **Gameplay & Economy (Priority 4):**
   - Only 3 items (`Sesaji Bunga`, `Kain Batik`, `Dupa`) and 3 production stalls exist.
   - `Appeal` bonus affects transaction rewards, but player has no clear visual indicator of Appeal radius or Total Appeal breakdown on HUD.
   - `MarketLevel` increments silently without unlock notifications or visible perks.
5. **Time-of-Day & Atmosphere (Phase 6):**
   - `TimeOfDayController` is `Partially Implemented` (4 phases + lock + sun/fog colors), but lacks smooth transitions, time-linked lantern glow/point lights at `Senja`/`Malam`, and ambient audio shifts.
6. **Save Schema v2 & Release (Phase 7):**
   - `SaveManager` (Schema v1) does not save story/quest state, time-of-day phase/lock, unlocked catalog state, or world fauna/NPC states.
