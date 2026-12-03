# PasarSpiritual UAS Completion Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Deliver a polished, bug-free, *Oboro no Ichi*-inspired Unity 6 town-building game (`PasarSpiritual`) for UAS submission, complete with clean `MainMenu → GameplayDemo` Windows build, Gamelan/SFX audio, cozy lantern lighting/VFX, functional decorations, 3-item production & stall upgrades, Nusantara spirits with speech bubbles, stone paths with weighted A*, and JSON save/load.

**Architecture:** Build incrementally on the existing `PasarSpiritual` MonoBehaviour singleton architecture (`GridManager`, `CurrencyManager`, `BuildingPlacer`, `VisitorSpawner`, `HudUI`) while keeping Built-in RP (zero-risk migration avoidance for the UAS timeline; URP deferred to post-UAS). All 3D models flow through a single **Blender (`blender_bridge`) normalization gate** (`1u = 1m`, pivot bottom-center, `scale = 1.0`, `importCameras = 0`) using the 42 existing `.blend` files, Mixamo auto-rigging, and CC0 audio (100% free, zero paid API keys).

**Tech Stack:** Unity `6000.6.0f1` (Built-in RP, C#), `com.coplaydev.unity-mcp` (`unityMCP` + `asset_gen` `blender_bridge`), `com.unity.test-framework` (EditMode/PlayMode NUnit tests), Blender 5.2 + `blender-mcp`, Mixamo, CC0 Gamelan/SFX audio, Figma (`e5YgsEkmDu2IeofJHmoZUM`).

**Spec:** [pasar_spiritual_master_plan.md](file:///C:/Users/Vincent/.gemini/antigravity/brain/6200e2b3-a534-4d21-b05b-322ad22a2a71/pasar_spiritual_master_plan.md)

## Global Constraints

- **Unity Version & Pipeline:** `Unity 6000.6.0f1`, Built-in RP (no URP migration in this UAS plan).
- **100% Free Asset Pipeline:** No paid API keys (`Tripo`/`Meshy`/`fal.ai`). Use existing 42 `.blend` files in `Asset_Blender/` via `blender_bridge`, Mixamo for spirit rigging, and CC0 audio packs.
- **Asset Normalization Standard:** Every exported FBX must be `1u = 1m`, pivot at bottom-center, `Apply All Transforms`, `scale = 1.0` in Unity prefabs, and `importCameras: 0` in `.fbx.meta`.
- **Release Cleanliness:** `Build/PasarSpiritual.exe` must include `MainMenu.unity` (`level0`) and `GameplayDemo.unity` (`level1`), with zero `DiagProbe` logs or dev components active in release builds.
- **Copy & Language:** All player-facing UI text in Indonesian matching existing `PasarSpiritual` tone (`Energi Spiritual`, `Reputasi`, `Pasar Terbuka/Tutup`, `Lanjutkan`).
- **Verification Discipline:** Run `unityMCP` `read_console` (0 errors) and EditMode/PlayMode tests after every task before committing.

## Review Focus

1. **Closing the market mid-transaction:** Toggling `Close Market` while a spirit is walking to or buying from a stall must let that spirit finish or exit cleanly without triggering a `-5 Reputasi` `MissedSale` penalty (pinned in Task 5).
2. **Selling/moving a selected stall:** Selling or moving a stall while its Upgrade Card and golden wireframe are active must close the card cleanly with zero `MissingReferenceException` (pinned in Task 6).
3. **Symmetric grid expansion with existing buildings:** Calling `GridManager.Expand(2)` after buildings are placed must keep every existing building at its exact world position and return its updated valid cell from `GridManager.CellOf(b)` (pinned in Task 8).
4. **Corrupt or missing save file:** Booting `MainMenu` or loading when `pasar_save.json` is missing, empty, or malformed JSON must disable `Lanjutkan` or fall back to a clean new game without exceptions (pinned in Task 9).
5. **Final `.exe` scene order & menu round-trip:** `Build/PasarSpiritual.exe` must boot into `MainMenu.unity` (`level0`), load `GameplayDemo.unity` (`level1`), and return via `GameFlow.ToMenu()` cleanly with zero `DiagProbe` output (pinned in Tasks 1 & 9).

---

## File Structure

### Existing Files Modified
- `PasarSpiritual/Packages/manifest.json` — add `com.unity.test-framework`.
- `PasarSpiritual/ProjectSettings/EditorBuildSettings.asset` — ensure `MainMenu.unity` (0) and `GameplayDemo.unity` (1) are enabled.
- `PasarSpiritual/Assets/Scripts/Core/DiagProbe.cs` — wrap in `#if UNITY_EDITOR`.
- `PasarSpiritual/Assets/Scripts/UI/MainMenuUI.cs` — fix stale `"Roh pedagang: 2"` copy, wire `Lanjutkan` button to `SaveManager.HasSave()`.
- `PasarSpiritual/Assets/Scripts/UI/SettingsUI.cs` — add Master / BGM / SFX volume sliders wired to `AudioManager`.
- `PasarSpiritual/Assets/Scripts/Buildings/Building.cs` — add `buildingId`, `category`, `level`, `appealRadius`, `appealBonus`, `isWalkablePath`.
- `PasarSpiritual/Assets/Scripts/Buildings/ProductionBuilding.cs` — add `itemType` enum (`Sesaji`, `Batik`, `Dupa`), `Stock` getter, `CanUpgrade`, `UpgradeCost`, `Upgrade()`, visual stock hooks.
- `PasarSpiritual/Assets/Scripts/Buildings/BuildingPlacer.cs` — integrate `MarketState`, selection for Upgrade Card, `AudioManager` placement/sell SFX, and dust VFX.
- `PasarSpiritual/Assets/Scripts/Core/GridManager.cs` — add symmetric `Expand(int step = 2)`, `IsPath(int x, int y)`, `GetAllBuildings()`, and `RestoreSize(int w, int h)`.
- `PasarSpiritual/Assets/Scripts/Core/GridPath.cs` — upgrade BFS to weighted A* (stone path cost `0.65f`, normal tile `1.0f`).
- `PasarSpiritual/Assets/Scripts/Core/CurrencyManager.cs` — expose `LoadState(int energy, int reputation, int milestone, int served)` and appeal multiplier hook.
- `PasarSpiritual/Assets/Scripts/NPC/VisitorSpawner.cs` — pause spawns when `MarketState.IsOpen == false`, scale spawn rate by `MarketAppeal`, spawn `Roh_Leluhur` & `Roh_Pedagang`.
- `PasarSpiritual/Assets/Scripts/NPC/Visitor.cs` — add `SpiritArchetype` (`Leluhur`, `Pedagang`), preferred item matching, path speed bonus, and clickable speech bubble trigger.
- `PasarSpiritual/Assets/Scripts/UI/HudUI.cs` — add `Open/Close Market` toggle, `1X/2X` speed toggle, mini BGM player widget, categorized catalog tabs (`Esensial` / `Dekorasi` / `Jalan & Lampu`), and Appeal readout.
- `PasarSpiritual/Assets/Scenes/GameplayDemo.unity` — remove `DiagProbe`, update catalog prefabs (`Stand_Sesaji`, `Warung_Dupa`, `Lampion_Gantung`, `Path_Batu`), normalize prefab scales to `1.0`.

### New Files Created
- `PasarSpiritual/Assets/Scripts/Audio/AudioManager.cs` — singleton BGM playlist + SFX one-shot + `AudioMixer` volume persistence.
- `PasarSpiritual/Assets/Audio/PasarAudioMixer.mixer` — `Master`, `BGM`, `SFX`, `Ambient` groups.
- `PasarSpiritual/Assets/Scripts/Core/MarketState.cs` — `IsOpen`, `SpeedMultiplier` (`1f`/`2f`), `MarketAppeal` calculator.
- `PasarSpiritual/Assets/Scripts/UI/StallUpgradeCardUI.cs` — world-anchored *Oboro*-style inspector card + golden wireframe highlight.
- `PasarSpiritual/Assets/Scripts/UI/SpiritSpeechBubbleUI.cs` — floating cozy Indonesian dialog bubble when clicking a spirit.
- `PasarSpiritual/Assets/Scripts/Core/SaveManager.cs` — JSON serialization/deserialization to `Application.persistentDataPath/pasar_save.json`.
- `PasarSpiritual/Assets/Tests/EditMode/PasarCoreTests.cs` — NUnit EditMode tests for `GridManager`, `GridPath`, `CurrencyManager`, `MarketState`, `ProductionBuilding`, and `SaveManager`.

---

## Tasks

### Task 1: Build Settings, `DiagProbe` Cleanup, `MainMenuUI` Fix & Test Framework Setup

**Files:**
- Modify: `PasarSpiritual/Packages/manifest.json`
- Modify: `PasarSpiritual/ProjectSettings/EditorBuildSettings.asset`
- Modify: `PasarSpiritual/Assets/Scripts/Core/DiagProbe.cs`
- Modify: `PasarSpiritual/Assets/Scripts/UI/MainMenuUI.cs:50-60`
- Modify: `PasarSpiritual/Assets/Scenes/GameplayDemo.unity` (remove `DiagProbe` component on `BuildingPlacer`)
- Create: `PasarSpiritual/Assets/Tests/EditMode/PasarSpiritual.EditModeTests.asmdef`
- Create: `PasarSpiritual/Assets/Tests/EditMode/PasarCoreTests.cs`

**Interfaces:**
- Consumes: Existing `EditorBuildSettings.asset`, `DiagProbe.cs`, `MainMenuUI.cs`.
- Produces: Working EditMode NUnit test runner via `unityMCP` `run_tests`, clean `EditorBuildSettings` (`0: MainMenu.unity`, `1: GameplayDemo.unity`), editor-only `DiagProbe`.

- [ ] **Step 1: Verify live Unity MCP connection**
  Run `unityMCP` `read_console` and verify Editor responds with `6000.6.0f1` and 0 compile errors.
- [ ] **Step 2: Install `com.unity.test-framework` and create EditMode test assembly**
  Add `"com.unity.test-framework": "1.4.5"` to `PasarSpiritual/Packages/manifest.json`, refresh Unity (`refresh_unity`), and create `PasarSpiritual.EditModeTests.asmdef` (`includePlatforms: ["Editor"]`) plus smoke test `BuildSettings_IncludesMainMenuFirst()` in `PasarCoreTests.cs` asserting `EditorBuildSettings.scenes[0].path == "Assets/Scenes/MainMenu.unity"` and `scenes[1].path == "Assets/Scenes/GameplayDemo.unity"`.
- [ ] **Step 3: Guard `DiagProbe.cs` and remove from `GameplayDemo.unity`**
  Wrap `DiagProbe.cs` body in `#if UNITY_EDITOR ... #endif` and remove the `DiagProbe` component from `BuildingPlacer` in `GameplayDemo.unity` via `manage_components`.
- [ ] **Step 4: Fix stale copy in `MainMenuUI.cs:55`**
  Update `"Roh pedagang: 2"` to accurately reflect the Nusantara spirit roles (`"Roh Leluhur & Roh Pedagang"`).
- [ ] **Step 5: Run EditMode tests and verify**
  Run `unityMCP` `run_tests(mode="EditMode")`. Expected: `BuildSettings_IncludesMainMenuFirst` PASS, `read_console` 0 errors.
- [ ] **Step 6: Commit**
  ```bash
  git add PasarSpiritual/Packages/manifest.json PasarSpiritual/ProjectSettings/EditorBuildSettings.asset PasarSpiritual/Assets/Scripts/Core/DiagProbe.cs PasarSpiritual/Assets/Scripts/UI/MainMenuUI.cs PasarSpiritual/Assets/Scenes/GameplayDemo.unity PasarSpiritual/Assets/Tests/
  git commit -m "chore: fix build settings order, strip DiagProbe from scene, enable EditMode tests"
  ```

---

### Task 2: Blender Asset Export (`blender_bridge`) & Prefab Scale Normalization

**Files:**
- Source: `Asset_Blender/Stand_Sesaji.blend`, `Asset_Blender/Prop_Dupa_Stick.blend`, `Asset_Blender/Lampion_Gantung.blend`, `Asset_Blender/Path_Batu.blend`, `Asset_Blender/Kolam_Air.blend`
- Create/Update: `PasarSpiritual/Assets/Models/*.fbx` + `.fbx.meta` (`importCameras: 0`)
- Create/Update: `PasarSpiritual/Assets/Prefabs/Buildable_StandSesaji.prefab`, `Buildable_WarungDupa.prefab`, `Buildable_LampionGantung.prefab`, `Buildable_PathBatu.prefab`
- Modify: `PasarSpiritual/Assets/Scenes/GameplayDemo.unity` (normalize catalog prefab scales to `1.0`)

**Interfaces:**
- Consumes: `unityMCP` `asset_gen` group (`blender_bridge` connected to local `blender-mcp`), `Asset_Blender/*.blend`.
- Produces: Normalized `1.0`-scale prefabs for all existing & new catalog buildings (`Stand_Sesaji`, `Warung_Dupa`, `Lampion_Gantung`, `Path_Batu`), zero stray cameras inside FBX imports.

- [ ] **Step 1: Verify `blender_bridge` status**
  Enable `asset_gen` group in Unity MCP and run `blender_bridge(action="status")`. Expected: Blender 5.2 connected.
- [ ] **Step 2: Export and normalize missing hero `.blend` assets**
  Run Blender Python via `blender_bridge` on `Stand_Sesaji.blend`, `Prop_Dupa_Stick.blend`, `Lampion_Gantung.blend`, `Path_Batu.blend`, and `Kolam_Air.blend` to: set `1u = 1m`, move origin to bottom-center, `Apply All Transforms`, exclude cameras/lights, and export FBX to `PasarSpiritual/Assets/Models/`.
- [ ] **Step 3: Create/update Unity prefabs at `scale = (1, 1, 1)`**
  Use `manage_prefabs` to replace `Stand Sesaji`'s `Market_Stand.fbx` with `Stand_Sesaji.fbx`, create `Buildable_WarungDupa.prefab`, `Buildable_LampionGantung.prefab`, and `Buildable_PathBatu.prefab`, and bake existing scene scale overrides (`Hut`, `Gazebo`, `Cart`, `Sumur`, `Pendopo`) into FBX import scale factors so every prefab root transform is `(1, 1, 1)`.
- [ ] **Step 4: Write & run EditMode scale/camera verification test**
  Add `AllCatalogPrefabs_HaveUnitScaleAndNoEmbeddedCamera()` in `PasarCoreTests.cs` checking every `Buildable_*.prefab` has `localScale == Vector3.one` and `GetComponentInChildren<Camera>() == null`. Run `run_tests(mode="EditMode")`. Expected: PASS.
- [ ] **Step 5: Commit**
  ```bash
  git add PasarSpiritual/Assets/Models/ PasarSpiritual/Assets/Prefabs/ PasarSpiritual/Assets/Scenes/GameplayDemo.unity PasarSpiritual/Assets/Tests/
  git commit -m "assets: export missing Javanese blend models and normalize prefab scales to 1.0"
  ```

---

### Task 3: `AudioManager`, `AudioMixer`, CC0 Gamelan/SFX & Mini BGM Player

**Files:**
- Create: `PasarSpiritual/Assets/Audio/PasarAudioMixer.mixer`
- Create: `PasarSpiritual/Assets/Audio/BGM/` (CC0 Gamelan/ambient tracks) & `PasarSpiritual/Assets/Audio/SFX/` (6 CC0 SFX: place, sell, coin/purchase, spirit arrive, upgrade, UI click)
- Create: `PasarSpiritual/Assets/Scripts/Audio/AudioManager.cs`
- Modify: `PasarSpiritual/Assets/Scripts/UI/SettingsUI.cs`
- Modify: `PasarSpiritual/Assets/Scripts/UI/HudUI.cs` (top-right compact BGM player: track name + `Prev / Play-Pause / Next`)
- Modify: `PasarSpiritual/Assets/Scripts/Buildings/BuildingPlacer.cs` (play place/sell SFX)

**Interfaces:**
- Consumes: `PasarAudioMixer.mixer` exposed params (`MasterVol`, `BgmVol`, `SfxVol`).
- Produces: `AudioManager.Instance` with `PlaySfx(SfxId id)`, `NextTrack()`, `PrevTrack()`, `TogglePlayPause()`, `CurrentTrackName`, `SetVolume(string param, float linear01)`.

- [ ] **Step 1: Write failing EditMode test for `AudioManager` volume & playlist logic**
  Add `AudioManager_LinearToDb_ClampsAndPersistsVolume()` and `AudioManager_Playlist_WrapsForwardAndBackward()` in `PasarCoreTests.cs`. Run `run_tests`. Expected: FAIL (`AudioManager` not found).
- [ ] **Step 2: Import CC0 Gamelan BGM & 6 SFX clips and configure `PasarAudioMixer.mixer`**
  Place CC0 `.ogg`/`.wav` clips under `Assets/Audio/BGM` and `Assets/Audio/SFX`, configure Load Type (`Streaming` for BGM, `DecompressOnLoad` for short SFX per `optimize-audio`), and route to `Master/BGM/SFX/Ambient` groups.
- [ ] **Step 3: Implement `AudioManager.cs`**
  Implement `DontDestroyOnLoad` singleton with `enum SfxId { Place, Sell, Purchase, SpiritArrive, Upgrade, UiClick }`, clip variations with slight pitch jitter (`0.95f–1.05f`), voice-count cap (`max 4` concurrent SFX), and `PlayerPrefs` volume persistence.
- [ ] **Step 4: Wire `SettingsUI.cs` volume sliders and `HudUI.cs` compact BGM player**
  Add Master/BGM/SFX sliders to `SettingsUI.cs` and a compact *Oboro*-style top-right BGM widget (`Prev / Play-Pause / Next` + track title) to `HudUI.cs`.
- [ ] **Step 5: Run tests & verify Play Mode audio**
  Run `run_tests(mode="EditMode")` (Expected: PASS) and `read_console` (0 errors).
- [ ] **Step 6: Commit**
  ```bash
  git add PasarSpiritual/Assets/Audio/ PasarSpiritual/Assets/Scripts/Audio/ PasarSpiritual/Assets/Scripts/UI/ PasarSpiritual/Assets/Scripts/Buildings/BuildingPlacer.cs PasarSpiritual/Assets/Tests/
  git commit -m "feat(audio): add AudioManager, AudioMixer, CC0 Gamelan/SFX, volume sliders, and BGM widget"
  ```

---

### Task 4: Lantern `PointLight` + Emissive Glow, Cozy VFX & Built-in Atmospheric Tuning

**Files:**
- Modify: `PasarSpiritual/Assets/Prefabs/Buildable_LampuJalan.prefab`
- Modify: `PasarSpiritual/Assets/Prefabs/Buildable_LampionGantung.prefab`
- Modify: `PasarSpiritual/Assets/Prefabs/Buildable_WarungDupa.prefab`
- Create: `PasarSpiritual/Assets/Prefabs/VFX/VFX_IncenseSmoke.prefab`, `VFX_PurchaseSparkle.prefab`, `VFX_BuildDust.prefab`, `VFX_SpiritAura.prefab`
- Modify: `PasarSpiritual/Assets/Scripts/Buildings/BuildingPlacer.cs` (spawn `VFX_BuildDust` on place/sell/clear)
- Modify: `PasarSpiritual/Assets/Scenes/GameplayDemo.unity` (warm dusk exponential fog + directional sunset tuning)

**Interfaces:**
- Consumes: Normalized lantern & Dupa prefabs from Task 2.
- Produces: Reusable VFX prefabs (`VFX_IncenseSmoke`, `VFX_PurchaseSparkle`, `VFX_BuildDust`, `VFX_SpiritAura`) and warm `PointLight`-equipped lantern prefabs.

- [ ] **Step 1: Write failing EditMode test for lantern lighting**
  Add `LanternPrefabs_HaveWarmPointLight()` in `PasarCoreTests.cs` verifying `Buildable_LampuJalan.prefab` and `Buildable_LampionGantung.prefab` each contain a `Light` (`LightType.Point`, `range >= 4f`). Run `run_tests`. Expected: FAIL.
- [ ] **Step 2: Add warm `PointLight` + emissive material to lantern prefabs**
  Add warm amber `PointLight` (`#FFAF55`, `intensity: 2.2`, `range: 6.5`, `shadows: None` for performance) and enable `_EMISSION` on lantern paper material for `Buildable_LampuJalan.prefab` and `Buildable_LampionGantung.prefab`.
- [ ] **Step 3: Author 4 cozy `ParticleSystem` prefabs**
  Create lightweight (`maxParticles <= 30`) `VFX_IncenseSmoke` (attached to `Buildable_WarungDupa`), `VFX_PurchaseSparkle` (burst on sale), `VFX_BuildDust` (burst on place/clear), and `VFX_SpiritAura` (soft floating motes on spirits).
- [ ] **Step 4: Tune `GameplayDemo.unity` Built-in warm dusk lighting & fog**
  Set `RenderSettings.fog = true`, `FogMode.ExponentialSquared`, warm dusk tint, and harmonize `Sunset_Sun` intensity (`1.35f`) so lantern pools stand out clearly without washing out the terrain.
- [ ] **Step 5: Run tests & visual check**
  Run `run_tests(mode="EditMode")` (Expected: PASS) and inspect scene via `manage_camera` / screenshot to confirm cozy contrast.
- [ ] **Step 6: Commit**
  ```bash
  git add PasarSpiritual/Assets/Prefabs/ PasarSpiritual/Assets/Scripts/Buildings/BuildingPlacer.cs PasarSpiritual/Assets/Scenes/GameplayDemo.unity PasarSpiritual/Assets/Tests/
  git commit -m "feat(visuals): add lantern PointLights, emissive glow, cozy particle VFX, and dusk fog"
  ```

---

### Task 5: `MarketState` (`Open/Close Market` + `2X Speed`) & Functional Decoration Appeal Aura

**Files:**
- Create: `PasarSpiritual/Assets/Scripts/Core/MarketState.cs`
- Modify: `PasarSpiritual/Assets/Scripts/Buildings/Building.cs`
- Modify: `PasarSpiritual/Assets/Scripts/NPC/VisitorSpawner.cs`
- Modify: `PasarSpiritual/Assets/Scripts/NPC/Visitor.cs`
- Modify: `PasarSpiritual/Assets/Scripts/Core/CurrencyManager.cs`
- Modify: `PasarSpiritual/Assets/Scripts/UI/HudUI.cs`

**Interfaces:**
- Consumes: `GridManager.Instance`, `Building`, `CurrencyManager.Instance`.
- Produces: `MarketState.Instance` (`bool IsOpen`, `float SpeedMultiplier`, `int TotalAppeal`, `float RewardMultiplierForCell(Vector2Int cell)`, `void SetMarketOpen(bool open)`, `void ToggleSpeed()`).

- [ ] **Step 1: Write failing EditMode tests (including Review Focus #1)**
  Add tests in `PasarCoreTests.cs`:
  - `MarketState_AppealMultiplier_IncreasesWhenDecorationInRadius()` (asserts `Pendopo` with `appealBonus = 15, appealRadius = 3` raises nearby stall multiplier to `1.15f`).
  - `MarketState_CloseMarket_PreventsMissedSalePenalty()` (asserts closing market sets `IsOpen = false` and suppresses `MissedSale` reputation penalty for departing spirits).
  Run `run_tests`. Expected: FAIL.
- [ ] **Step 2: Implement `MarketState.cs` and extend `Building.cs`**
  Add `string buildingId`, `BuildingCategory category`, `int appealBonus`, `int appealRadius` to `Building.cs`. Implement `MarketState.cs` tracking `IsOpen` (default `true`), `SpeedMultiplier` (`1f` / `2f` via `Time.timeScale` while unpaused), and recalculating `TotalAppeal` whenever buildings are placed/moved/sold.
- [ ] **Step 3: Wire `VisitorSpawner.cs`, `Visitor.cs`, and `HudUI.cs`**
  Pause new spawns in `VisitorSpawner` when `!MarketState.Instance.IsOpen`; skip `-5 Reputasi` `MissedSale` when `!MarketState.Instance.IsOpen`; scale transaction reward by `MarketState.Instance.RewardMultiplierForCell(stallCell)`; add top-center `Pasar Terbuka / Pasar Tutup` pill and bottom-left `1X / 2X` toggle + Appeal counter to `HudUI.cs`.
- [ ] **Step 4: Run EditMode tests**
  Run `run_tests(mode="EditMode")`. Expected: PASS, 0 console errors.
- [ ] **Step 5: Commit**
  ```bash
  git add PasarSpiritual/Assets/Scripts/Core/MarketState.cs PasarSpiritual/Assets/Scripts/Buildings/Building.cs PasarSpiritual/Assets/Scripts/NPC/ PasarSpiritual/Assets/Scripts/Core/CurrencyManager.cs PasarSpiritual/Assets/Scripts/UI/HudUI.cs PasarSpiritual/Assets/Tests/
  git commit -m "feat(gameplay): add Open/Close Market toggle, 2X speed, and functional decoration appeal aura"
  ```

---

### Task 6: 3rd Item (`Warung Dupa`), Visual Stock & Clickable Stall Upgrade Card

**Files:**
- Modify: `PasarSpiritual/Assets/Scripts/Buildings/ProductionBuilding.cs`
- Create: `PasarSpiritual/Assets/Scripts/UI/StallUpgradeCardUI.cs`
- Modify: `PasarSpiritual/Assets/Scripts/Buildings/BuildingPlacer.cs`
- Modify: `PasarSpiritual/Assets/Scenes/GameplayDemo.unity` (register `Buildable_WarungDupa` in catalog)

**Interfaces:**
- Consumes: `Building`, `CurrencyManager.Instance`, `AudioManager.Instance`, `MarketState.Instance`.
- Produces: `enum ItemType { Sesaji, Batik, Dupa }`, `ProductionBuilding.Upgrade()` (`Lv 1 → Lv 2 (x1.25 reward, -15% prodTime) → Lv 3 (x1.5 reward, -30% prodTime)`), `StallUpgradeCardUI.Show(ProductionBuilding stall)` / `Hide()`.

- [ ] **Step 1: Write failing EditMode tests (including Review Focus #2)**
  Add tests in `PasarCoreTests.cs`:
  - `ProductionBuilding_Upgrade_ScalesRewardAndCapsAtLevel3()` (asserts Lv1→Lv2→Lv3 upgrades deduct `UpgradeCost`, scale reward by `1.25x`/`1.5x`, and `CanUpgrade == false` at Lv3).
  - `StallUpgradeCardUI_TargetDestroyedOrSold_HidesWithoutException()` (asserts calling `OnBuildingRemoved(stall)` or destroying `stall` clears selection & hides card cleanly).
  Run `run_tests`. Expected: FAIL.
- [ ] **Step 2: Extend `ProductionBuilding.cs` with `ItemType`, `level (1..3)`, `Upgrade()`, and visual stock props**
  Add `ItemType itemType`, `int level = 1`, `int maxLevel = 3`, `int UpgradeCost => cost * level`, `float RewardMultiplier => 1f + (level - 1) * 0.25f`, `Transform[] stockVisuals` toggled by `stock` count, and `public bool TryUpgrade(CurrencyManager cm)`.
- [ ] **Step 3: Implement `StallUpgradeCardUI.cs` (world-anchored + golden wireframe)**
  Build *Oboro*-inspired dark translucent card anchored via `Camera.WorldToScreenPoint` (clamped inside screen bounds, flipping below if near top edge) showing stall name, `itemType`, `Stock x/y`, `Lv N → Lv N+1`, and `Upgrade [Cost]` button, plus a golden wireframe `LineRenderer` bounding box around the selected stall. Subscribe to `BuildingPlacer.OnBuildingRemoved` to auto-hide.
- [ ] **Step 4: Register `Warung Dupa` (`ItemType.Dupa`, `productionTime = 7f`, universal item) in `GameplayDemo.unity` catalog**
  Wire `Buildable_WarungDupa.prefab` into `BuildingPlacer`'s catalog array.
- [ ] **Step 5: Run EditMode tests**
  Run `run_tests(mode="EditMode")`. Expected: PASS, 0 console errors.
- [ ] **Step 6: Commit**
  ```bash
  git add PasarSpiritual/Assets/Scripts/Buildings/ PasarSpiritual/Assets/Scripts/UI/StallUpgradeCardUI.cs PasarSpiritual/Assets/Scenes/GameplayDemo.unity PasarSpiritual/Assets/Tests/
  git commit -m "feat(stalls): add Warung Dupa, visual stock indicators, and clickable stall upgrade card"
  ```

---

### Task 7: Nusantara Spirit Archetypes (`Roh_Leluhur` & `Roh_Pedagang`) & Clickable Speech Bubbles

**Files:**
- Source: `Asset_Blender/Roh_Leluhur.blend`, `Asset_Blender/Roh_Pedagang.blend` (export via `blender_bridge` → Mixamo auto-rig + Idle/Walk FBX)
- Create: `PasarSpiritual/Assets/Prefabs/NPC_RohLeluhur.prefab`, `PasarSpiritual/Assets/Prefabs/NPC_RohPedagang.prefab`
- Create: `PasarSpiritual/Assets/Scripts/UI/SpiritSpeechBubbleUI.cs`
- Modify: `PasarSpiritual/Assets/Scripts/NPC/Visitor.cs`
- Modify: `PasarSpiritual/Assets/Scripts/NPC/VisitorSpawner.cs`

**Interfaces:**
- Consumes: `ItemType` from Task 6, `VFX_SpiritAura` & `VFX_PurchaseSparkle` from Task 4, `AudioManager.Instance` from Task 3.
- Produces: `enum SpiritArchetype { RohLeluhur, RohPedagang }`, `Visitor.GetPreferredItem()` (`RohLeluhur → Sesaji`, `RohPedagang → Batik`, both also accept `Dupa`), `SpiritSpeechBubbleUI.Show(Transform target, string line, float duration)`.

- [ ] **Step 1: Write failing EditMode test for spirit item preference**
  Add `Visitor_ItemPreference_MatchesArchetypeAndAcceptsDupa()` in `PasarCoreTests.cs`. Run `run_tests`. Expected: FAIL.
- [ ] **Step 2: Export `Roh_Leluhur` & `Roh_Pedagang`, rig via Mixamo, build NPC prefabs**
  Export both `.blend` models via `blender_bridge`, auto-rig + download Idle/Walk animations on Mixamo, import at `scale = 1.0`, attach `NPC.controller`, `VFX_SpiritAura` (gold tint for `RohLeluhur`, cyan tint for `RohPedagang`), and `CapsuleCollider` for click raycast.
- [ ] **Step 3: Update `Visitor.cs`, `VisitorSpawner.cs`, and implement `SpiritSpeechBubbleUI.cs`**
  Swap `VisitorSpawner` prefab list from `VoxelCharacterCollection` to `NPC_RohLeluhur` & `NPC_RohPedagang`. Add curated Indonesian cozy lines per archetype (e.g., `"Aroma bunga ini mengingatkanku pada rumah..."`, `"Pasar malam ini selalu hangat dan ramah."`) triggered on left-click when not in placement mode. Trigger `VFX_PurchaseSparkle` + `AudioManager.Instance.PlaySfx(SfxId.Purchase)` on sale.
- [ ] **Step 4: Run EditMode tests**
  Run `run_tests(mode="EditMode")`. Expected: PASS, 0 console errors.
- [ ] **Step 5: Commit**
  ```bash
  git add PasarSpiritual/Assets/Models/ PasarSpiritual/Assets/Prefabs/NPC_Roh*.prefab PasarSpiritual/Assets/Scripts/NPC/ PasarSpiritual/Assets/Scripts/UI/SpiritSpeechBubbleUI.cs PasarSpiritual/Assets/Tests/
  git commit -m "feat(spirits): add Nusantara Roh_Leluhur and Roh_Pedagang with preferences and speech bubbles"
  ```

---

### Task 8: Stone Pathways, Weighted A*, Symmetric `GridManager.Expand` & Categorized Build Drawer

**Files:**
- Modify: `PasarSpiritual/Assets/Scripts/Core/GridManager.cs`
- Modify: `PasarSpiritual/Assets/Scripts/Core/GridPath.cs`
- Modify: `PasarSpiritual/Assets/Scripts/NPC/Visitor.cs` (+35% move speed on path tiles)
- Modify: `PasarSpiritual/Assets/Scripts/UI/HudUI.cs` (3-tab drawer: `Esensial` / `Dekorasi` / `Jalan & Lampu`)
- Modify: `PasarSpiritual/Assets/Scenes/GameplayDemo.unity` (add `Buildable_PathBatu` & `Buildable_LampionGantung` to catalog)

**Interfaces:**
- Consumes: `Building.isWalkablePath`, `Building.category`, `Buildable_PathBatu.prefab` from Task 2.
- Produces: Symmetric `GridManager.Expand(int step = 2)`, `GridManager.IsPath(int x, int y)`, weighted A* `GridPath.FindPath(Vector2Int start, Vector2Int goal)`.

- [ ] **Step 1: Write failing EditMode tests (including Review Focus #3)**
  Add tests in `PasarCoreTests.cs`:
  - `GridManager_SymmetricExpand_PreservesExistingBuildingWorldPosAndCellOf()` (places a building at `(2, 2)`, captures `worldPos`, calls `Expand(2)`, asserts `CellOf(b)` maps back to the exact same `worldPos` and `gridWidth == oldWidth + 2`).
  - `GridPath_WeightedAStar_PrefersStonePathOverLongerGrass()` (places a `PathBatu` corridor and asserts returned path routes through the stone path cells).
  Run `run_tests`. Expected: FAIL.
- [ ] **Step 2: Refactor `GridManager.Expand` for symmetric expansion & add path layer**
  Allow `isWalkablePath` buildings (`Buildable_PathBatu`) to occupy a separate `bool[,] pathGrid` (or non-blocking cell flag) so spirits walk across them while preventing other buildings from overlapping. Update `Expand(int step = 2)` to decrement `offX`/`offY` by `step / 2` and shift logical indices without moving placed world transforms.
- [ ] **Step 3: Upgrade `GridPath.cs` to weighted A* and apply +35% speed in `Visitor.cs`**
  Use Manhattan heuristic with step cost `0.65f` on `GridManager.Instance.IsPath(nx, ny)` vs `1.0f` on grass; apply `1.35f` speed multiplier in `Visitor.cs` while standing on a path tile.
- [ ] **Step 4: Upgrade `HudUI.cs` catalog to 3 category tabs**
  Filter catalog buttons by `BuildingCategory` (`Esensial`, `Dekorasi`, `JalanLampu`) while preserving the existing `true-black-flat` visual language.
- [ ] **Step 5: Run EditMode tests**
  Run `run_tests(mode="EditMode")`. Expected: PASS, 0 console errors.
- [ ] **Step 6: Commit**
  ```bash
  git add PasarSpiritual/Assets/Scripts/Core/GridManager.cs PasarSpiritual/Assets/Scripts/Core/GridPath.cs PasarSpiritual/Assets/Scripts/NPC/Visitor.cs PasarSpiritual/Assets/Scripts/UI/HudUI.cs PasarSpiritual/Assets/Scenes/GameplayDemo.unity PasarSpiritual/Assets/Tests/
  git commit -m "feat(grid): add stone paths, weighted A*, symmetric grid expansion, and categorized build tabs"
  ```

---

### Task 9: Basic JSON `SaveManager`, End-to-End QA & Clean StandaloneWindows64 Build

**Files:**
- Create: `PasarSpiritual/Assets/Scripts/Core/SaveManager.cs`
- Modify: `PasarSpiritual/Assets/Scripts/Core/CurrencyManager.cs` (`LoadState(...)`)
- Modify: `PasarSpiritual/Assets/Scripts/UI/MainMenuUI.cs` (`Lanjutkan` button enabled only when `SaveManager.HasValidSave()`)
- Modify: `PasarSpiritual/Assets/Scripts/UI/HudUI.cs` (`Simpan` button + toast feedback)
- Output: `PasarSpiritual/Build/PasarSpiritual.exe`

**Interfaces:**
- Consumes: `GridManager`, `CurrencyManager`, `BuildingPlacer`, `ProductionBuilding`.
- Produces: `SaveManager.Save(string path)`, `SaveManager.TryLoad(string path, out PasarSaveData data)`, `SaveManager.HasValidSave()`, and verified `Build/PasarSpiritual.exe`.

- [ ] **Step 1: Write failing EditMode tests (including Review Focus #4)**
  Add tests in `PasarCoreTests.cs`:
  - `SaveManager_RoundTrip_PreservesEnergyMilestoneGridAndBuildings()` (serializes & deserializes `PasarSaveData` to a temp path and asserts all fields match).
  - `SaveManager_CorruptOrMissingFile_ReturnsFalseWithoutThrowing()` (tests missing path, empty string, and `"{bad json"` → all return `false`, zero exceptions).
  Run `run_tests`. Expected: FAIL.
- [ ] **Step 2: Implement `SaveManager.cs` and wire `MainMenuUI` + `HudUI`**
  Serialize `PasarSaveData` (`version`, `gridWidth`, `gridHeight`, `energy`, `reputation`, `milestone`, `served`, `List<SavedBuilding>` with `buildingId`, `cellX`, `cellY`, `yaw`, `level`) via `JsonUtility` to `Path.Combine(Application.persistentDataPath, "pasar_save.json")`. Auto-save on milestone win + manual `Simpan` button in HUD; enable `Lanjutkan` on `MainMenuUI` only when `SaveManager.HasValidSave()`.
- [ ] **Step 3: Run full EditMode test suite**
  Run `unityMCP` `run_tests(mode="EditMode")`. Expected: ALL tests PASS, 0 warnings/errors in `read_console`.
- [ ] **Step 4: Build clean StandaloneWindows64 `.exe` and verify Review Focus #5**
  Run `unityMCP` `manage_build` targeting `PasarSpiritual/Build/PasarSpiritual.exe` with `MainMenu.unity` (`0`) and `GameplayDemo.unity` (`1`). Verify `Build/PasarSpiritual_Data/globalgamemanagers` contains both `level0` (`MainMenu`) and `level1` (`GameplayDemo`), then playtest end-to-end (`MainMenu → GameplayDemo → Place/Upgrade/Save → Win/Menu → Lanjutkan → Quit`) and score ≥ 8/10 on `craft-game-floors`.
- [ ] **Step 5: Commit**
  ```bash
  git add PasarSpiritual/Assets/Scripts/Core/SaveManager.cs PasarSpiritual/Assets/Scripts/Core/CurrencyManager.cs PasarSpiritual/Assets/Scripts/UI/ PasarSpiritual/Assets/Tests/
  git commit -m "feat(save): add JSON SaveManager and verify clean StandaloneWindows64 UAS build"
  ```
