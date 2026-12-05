# PasarSpiritual UAS Completion Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]` / `- [x]`) syntax for tracking.

**Goal:** Deliver a polished, bug-free, *Oboro no Ichi*-inspired Unity 6 town-building game (`PasarSpiritual`) for UAS submission, complete with clean `MainMenu → GameplayDemo` Windows build, Gamelan/SFX audio, cozy lantern lighting/VFX, functional decorations, 3-item production & stall upgrades, Nusantara spirits with speech bubbles, stone paths with weighted A*, and JSON save/load.

**Architecture:** Build incrementally on the existing `PasarSpiritual` MonoBehaviour singleton architecture (`GridManager`, `CurrencyManager`, `BuildingPlacer`, `VisitorSpawner`, `HudUI`) while keeping Built-in RP (zero-risk migration avoidance for the UAS timeline; URP deferred to post-UAS). All 3D models flow through a single **Blender (`blender_bridge` / headless Blender 5.2 CLI) normalization gate** (`1u = 1m`, pivot bottom-center, `scale = 1.0`, `importCameras = 0`) using the 42 existing `.blend` files, Mixamo auto-rigging, and CC0 audio (100% free, zero paid API keys).

**Tech Stack:** Unity `6000.6.0f1` (Built-in RP, C#), `com.coplaydev.unity-mcp` (`unityMCP` + `asset_gen` `blender_bridge`), `com.unity.test-framework` (EditMode/PlayMode NUnit tests), Blender 5.2 + `blender-mcp`, Mixamo, CC0 Gamelan/SFX audio, Figma (`e5YgsEkmDu2IeofJHmoZUM`).

**Spec:** [pasar_spiritual_master_plan.md](file:///C:/Users/Vincent/.gemini/antigravity/brain/6200e2b3-a534-4d21-b05b-322ad22a2a71/pasar_spiritual_master_plan.md)

## Progress Summary

| Phase | Scope | Tasks | Status |
|---|---|---|---|
| **Phase 0** | Stabilisasi, Test Framework & Normalisasi Aset Blender | Tasks 1–2 | **DONE** (`feat/uas-completion` pushed to `https://github.com/Pinlinzz/PasarSpiritual-UAS`; 4/4 EditMode tests passing, 0 console errors; 5 hero `.blend` models exported via headless Blender 5.2; all catalog prefabs normalized to `scale = 1.0`) |
| **Phase 1** | Cozy Sensory Polish: Audio, Lighting & VFX | Tasks 3–4 | **PENDING** |
| **Phase 2** | Kedalaman Town-Building ala *Oboro no Ichi* | Tasks 5–8 | **PENDING** |
| **Phase 3–4** | Save/Load JSON, QA Otomatis & Clean Release Build | Task 9 | **PENDING** |

## Global Constraints

- **Unity Version & Pipeline:** `Unity 6000.6.0f1`, Built-in RP (no URP migration in this UAS plan).
- **100% Free Asset Pipeline:** No paid API keys (`Tripo`/`Meshy`/`fal.ai`). Use existing 42 `.blend` files in `Asset_Blender/` via `blender_bridge` / Blender 5.2 CLI, Mixamo for spirit rigging, and CC0 audio packs.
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

## Phase 0 — Stabilisasi, Test Framework & Normalisasi Aset Blender (`DONE`)

> **Status:** Completed and pushed to `feat/uas-completion` on `https://github.com/Pinlinzz/PasarSpiritual-UAS` (4/4 EditMode tests passing, 0 console errors; 5 hero `.blend` models exported via headless Blender 5.2; all catalog prefabs normalized to `scale = 1.0`).

### Phase 0 Flowchart

```mermaid
%% Phase 0: Stabilization, Test Framework Setup, and Blender Asset Normalization (DONE)
flowchart TB
    subgraph T1["Task 1: Release Hygiene & Test Setup (DONE)"]
        P0_CONN["Verify Unity 6000.6.0f1 via unityMCP read_console"]
        P0_UTF["Install com.unity.test-framework & EditMode asmdef"]
        P0_FIX["Fix EditorBuildSettings (MainMenu=0, GameplayDemo=1), Guard DiagProbe, Fix MainMenuUI Copy"]
        P0_CONN --> P0_UTF --> P0_FIX
    end

    subgraph T2["Task 2: Blender Normalization Gate (DONE)"]
        P0_BLD["Export 5 Hero .blend via Blender 5.2 CLI / blender_bridge (1u=1m, Pivot Bottom-Center, No Cam)"]
        P0_PFB["Normalize All Buildable_*.prefab to scale=(1,1,1) & Wire Stand_Sesaji/Warung_Dupa/Lampion/Path"]
        P0_BLD --> P0_PFB
    end

    P0_GATE{"Verification Gate: run_tests (4/4 EditMode PASS) & read_console (0 Errors)"}
    P0_DONE["Pushed to feat/uas-completion"]

    P0_FIX --> P0_BLD
    P0_PFB --> P0_GATE
    P0_GATE -->|"PASS"| P0_DONE
```

---

### Task 1: Build Settings, `DiagProbe` Cleanup, `MainMenuUI` Fix & Test Framework Setup (`DONE`)

**Goal:** Menjamin fondasi proyek bersih untuk release (`MainMenu.unity` selalu `level0`, `GameplayDemo.unity` `level1`, nol `DiagProbe` di scene/build) serta mengaktifkan NUnit EditMode test runner agar seluruh task berikutnya berjalan dengan TDD terverifikasi.

**Rincian Pekerjaan (What This Task Does):**
- Memverifikasi koneksi aktif ke Unity `6000.6.0f1` melalui `unityMCP` dan memastikan 0 compile errors.
- Menambahkan paket `com.unity.test-framework` ke `Packages/manifest.json` dan membuat assembly `PasarSpiritual.EditModeTests.asmdef` beserta `PasarCoreTests.cs` dengan smoke test urutan scene build.
- Memperbaiki `EditorBuildSettings.asset` agar `MainMenu.unity` berada di indeks `0` dan `GameplayDemo.unity` di indeks `1` (Review Focus #5).
- Membungkus `DiagProbe.cs` di dalam `#if UNITY_EDITOR ... #endif` dan mencopot komponen `DiagProbe` dari `BuildingPlacer` di `GameplayDemo.unity`.
- Memperbaiki teks usang `"Roh pedagang: 2"` di `MainMenuUI.cs:55` menjadi `"Roh Leluhur & Roh Pedagang"`.

**Tools, MCP & Skills Used:**
- **Unity MCP (`unityMCP`):** `read_console`, `refresh_unity`, `manage_components`, `run_tests`.
- **Unity Official Skills (`using-unity`):** `unity-package-management`.
- **Superpowers & Planning Skills:** `test-driven-development`, `verification-before-completion`, `mermaid-diagramming`.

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

- [x] **Step 1: Verify live Unity MCP connection**
  Run `unityMCP` `read_console` and verify Editor responds with `6000.6.0f1` and 0 compile errors.
- [x] **Step 2: Install `com.unity.test-framework` and create EditMode test assembly**
  Add `"com.unity.test-framework": "1.4.5"` to `PasarSpiritual/Packages/manifest.json`, refresh Unity (`refresh_unity`), and create `PasarSpiritual.EditModeTests.asmdef` (`includePlatforms: ["Editor"]`) plus smoke test `BuildSettings_IncludesMainMenuFirst()` in `PasarCoreTests.cs` asserting `EditorBuildSettings.scenes[0].path == "Assets/Scenes/MainMenu.unity"` and `scenes[1].path == "Assets/Scenes/GameplayDemo.unity"`.
- [x] **Step 3: Guard `DiagProbe.cs` and remove from `GameplayDemo.unity`**
  Wrap `DiagProbe.cs` body in `#if UNITY_EDITOR ... #endif` and remove the `DiagProbe` component from `BuildingPlacer` in `GameplayDemo.unity` via `manage_components`.
- [x] **Step 4: Fix stale copy in `MainMenuUI.cs:55`**
  Update `"Roh pedagang: 2"` to accurately reflect the Nusantara spirit roles (`"Roh Leluhur & Roh Pedagang"`).
- [x] **Step 5: Run EditMode tests and verify**
  Run `unityMCP` `run_tests(mode="EditMode")`. Expected: `BuildSettings_IncludesMainMenuFirst` PASS, `read_console` 0 errors.
- [x] **Step 6: Commit**
  ```bash
  git add PasarSpiritual/Packages/manifest.json PasarSpiritual/ProjectSettings/EditorBuildSettings.asset PasarSpiritual/Assets/Scripts/Core/DiagProbe.cs PasarSpiritual/Assets/Scripts/UI/MainMenuUI.cs PasarSpiritual/Assets/Scenes/GameplayDemo.unity PasarSpiritual/Assets/Tests/
  git commit -m "chore: fix build settings order, strip DiagProbe from scene, enable EditMode tests"
  ```

---

### Task 2: Blender Asset Export (`blender_bridge`) & Prefab Scale Normalization (`DONE`)

**Goal:** Mengeluarkan 5 model hero Jawa/Nusantara dari `Asset_Blender/` dalam format FBX yang sudah dinormalisasi (`1u = 1m`, pivot bawah-tengah, tanpa kamera/lampu liar) dan menyelaraskan seluruh prefab katalog `Buildable_*.prefab` ke `localScale = (1, 1, 1)`.

**Rincian Pekerjaan (What This Task Does):**
- Menjalankan pipeline normalisasi Blender 5.2 (headless CLI / `blender_bridge`) pada `Stand_Sesaji.blend`, `Prop_Dupa_Stick.blend`, `Lampion_Gantung.blend`, `Path_Batu.blend`, dan `Kolam_Air.blend` dengan `Apply All Transforms`, origin di bottom-center, dan ekspor FBX ke `PasarSpiritual/Assets/Models/`.
- Memastikan seluruh `.fbx.meta` menyetel `importCameras: 0` sehingga tidak ada kamera tersembunyi di dalam prefab.
- Mengganti mesh `Stand Sesaji` dari `Market_Stand.fbx` ke `Stand_Sesaji.fbx`, membuat prefab `Buildable_WarungDupa.prefab`, `Buildable_LampionGantung.prefab`, dan `Buildable_PathBatu.prefab`, serta membakar override skala lama (`Hut`, `Gazebo`, `Cart`, `Sumur`, `Pendopo`) ke import scale FBX agar root transform tiap prefab tepat `(1, 1, 1)`.
- Menambahkan dan menjalankan EditMode test `AllCatalogPrefabs_HaveUnitScaleAndNoEmbeddedCamera()` untuk mengunci standar normalisasi.

**Tools, MCP & Skills Used:**
- **Blender & Asset Pipeline:** Blender 5.2 headless CLI (`blender --background --python ...`), `unityMCP` `asset_gen` (`blender_bridge`).
- **Unity MCP (`unityMCP`):** `manage_prefabs`, `manage_asset`, `refresh_unity`, `run_tests`, `read_console`.
- **Superpowers Skills:** `test-driven-development`, `verification-before-completion`.

**Files:**
- Source: `Asset_Blender/Stand_Sesaji.blend`, `Asset_Blender/Prop_Dupa_Stick.blend`, `Asset_Blender/Lampion_Gantung.blend`, `Asset_Blender/Path_Batu.blend`, `Asset_Blender/Kolam_Air.blend`
- Create/Update: `PasarSpiritual/Assets/Models/*.fbx` + `.fbx.meta` (`importCameras: 0`)
- Create/Update: `PasarSpiritual/Assets/Prefabs/Buildable_StandSesaji.prefab`, `Buildable_WarungDupa.prefab`, `Buildable_LampionGantung.prefab`, `Buildable_PathBatu.prefab`
- Modify: `PasarSpiritual/Assets/Scenes/GameplayDemo.unity` (normalize catalog prefab scales to `1.0`)

**Interfaces:**
- Consumes: `unityMCP` `asset_gen` group (`blender_bridge` connected to local `blender-mcp` / headless Blender 5.2 CLI), `Asset_Blender/*.blend`.
- Produces: Normalized `1.0`-scale prefabs for all existing & new catalog buildings (`Stand_Sesaji`, `Warung_Dupa`, `Lampion_Gantung`, `Path_Batu`), zero stray cameras inside FBX imports.

- [x] **Step 1: Verify `blender_bridge` status**
  Enable `asset_gen` group in Unity MCP and run `blender_bridge(action="status")` (or verify headless Blender 5.2 CLI). Expected: Blender 5.2 ready.
- [x] **Step 2: Export and normalize missing hero `.blend` assets**
  Run Blender Python via `blender_bridge` / Blender 5.2 CLI on `Stand_Sesaji.blend`, `Prop_Dupa_Stick.blend`, `Lampion_Gantung.blend`, `Path_Batu.blend`, and `Kolam_Air.blend` to: set `1u = 1m`, move origin to bottom-center, `Apply All Transforms`, exclude cameras/lights, and export FBX to `PasarSpiritual/Assets/Models/`.
- [x] **Step 3: Create/update Unity prefabs at `scale = (1, 1, 1)`**
  Use `manage_prefabs` to replace `Stand Sesaji`'s `Market_Stand.fbx` with `Stand_Sesaji.fbx`, create `Buildable_WarungDupa.prefab`, `Buildable_LampionGantung.prefab`, and `Buildable_PathBatu.prefab`, and bake existing scene scale overrides (`Hut`, `Gazebo`, `Cart`, `Sumur`, `Pendopo`) into FBX import scale factors so every prefab root transform is `(1, 1, 1)`.
- [x] **Step 4: Write & run EditMode scale/camera verification test**
  Add `AllCatalogPrefabs_HaveUnitScaleAndNoEmbeddedCamera()` in `PasarCoreTests.cs` checking every `Buildable_*.prefab` has `localScale == Vector3.one` and `GetComponentInChildren<Camera>() == null`. Run `run_tests(mode="EditMode")`. Expected: PASS.
- [x] **Step 5: Commit**
  ```bash
  git add PasarSpiritual/Assets/Models/ PasarSpiritual/Assets/Prefabs/ PasarSpiritual/Assets/Scenes/GameplayDemo.unity PasarSpiritual/Assets/Tests/
  git commit -m "assets: export missing Javanese blend models and normalize prefab scales to 1.0"
  ```

---

## Phase 1 — Cozy Sensory Polish: Audio, Lighting & VFX (`PENDING`)

### Phase 1 Flowchart

```mermaid
%% Phase 1: Cozy Sensory Polish — Audio, Lighting, and VFX (PENDING)
flowchart TB
    P1_IN["Input: Normalized Prefabs & Clean Scene from Phase 0"]

    subgraph T3["Task 3: AudioManager, Mixer & BGM Player"]
        T3_IMP["Import CC0 Gamelan BGM & 6 SFX + Setup PasarAudioMixer.mixer"]
        T3_MGR["Implement AudioManager.cs (DontDestroyOnLoad, Pitch Jitter, Voice Cap, PlayerPrefs)"]
        T3_UI["Wire SettingsUI Sliders + HudUI Mini BGM Player + BuildingPlacer SFX"]
        T3_IMP --> T3_MGR --> T3_UI
    end

    subgraph T4["Task 4: Lantern Lighting, VFX & Dusk Fog"]
        T4_LGT["Add Warm PointLight (#FFAF55) & Emissive to LampuJalan & LampionGantung"]
        T4_VFX["Author 4 ParticleSystems (IncenseSmoke, PurchaseSparkle, BuildDust, SpiritAura)"]
        T4_FOG["Tune GameplayDemo Built-in Warm Dusk Fog & Sunset_Sun"]
        T4_LGT --> T4_VFX --> T4_FOG
    end

    P1_GATE{"Verification Gate: EditMode Tests PASS, 0 Console Errors & Visual Screenshot Check"}
    P1_NEXT["Ready for Phase 2 (Town-Building Gameplay)"]

    P1_IN --> T3_IMP
    P1_IN --> T4_LGT
    T3_UI --> P1_GATE
    T4_FOG --> P1_GATE
    P1_GATE -->|"PASS"| P1_NEXT
```

---

### Task 3: `AudioManager`, `AudioMixer`, CC0 Gamelan/SFX & Mini BGM Player

**Goal:** Menghadirkan identitas audio *cozy* Nusantara melalui BGM Gamelan (60–80 BPM), 6 SFX inti dengan variasi pitch & batas voice-count, kontrol volume persisten di `SettingsUI`, serta mini BGM player ala *Oboro no Ichi* di sudut kanan-atas `HudUI`.

**Rincian Pekerjaan (What This Task Does):**
- Mengimpor trek BGM Gamelan/ambient CC0 (`Load Type = Streaming`) dan 6 SFX CC0 (`Place`, `Sell`, `Purchase`, `SpiritArrive`, `Upgrade`, `UiClick` dengan `Load Type = DecompressOnLoad`) lalu merutekannya ke `PasarAudioMixer.mixer` (`Master`, `BGM`, `SFX`, `Ambient`).
- Mengimplementasikan `AudioManager.cs` (`DontDestroyOnLoad`) dengan konversi `linear01 → dB`, penyimpanan `PlayerPrefs`, playlist wrap-around (`NextTrack`/`PrevTrack`/`TogglePlayPause`), pitch jitter (`0.95f–1.05f`), dan batas maksimal 4 SFX serentak.
- Menghubungkan slider `Master / BGM / SFX` di `SettingsUI.cs`, menambahkan widget BGM player ringkas (`Prev / Play-Pause / Next` + nama trek) di `HudUI.cs`, dan memicu SFX `Place`/`Sell` di `BuildingPlacer.cs`.
- Menulis dan menjalankan unit test EditMode untuk konversi volume/persistensi dan wrap-around playlist.

**Tools, MCP & Skills Used:**
- **Unity MCP (`unityMCP`):** `manage_asset`, `manage_script`, `manage_ui`, `run_tests`, `read_console`.
- **Unity Official Skills (`using-unity`):** `optimize-audio`, `route-audio-to-mixer-groups`, `create-ui`.
- **Design & Reference:** `figma_figma` (`get_design_context` untuk gaya widget BGM), `design-taste-frontend` (`true-black-flat`), CC0 Audio (`Freesound`/`OpenGameArt`/`Kenney`).
- **Superpowers Skills:** `test-driven-development`, `verification-before-completion`.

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

**Goal:** Menciptakan suasana pasar malam senja yang hangat dan hidup di Built-in RP melalui lentera bercahaya (`PointLight` + material emissive), 4 efek partikel ringan (`ParticleSystem`), serta penyetelan fog dan cahaya matahari senja.

**Rincian Pekerjaan (What This Task Does):**
- Menambahkan `PointLight` berwarna kuning-amber hangat (`#FFAF55`, `intensity: 2.2`, `range: 6.5`, `shadows: None`) dan mengaktifkan `_EMISSION` pada material kertas lentera di `Buildable_LampuJalan.prefab` dan `Buildable_LampionGantung.prefab`.
- Membuat 4 prefab `ParticleSystem` ringan (`maxParticles <= 30`): `VFX_IncenseSmoke` (menempel pada `Buildable_WarungDupa`), `VFX_PurchaseSparkle` (burst saat transaksi), `VFX_BuildDust` (burst saat pasang/jual/bersihkan di `BuildingPlacer.cs`), dan `VFX_SpiritAura` (partikel lembut pengiring roh).
- Menyetel `RenderSettings.fog` (`ExponentialSquared`, nuansa senja hangat) dan intensitas `Sunset_Sun` (`1.35f`) di `GameplayDemo.unity` agar pendar cahaya lentera kontras dan nyaman dilihat.
- Memverifikasi keberadaan `PointLight` melalui EditMode test dan inspeksi visual via kamera/screenshot.

**Tools, MCP & Skills Used:**
- **Unity MCP (`unityMCP`):** `manage_prefabs`, `manage_material`, `manage_vfx`, `manage_scene`, `manage_camera`, `run_tests`, `read_console`.
- **Unity Official Skills (`using-unity`):** `craft-game-floors` (evaluasi kontras atmosfer).
- **Superpowers Skills:** `test-driven-development`, `verification-before-completion`.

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

## Phase 2 — Kedalaman Town-Building ala *Oboro no Ichi* (`PENDING`)

### Phase 2 Flowchart

```mermaid
%% Phase 2: Oboro no Ichi-Inspired Town-Building Depth (PENDING)
flowchart TB
    P2_IN["Input: AudioManager & VFX Prefabs from Phase 1"]

    subgraph T5["Task 5: MarketState & Appeal Aura"]
        MKT["MarketState.cs (Open/Close, 1X/2X, Appeal Radius)"]
    end

    subgraph T6["Task 6: 3rd Item & Stall Upgrades"]
        DUPA["ProductionBuilding (Sesaji/Batik/Dupa, Lv 1-3, Visual Stock)"]
        CARD["StallUpgradeCardUI (World-Anchored + Golden Wireframe)"]
        DUPA --> CARD
    end

    subgraph T7["Task 7: Nusantara Spirits & Speech Bubbles"]
        MIX["Roh_Leluhur & Roh_Pedagang (Blender + Mixamo Rig)"]
        NPC["Visitor Preferences + SpiritSpeechBubbleUI"]
        MIX --> NPC
    end

    subgraph T8["Task 8: Stone Paths, A* & Grid Expand"]
        GRID["GridManager Symmetric Expand + Path Layer"]
        ASTAR["GridPath Weighted A* (0.65 vs 1.0) + 3-Tab HudUI"]
        GRID --> ASTAR
    end

    P2_GATE{"Verification Gate: Review Focus #1-#3 Tests PASS & 0 Console Errors"}
    P2_NEXT["Ready for Phase 3-4 (Save/Load & Final Build)"]

    P2_IN --> MKT --> DUPA
    CARD --> NPC
    MKT --> GRID
    NPC --> P2_GATE
    ASTAR --> P2_GATE
    P2_GATE -->|"PASS"| P2_NEXT
```

---

### Task 5: `MarketState` (`Open/Close Market` + `2X Speed`) & Functional Decoration Appeal Aura

**Goal:** Memberi pemain kontrol tempo (*pacing*) ala *Oboro no Ichi* (`Pasar Terbuka/Tutup` tanpa penalti reputasi saat tutup + `1X/2X Speed`) sekaligus membuat seluruh dekorasi (`Pendopo`, lentera, dll.) berdampak nyata terhadap daya tarik pasar (`Appeal`) dan bonus transaksi.

**Rincian Pekerjaan (What This Task Does):**
- Memperluas `Building.cs` dengan `buildingId`, `BuildingCategory`, `appealBonus`, dan `appealRadius`.
- Membuat `MarketState.cs` yang mengelola status `IsOpen`, `SpeedMultiplier` (`1f`/`2f` via `Time.timeScale`), serta kalkulasi `TotalAppeal` dan `RewardMultiplierForCell(Vector2Int cell)` setiap kali bangunan dipasang, dipindah, atau dijual.
- Menghubungkan `VisitorSpawner.cs` (jeda spawn saat `!IsOpen`, percepat spawn sesuai `TotalAppeal`) dan `Visitor.cs` (bebaskan penalti `-5 Reputasi` `MissedSale` saat pasar ditutup — Review Focus #1; kalikan reward transaksi dengan `RewardMultiplierForCell`).
- Menambahkan tombol pill `Pasar Terbuka / Pasar Tutup`, tombol `1X / 2X`, dan indikator `Appeal` ke `HudUI.cs`.

**Tools, MCP & Skills Used:**
- **Unity MCP (`unityMCP`):** `manage_script`, `manage_ui`, `run_tests`, `read_console`.
- **Unity Official Skills (`using-unity`):** `create-ui`.
- **Design & Reference:** `figma_figma` (`get_design_context`), `design-taste-frontend`.
- **Superpowers Skills:** `test-driven-development`, `verification-before-completion`.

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

**Goal:** Melengkapi 3 item produksi PRD (`Sesaji`, `Batik`, `Dupa`) dengan indikator stok visual di atas stan serta kartu upgrade interaktif ala *Oboro no Ichi* (Lv 1 → Lv 3) lengkap dengan golden wireframe highlight yang aman saat stan dijual/dipindah.

**Rincian Pekerjaan (What This Task Does):**
- Memperluas `ProductionBuilding.cs` dengan `enum ItemType { Sesaji, Batik, Dupa }`, level `1..3`, `UpgradeCost`, `RewardMultiplier` (`1.0x → 1.25x → 1.5x`), percepatan `productionTime` (`-15%` / `-30%`), `Transform[] stockVisuals`, dan `TryUpgrade(CurrencyManager cm)`.
- Membangun `StallUpgradeCardUI.cs` sebagai kartu transparan gelap *world-anchored* (`Camera.WorldToScreenPoint` dengan clamp/auto-flip di tepi layar) + `LineRenderer` golden wireframe di sekeliling stan terpilih.
- Menyambungkan event `BuildingPlacer.OnBuildingRemoved` ke `StallUpgradeCardUI` agar menjual/memindah stan terpilih langsung menutup kartu tanpa `MissingReferenceException` (Review Focus #2).
- Mendaftarkan `Buildable_WarungDupa.prefab` (`ItemType.Dupa`, `productionTime = 7f`, item universal) ke katalog `BuildingPlacer` di `GameplayDemo.unity`.

**Tools, MCP & Skills Used:**
- **Unity MCP (`unityMCP`):** `manage_script`, `manage_ui`, `manage_prefabs`, `manage_scene`, `run_tests`, `read_console`.
- **Unity Official Skills (`using-unity`):** `create-ui`.
- **Design & Reference:** `figma_figma` (`get_design_context` untuk kartu upgrade stan), `design-taste-frontend`, pola `design-glass-game-hud`.
- **Superpowers Skills:** `test-driven-development`, `verification-before-completion`.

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

**Goal:** Mengganti NPC generik `VoxelCharacterCollection` dengan 2 arwah Nusantara (`Roh_Leluhur` dan `Roh_Pedagang`) yang memiliki preferensi item, animasi Mixamo, aura partikel khas, serta *speech bubble* interaktif berbahasa Indonesia saat diklik.

**Rincian Pekerjaan (What This Task Does):**
- Mengekspor `Roh_Leluhur.blend` & `Roh_Pedagang.blend` via Blender 5.2 / `blender_bridge`, melakukan auto-rig + mengunduh animasi Idle/Walk di Mixamo, dan membangun `NPC_RohLeluhur.prefab` & `NPC_RohPedagang.prefab` (`scale = 1.0`, `NPC.controller`, `VFX_SpiritAura`, `CapsuleCollider`).
- Menambahkan `enum SpiritArchetype { RohLeluhur, RohPedagang }` dan `GetPreferredItem()` di `Visitor.cs` (`RohLeluhur → Sesaji`, `RohPedagang → Batik`, keduanya menerima `Dupa`), serta memicu `VFX_PurchaseSparkle` dan `AudioManager.Instance.PlaySfx(SfxId.Purchase)` saat transaksi berhasil.
- Membuat `SpiritSpeechBubbleUI.cs` untuk menampilkan dialog hangat berbahasa Indonesia yang melayang di atas roh saat diklik kiri (ketika pemain tidak sedang dalam mode penempatan bangunan).
- Memperbarui `VisitorSpawner.cs` agar memunculkan `NPC_RohLeluhur` & `NPC_RohPedagang`.

**Tools, MCP & Skills Used:**
- **Blender & Rigging Pipeline:** Blender 5.2 CLI / `unityMCP` `asset_gen` (`blender_bridge`), **Mixamo** (auto-rig + Idle/Walk FBX).
- **Unity MCP (`unityMCP`):** `manage_prefabs`, `manage_animation`, `manage_script`, `manage_ui`, `run_tests`, `read_console`.
- **Unity Official Skills (`using-unity`):** `create-ui`.
- **Superpowers Skills:** `test-driven-development`, `verification-before-completion`.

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

**Goal:** Membuat jalur batu (`Path_Batu`) benar-benar memandu dan mempercepat langkah arwah (+35%) melalui weighted A*, memperbaiki ekspansi grid agar melebar simetris tanpa menggeser bangunan lama, serta merapikan katalog `HudUI` menjadi 3 tab kategori.

**Rincian Pekerjaan (What This Task Does):**
- Memperbarui `GridManager.cs` agar mendukung layer jalan walkable (`IsPath(int x, int y)`), `GetAllBuildings()`, `RestoreSize(int w, int h)`, serta `Expand(int step = 2)` secara simetris (menggeser `offX`/`offY` dan indeks logis tanpa mengubah posisi world bangunan yang sudah terpasang — Review Focus #3).
- Meng-upgrade `GridPath.cs` dari BFS tak berbobot menjadi weighted A* (heuristik Manhattan; biaya langkah `0.65f` di atas jalan batu vs `1.0f` di rumput) dan menambahkan bonus kecepatan `1.35x` di `Visitor.cs` saat melintasi ubin jalan.
- Mengelompokkan katalog bangunan di `HudUI.cs` ke dalam 3 tab (`Esensial`, `Dekorasi`, `Jalan & Lampu`) dengan gaya `true-black-flat`, serta mendaftarkan `Buildable_PathBatu` dan `Buildable_LampionGantung` di `GameplayDemo.unity`.

**Tools, MCP & Skills Used:**
- **Unity MCP (`unityMCP`):** `manage_script`, `manage_ui`, `manage_scene`, `run_tests`, `read_console`.
- **Unity Official Skills (`using-unity`):** `create-ui`.
- **Design & Reference:** `figma_figma` (`get_design_context` untuk drawer 3-tab), `design-taste-frontend`.
- **Superpowers Skills:** `test-driven-development`, `verification-before-completion`.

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

## Phase 3–4 — Save/Load JSON, QA Otomatis & Clean Release Build (`PENDING`)

### Phase 3–4 Flowchart

```mermaid
%% Phase 3-4: JSON Save/Load, Automated QA Suite, and Clean Release Build (PENDING)
flowchart TB
    P3_IN["Input: Complete Core Gameplay & UI from Phase 2"]

    subgraph T9_DEV["Task 9A: JSON SaveManager & UI Wiring"]
        T9_TDD["Write SaveManager Round-Trip & Corrupt/Missing File Tests (Review Focus #4)"]
        T9_SAVE["Implement SaveManager.cs (pasar_save.json) + CurrencyManager.LoadState"]
        T9_UI["Wire MainMenuUI (Lanjutkan) & HudUI (Simpan + AutoSave on Milestone)"]
        T9_TDD --> T9_SAVE --> T9_UI
    end

    subgraph T9_REL["Task 9B: QA Gate & StandaloneWindows64 Build"]
        T9_SUITE{"Full EditMode Test Suite PASS & 0 Console Errors"}
        T9_BUILD["unityMCP manage_build -> Build/PasarSpiritual.exe"]
        T9_VERIFY["Verify globalgamemanagers (level0=MainMenu, level1=GameplayDemo) & Zero DiagProbe"]
        T9_QA["End-to-End Playtest & craft-game-floors Rubric (>= 8/10)"]
        T9_SUITE -->|"PASS"| T9_BUILD --> T9_VERIFY --> T9_QA
    end

    P3_SHIP["UAS Submission Ready: Clean PasarSpiritual.exe"]

    P3_IN --> T9_TDD
    T9_UI --> T9_SUITE
    T9_QA --> P3_SHIP
```

---

### Task 9: Basic JSON `SaveManager`, End-to-End QA & Clean StandaloneWindows64 Build

**Goal:** Menyediakan sistem simpan/muat berbasis JSON yang tahan terhadap file rusak/kosong, memverifikasi seluruh suite EditMode dengan 0 error, serta menghasilkan build final `Build/PasarSpiritual.exe` yang bersih dan siap dikumpulkan untuk UAS (skor ≥ 8/10 pada `craft-game-floors`).

**Rincian Pekerjaan (What This Task Does):**
- Mengimplementasikan `SaveManager.cs` dengan `JsonUtility` ke `Application.persistentDataPath/pasar_save.json` untuk menyimpan `gridWidth`, `gridHeight`, `energy`, `reputation`, `milestone`, `served`, dan daftar bangunan (`buildingId`, `cellX`, `cellY`, `yaw`, `level`), serta menangani file hilang/kosong/JSON rusak tanpa melempar exception (Review Focus #4).
- Menambahkan `CurrencyManager.LoadState(...)`, tombol `Simpan` + toast feedback di `HudUI.cs`, auto-save saat mencapai milestone menang, dan mengaktifkan tombol `Lanjutkan` di `MainMenuUI.cs` hanya ketika `SaveManager.HasValidSave()` bernilai `true`.
- Menjalankan seluruh suite EditMode (`unityMCP` `run_tests`), memverifikasi 0 error di `read_console`, lalu membangun `Build/PasarSpiritual.exe` via `manage_build`.
- Memverifikasi `globalgamemanagers` memuat `level0` (`MainMenu`) dan `level1` (`GameplayDemo`) tanpa output `DiagProbe`, serta melakukan playtest end-to-end (`MainMenu → GameplayDemo → Place/Upgrade/Save → Win/Menu → Lanjutkan → Quit`) dengan rubrik `craft-game-floors` (Review Focus #5).

**Tools, MCP & Skills Used:**
- **Unity MCP (`unityMCP`):** `manage_script`, `manage_ui`, `run_tests`, `read_console`, `manage_build`.
- **Unity Official Skills (`using-unity`):** `craft-game-floors` (rubrik QA ≥ 8/10).
- **Superpowers Skills:** `test-driven-development`, `verification-before-completion`, `finishing-a-development-branch`.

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
