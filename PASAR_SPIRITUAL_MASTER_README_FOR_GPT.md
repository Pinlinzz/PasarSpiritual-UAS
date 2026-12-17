# PASAR SPIRITUAL — MASTER README & TECHNICAL GROUND TRUTH (FOR CHATGPT)

**Last Verified:** 8 December 2026  
**Canonical Unity Project:** `PasarSpiritual` (`c:\Users\Vincent\IT Project\GameDev\PasarSpiritual`)  
**Engine & Pipeline:** Unity `6000.6.0f1` (`f7f8ed4d1e24`) · **Built-in Render Pipeline** (`m_CustomRenderPipeline: {fileID: 0}` — **DO NOT** migrate to URP/HDRP)  
**Genre & Inspiration:** Cozy Nusantara Spirit Market Town Builder (inspired by *Oboro no Ichi*)  
**Primary Gameplay Scene:** `Assets/Scenes/GameplayDemo.unity` (Build Index `1`, after `MainMenu.unity` Index `0`)  
**Backups & Staging:**
- `Assets/Scenes/_Backup_GameplayDemo_Flat.unity` (safe flat-terrain backup)
- `Assets/Scenes/_Staging_GameplayDemo_SacredValley.unity` (archived Phase 2 Sacred Valley staging — **paused**, not replacing `GameplayDemo.unity`)
- Git branch: `feat/phase0b-stabilize` · Baseline tag: `baseline-phase0-bdf9bd0` · Automated EditMode Tests: **`37 / 37 PASSED`** (`0` Console errors)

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

### C. NPCs, Visitors & Living World (`Scripts/NPC/`, `Scripts/LivingWorld/`)
- **`VisitorSpawner.cs`**: Spawns random prefabs from `visitorPrefabs` (`6` prefabs assigned) every `6s` up to `maxConcurrent = 6` at `Gate.TryGetSpawnPoint()` when `GameSession.Started && MarketState.IsOpen`.
- **`Visitor.cs`**: State machine (`Idle`, `Walk`, `Dwell`, `Buying`, `Leaving`). Picks a produced item, wanders 2–3 stops or buys up to 2 times, moves `+35%` faster on `Path` tiles, snaps Y via `GroundSampler`, pays `baseReward × upgradeMult × appealMult`, triggers `SpiritSpeechBubbleUI` + `+2` bonus energy on click (10s cooldown).
- **`LivingWorldCreature.cs` & `KoiSwimBehavior.cs` & `LivingWorldManager.cs`**:
  - `Kitsune` (`±0.55m`), `Kodama` (`±0.38m`), `Tanuki` (`±0.32m`), and `Frog` (`±0.12m`, parabolic hop arc) wander/hop safely within `ActiveWorldBounds()` using `GroundSampler.SampleY()`, avoiding buildings/blocked cells. Clicking `Kitsune`/`Kodama` triggers `SpiritSpeechBubbleUI` + `+2` Energy (shared 10s cooldown).
  - `Fauna_KoiFish_OrangeWhite` & `Fauna_KoiFish_Golden` (`±0.22m`) spawn dynamically inside player-placed `Kolam Air` / `Water Canal`, swimming bounded elliptical paths with tail wiggle and despawning cleanly if the pond is removed.
  - `CodexUI.LivingWorldEntries` registers all 6 entries under the `"Roh Nusantara"` tab with discovery-ready metadata for Phase 5.

### D. World, UI & Audio (`Scripts/World/`, `Scripts/UI/`, `Scripts/Audio/`)
- **World:** `Gate.cs`, `LockedAreaFog.cs`, `PasarWorld.cs`, `PropSpawner.cs`, `TerrainProp.cs`.
- **`Gate.cs` & `VisitorSpawner.cs`**: Multi-gate round-robin selection (`Gate.NextGate()`), safe spawn validation (`Gate.TryGetSpawnPoint()` checking `ActiveWorldBounds()`, `Blocked()`, `OverlapSphere` + 4-direction fallback + safe lateral jitter), `GroundSampler.SampleY` height snap on spawn.
- **UI (Programmatic `UIKit`):** `HudUI.cs` (6-tab Build Catalog: `Building`, `Stalls`, `Decor`, `Nature`, `Paths & Water`, `Lights`; persistent `activeTab`; `unlockLevel` gating + `Lv X` badge; card info tags `+X Appeal` / `Produksi` / `Jalan +35%`; top HUD; BGM mini-player; Save button; Expand button), `StallUpgradeCardUI.cs`, `CodexUI.cs`, `SpiritSpeechBubbleUI.cs`, `FloatingText.cs`, `StartPanelUI.cs`, `EndScreenUI.cs`, `MainMenuUI.cs`, `SettingsUI.cs`.
- **Audio:** `AudioManager.cs` with 2 BGM tracks (`Angin_Malam_Pasar.wav`, `Gamelan_Senja.wav`) and 6 SFX (`sfx_place`, `sfx_purchase`, `sfx_sell`, `sfx_spirit_arrive`, `sfx_ui_click`, `sfx_upgrade`).

---

## 4. Complete Asset Inventory

### A. Current `GameplayDemo.unity` Build Catalog (`29` Items — All Have `128×128` Thumbnails in `Assets/Resources/Thumbnails/`)
Indices `0..18` preserved untouched (`unlockLevel = 1`), plus indices `19..28` added in Phase 3 (`d.scale = 1.0`, normalized in FBX `ModelImporter.globalScale`, with `labelEn` English translation metadata):

| # | Label (ID) | English (`labelEn`) | Tab | Cost | Appeal / Info | Unlock Lv | Prefab |
|---:|---|---|---|---:|---|---:|---|
| 0–18 | *(19 Legacy Items Preserved)* | — | Building / Stalls / Decor / Paths & Water / Lights | `3–45` | `Sesaji Bunga`, `Kain Batik`, `Dupa`, Appeal `0–20` | 1 | `Buildable_*` |
| 19 | Rumput Tinggi | Tall Grass | Nature | 3 | `Alam` (0 Appeal) | 1 | `Prop_TallGrass_Clump` |
| 20 | Semak Bunga | Flower Bush | Nature | 6 | `+3 Appeal` | 1 | `Prop_FlowerBush` |
| 21 | Batu Lembah | Valley Rocks | Nature | 6 | `Alam` (0 Appeal) | 1 | `Prop_RockCluster` |
| 22 | Rumpun Bambu | Bamboo Cluster | Nature | 12 | `+6 Appeal` | 2 | `Prop_BambooCluster` |
| 23 | Pohon Lembah | Valley Tree | Nature | 14 | `+6 Appeal` | 2 | `Tree_ValleyCanopy_01` |
| 24 | Bangku Roh | Spirit Bench | Decor | 10 | `+5 Appeal` | 1 | `Bench_Rest_Spirit` |
| 25 | Papan Petunjuk | Valley Signpost | Decor | 12 | `+6 Appeal` | 2 | `Signpost_SacredValley` |
| 26 | Jembatan Kayu Modular | Modular Wooden Bridge | Paths & Water | 22 | `Jalan +35%`, `+5 Appeal` | 2 | `Bridge_Modular_Wood_6m` |
| 27 | Gerbang Suci | Sacred Gate | Building (`gate=true`) | 40 | `Gerbang Pengunjung`, `+15 Appeal` | 3 | `Landmark_SacredEntrance_Gate_v2` |
| 28 | Pendopo Leluhur | Ancestor Pavilion | Building | 50 | `+22 Appeal` | 4 | `Landmark_AncestorPavilion_v2` |

### B. Existing NPC & VFX Prefabs (`Assets/Prefabs/`)
- **NPCs (`9` prefabs):** `NPC_Merchant_Chef`, `NPC_Merchant_Farmer`, `NPC_Merchant_Wizard`, `NPC_Visitor_Builder`, `NPC_Visitor_Magician`, `NPC_Visitor_Maid`, `NPC_Visitor_Ninja`, `NPC_Visitor_Nun`, `NPC_Visitor_Pirate` (plus FBX `Roh_Leluhur.fbx`, `Roh_Pedagang.fbx`).
- **VFX (`4` prefabs):** `VFX_BuildDust`, `VFX_IncenseSmoke`, `VFX_PurchaseSparkle`, `VFX_SpiritAura`.

### C. Ready-to-Reuse Phase 2 Non-Terrain Prefabs (`Assets/Environment/SacredValley/Prefabs/`)
Already Blender-validated, FBX-exported, Built-in RP materialized (`31` materials), collider-equipped, and **scale-normalized** to match `PasarSpiritual`! Ready to be added to `GameplayDemo.unity` / Build Catalog without using the Sacred Valley terrain:
- **Trees & Nature:** `Tree_ValleyCanopy_01` (scale `0.45`), `Prop_BambooCluster` (scale `0.45`), `Prop_FlowerBush` (scale `0.35`), `Prop_TallGrass_Clump` (scale `0.35`), `Prop_RockCluster` (scale `0.45`).
- **Market Props & Landmarks:** `Bench_Rest_Spirit` (scale `0.35`), `Signpost_SacredValley` (scale `0.38`), `Landmark_SacredEntrance_Gate_v2` (scale `0.50`), `Landmark_AncestorPavilion_v2` (scale `0.50`), `Bridge_Modular_Wood_6m` (scale `1.0, 0.48, 0.60`).
- *(Archived / Not used for main scene: `Terrain_SacredValley_Final_120m_v1_1`, `Water_SacredRiver_and_Pond_Continuous_v0_2`, `Path_Stone_Valley_MainRoutes`.)*

### D. Phase 4 Living World Assets (`Assets/LivingWorld/` — Integrated in `GameplayDemo.unity`)
Blender-validated, FBX-exported, `23` Built-in RP materials mapped, scale-normalized (`localScale = (1,1,1)`), trigger-collidered, and wired to `LivingWorldManager` in `GameplayDemo.unity`:
- `Assets/LivingWorld/Prefabs/NPC_Kitsune.prefab` (`1,834` tris, `±0.55m`, `LivingWorldCreature`)
- `Assets/LivingWorld/Prefabs/NPC_Kodama.prefab` (`1,308` tris, `±0.38m`, `LivingWorldCreature`)
- `Assets/LivingWorld/Prefabs/Fauna_KoiFish_OrangeWhite.prefab` (`1,018` tris, `±0.22m`, `KoiSwimBehavior`)
- `Assets/LivingWorld/Prefabs/Fauna_KoiFish_Golden.prefab` (`1,018` tris, `±0.22m`, `KoiSwimBehavior`)
- `Assets/LivingWorld/Prefabs/Fauna_Frog.prefab` (`1,434` tris, `±0.12m`, `LivingWorldCreature` hopper)
- `Assets/LivingWorld/Prefabs/Fauna_Tanuki.prefab` (`2,238` tris, `±0.32m`, `LivingWorldCreature`)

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
