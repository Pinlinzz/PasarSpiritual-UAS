# PasarSpiritual Phase 5 — Oboro Enhancement Pack Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (Native) to implement this plan task-by-task.

**Goal:** Menggabungkan **Paket A (Asset Pack & Visual Clarity)**, **Paket B (Cozy Spirit & Pond/Gazebo Loop)**, **Paket C (Time-of-Day Dial Pagi → Malam)**, dan **Task 13 (UI ala *Oboro no Ichi*: Slide Bar + Thumbnail Bangunan + Search + Dock)** ke dalam `PasarSpiritual`.

**Tech Stack:** Unity `6000.6.0f1` (Built-in RP, C#), Blender 5.2 CLI, `unityMCP`, `com.unity.test-framework`.

## Phase 5 Flowchart

```mermaid
%% Phase 5: Oboro Enhancement Pack (A -> B -> C -> UI Overhaul)
flowchart TB
    T10["Task 10 (Paket A): Export 8 .blend + Ikon Stan + Lampu di Path_Batu"] --> T11["Task 11 (Paket B): Roh Singgah di Kolam/Gazebo + Klik Bubble Bonus"]
    T11 --> T12["Task 12 (Paket C): TimeOfDayController + Dial Pagi-Malam di HUD"]
    T12 --> T13["Task 13: Oboro-Style UI (Slide Bar + Thumbnail Bangunan + Search + Dock)"]
    T13 --> T14["Task 14: Native Juice (Bounce), Wireframe Highlight, Fireworks VFX"]
    T14 --> T15["Task 15: Fluid Bounds Placement + Edge Snap + Locked Area Fog"]
    T15 --> T16["Task 16: Niwa-Style Center Pop-Up Build UI + Figma Design Sync"]
    T16 --> T17["Task 17: Oboro-Style Market Level XP & Tiered Building Unlocks"]
    T17 --> GATE{"run_tests (EditMode PASS) & git push"}
```

---

### Task 10 (Paket A): Export 8 `.blend` Assets, Floating Stall Icons & Lights on `Path_Batu`

**Goal:** Memperkaya variasi bangunan/alam dari `Asset_Blender/`, memudahkan identifikasi stan saat zoom-out, dan mengizinkan lampu dipasang di atas jalan batu.

**Files:**
- Source: `Asset_Blender/{Gerbang_Masuk,Candi_Mini,Tiang_Lampu_Batu,Pohon_Beringin,Pohon_Sakura,Lumbung,Roh_Leluhur,Roh_Pedagang}.blend`
- Create: `PasarSpiritual/Assets/Models/*.fbx`, `PasarSpiritual/Assets/Prefabs/Buildable_*.prefab`
- Modify: `PasarSpiritual/Assets/Scripts/Core/GridManager.cs`, `PasarSpiritual/Assets/Scripts/Buildings/Building.cs`, `PasarSpiritual/Assets/Scripts/Buildings/ProductionBuilding.cs`.

- [ ] **Step 1:** Export 8 `.blend` via Blender 5.2 CLI (`1u = 1m`, pivot bawah-tengah, `importCameras: 0`) dan buat prefab `scale = 1.0`.
- [ ] **Step 2:** Tambah `allowOnPath` di `Building.cs` & `GridManager.CanPlace` + EditMode test `GridManager_AllowsLampOnStonePath()`.
- [ ] **Step 3:** Tambah floating icon/badge (`Sesaji`, `Batik`, `Dupa`) di atas `ProductionBuilding`.
- [ ] **Step 4:** Jalankan `run_tests(mode="EditMode")` → PASS, lalu commit.

---

### Task 11 (Paket B): Cozy Spirit Pond/Gazebo Linger & Clickable Speech Bonus

**Goal:** Membuat pasar terasa lebih hidup dengan roh yang singgah di `KolamAir`/`Gazebo` dan interaksi klik `SpiritSpeechBubbleUI` yang memberi bonus energi + sparkle.

**Files:**
- Modify: `PasarSpiritual/Assets/Scripts/NPC/Visitor.cs`, `PasarSpiritual/Assets/Scripts/UI/SpiritSpeechBubbleUI.cs`
- Test: `PasarSpiritual/Assets/Editor/Tests/PasarCoreTests.cs` (`SpiritSpeechBubble_ClickReward_RespectsCooldown`)

- [ ] **Step 1:** Tulis EditMode test `SpiritSpeechBubble_ClickReward_RespectsCooldown()` (RED).
- [ ] **Step 2:** Implementasi cooldown & reward `+2 Energi` di `SpiritSpeechBubbleUI.cs` + linger spot di `Visitor.cs` (GREEN).
- [ ] **Step 3:** Jalankan `run_tests(mode="EditMode")` → PASS, lalu commit.

---

### Task 12 (Paket C): Time-of-Day Dial (Pagi → Malam)

**Goal:** Memberi kontrol waktu **Pagi → Siang → Senja → Malam** (dengan opsi Lock) di HUD agar pemain bisa menikmati suasana pasar di berbagai waktu tanpa membuat malam terlalu gelap.

**Files:**
- Create: `PasarSpiritual/Assets/Scripts/Core/TimeOfDayController.cs`
- Modify: `PasarSpiritual/Assets/Scripts/UI/HudUI.cs`
- Test: `PasarSpiritual/Assets/Editor/Tests/PasarCoreTests.cs` (`TimeOfDayController_CyclesPhasesAndRespectsLock`)

- [ ] **Step 1:** Tulis EditMode test `TimeOfDayController_CyclesPhasesAndRespectsLock()` (RED).
- [ ] **Step 2:** Implementasi `TimeOfDayController.cs` dan tombol dial di `HudUI.cs` (GREEN).
- [ ] **Step 3:** Jalankan `run_tests(mode="EditMode")` → PASS, lalu commit.

---

### Task 13: *Oboro no Ichi*-Style Build Slide Bar, Thumbnail Bangunan & HUD Overhaul

**Goal:** Mengubah UI pembelian bangunan dan HUD agar terasa seperti *Oboro no Ichi*: **horizontal slide bar / ScrollRect** di bawah layar berisi kartu **thumbnail gambar bangunan** + harga, tab kategori (`Semua` / `Esensial` / `Dekorasi` / `Jalan & Lampu`), **Search bar**, dan 4-icon dock.

**Files:**
- Create: `PasarSpiritual/Assets/Editor/ThumbnailGenerator.cs` (generate `Assets/Resources/Thumbnails/*.png` dari `AssetPreview.GetAssetPreview` setiap prefab katalog)
- Modify: `PasarSpiritual/Assets/Scripts/UI/HudUI.cs` (horizontal `ScrollRect` slide bar + kartu thumbnail + filter kategori + `InputField` search)
- Test: `PasarSpiritual/Assets/Editor/Tests/PasarCoreTests.cs` (`HudUI_CatalogFilter_MatchesCategoryAndSearch`)

- [ ] **Step 1:** Generate thumbnail PNG untuk semua prefab katalog ke `Assets/Resources/Thumbnails/` via `ThumbnailGenerator.cs`.
- [ ] **Step 2:** Tulis EditMode test `HudUI_CatalogFilter_MatchesCategoryAndSearch()` (RED).
- [ ] **Step 3:** Implementasi horizontal slide bar + kartu thumbnail + filter kategori/search di `HudUI.cs` (GREEN).
- [ ] **Step 4:** Jalankan `run_tests(mode="EditMode")` → PASS, commit & push ke `main`.

---

### Task 17: *Oboro no Ichi*-Style Market Level XP & Tiered Building Unlocks

**Goal:** Menambahkan sistem **Market Level & XP Bar** ala *Oboro no Ichi* ke `PasarSpiritual`: setiap transaksi roh memberi **Energi + Market XP**, mengisi bar level di kiri-atas HUD, dan saat **Level Up** otomatis membuka bangunan/dekorasi baru di katalog (`unlockLevel` per item di `BuildingPlacer.Def`).

**Files:**
- Modify: `PasarSpiritual/Assets/Scripts/Core/CurrencyManager.cs` (tambah `MarketLevel`, `MarketXp`, `XpToNextLevel`, `AddXp(int amount)`)
- Modify: `PasarSpiritual/Assets/Scripts/Buildings/BuildingPlacer.cs` (tambah `public int unlockLevel = 1;` pada `BuildingPlacer.Def`)
- Modify: `PasarSpiritual/Assets/Scripts/UI/HudUI.cs` (tampilkan `Lv N` + XP bar di kiri-atas & kunci/label `Lv N` pada item katalog yang belum terbuka)
- Test: `PasarSpiritual/Assets/Editor/Tests/PasarCoreTests.cs` (`CurrencyManager_AddXp_LevelsUpAndCarriesOverflow`)

- [ ] **Step 1:** Tulis EditMode test `CurrencyManager_AddXp_LevelsUpAndCarriesOverflow()` (RED).
- [ ] **Step 2:** Implementasi `MarketLevel` + `AddXp` di `CurrencyManager.cs`, `unlockLevel` di `BuildingPlacer.Def`, dan tampilan level/lock di `HudUI.cs` (GREEN).
- [ ] **Step 3:** Jalankan `run_tests(mode="EditMode")` → PASS, commit & push ke `main`.

---

### Task 14: Native *Oboro no Ichi* Juice, Selection Wireframe & Fireworks VFX (Built-in RP)

**Goal:** Mengimplementasikan ulang efek visual & *game feel* kunci dari *Oboro no Ichi Demo* secara native di C# (Built-in RP, tanpa plugin berbayar): animasi *pop-in / bounce* saat taruh/upgrade bangunan (`DOTween`-style), kotak wireframe emas saat seleksi (`OutlineFx`-style), dan `ParticleSystem` kembang api malam/milestone (`OccaSoftware.Fireworks`-style). *(Catatan: Bloom/Frosted-Glass Blur ala URP opsional jika nanti migrasi ke URP.)*

**Files:**
- Create: `PasarSpiritual/Assets/Scripts/Core/TweenJuice.cs` (coroutine `AnimationCurve` untuk *pop-in/bounce* & *slide* UI)
- Create: `PasarSpiritual/Assets/Prefabs/VFX/VFX_Fireworks.prefab` (`ParticleSystem` kembang api warna-warni saat malam/milestone)
- Modify: `PasarSpiritual/Assets/Scripts/UI/StallUpgradeCardUI.cs` (tambah `LineRenderer` golden wireframe bounding box di sekitar stan terpilih)
- Modify: `PasarSpiritual/Assets/Scripts/Buildings/BuildingPlacer.cs` (picu `TweenJuice.PopIn` saat taruh bangunan)
- Test: `PasarSpiritual/Assets/Editor/Tests/PasarCoreTests.cs` (`TweenJuice_PopInCurve_StartsAtZeroAndEndsAtOne`)

- [ ] **Step 1:** Tulis EditMode test `TweenJuice_PopInCurve_StartsAtZeroAndEndsAtOne()` (RED).
- [ ] **Step 2:** Implementasi `TweenJuice.cs`, `LineRenderer` golden wireframe di `StallUpgradeCardUI.cs`, dan `VFX_Fireworks.prefab` (GREEN).
- [ ] **Step 3:** Jalankan `run_tests(mode="EditMode")` → PASS, commit & push ke `main`.

---

### Task 16: *Niwa*-Inspired Center Pop-Up Building UI & Figma Design Sync

**Goal:** Mendesain ulang pop-up pembelian bangunan di Figma (`e5YgsEkmDu2IeofJHmoZUM`) dan mengimplementasikannya di `HudUI.cs` dengan gaya **Niwa** (*center-bottom floating dark-glass pop-up*, grid **4×2 thumbnail 3D isometrik**, tab kategori `Esensial / Dekorasi / Jalan & Lampu`, footer hint `Klik pasang · T putar`, dan bottom pill bar yang ringkas) agar selaras dengan HUD manajemen ala *Oboro no Ichi*.

**Tools & MCP:** `figma_figma` (`get_design_context`, `generate_figma_design` / `use_figma`), `ThumbnailGenerator.cs` (`Assets/Resources/Thumbnails/`), `HudUI.cs`.

**Files:**
- Figma: File `e5YgsEkmDu2IeofJHmoZUM` — frame baru `"05 Niwa-Oboro Build Popup"` (pill bar bawah + pop-up 4×2 grid thumbnail + footer hint).
- Modify: `PasarSpiritual/Assets/Scripts/UI/HudUI.cs` (layout pop-up center-bottom 4×2 grid thumbnail + footer hint bar + bottom pill bar).
- Test: `PasarSpiritual/Assets/Editor/Tests/PasarCoreTests.cs` (`HudUI_CatalogFilter_MatchesCategoryAndSearch`).

- [ ] **Step 1:** Buat/update frame UI `"05 Niwa-Oboro Build Popup"` di Figma (`e5YgsEkmDu2IeofJHmoZUM`) sebagai acuan visual.
- [ ] **Step 2:** Pastikan `ThumbnailGenerator` sudah menghasilkan PNG thumbnail 3D untuk semua item katalog di `Assets/Resources/Thumbnails/`.
- [ ] **Step 3:** Implementasikan pop-up center-bottom 4×2 grid thumbnail + footer hint di `HudUI.cs` sesuai desain Figma.
- [ ] **Step 4:** Jalankan `run_tests(mode="EditMode")` → PASS, commit & push ke `main`.

---

### Task 17: *Oboro no Ichi*-Style Market Level XP & Tiered Building Unlocks

**Goal:** Menambahkan sistem **Market Level & XP Bar** ala *Oboro no Ichi* ke `PasarSpiritual`: setiap transaksi roh memberi **Energi + Market XP**, mengisi bar level di kiri-atas HUD, dan saat **Level Up** otomatis membuka bangunan/dekorasi baru di katalog (`unlockLevel` per item di `BuildingPlacer.Def`).

**Files:**
- Modify: `PasarSpiritual/Assets/Scripts/Core/CurrencyManager.cs` (tambah `MarketLevel`, `MarketXp`, `XpToNextLevel`, `AddXp(int amount)`)
- Modify: `PasarSpiritual/Assets/Scripts/Buildings/BuildingPlacer.cs` (tambah `public int unlockLevel = 1;` pada `BuildingPlacer.Def`)
- Modify: `PasarSpiritual/Assets/Scripts/UI/HudUI.cs` (tampilkan `Lv N` + XP bar di kiri-atas & kunci/label `Lv N` pada item katalog yang belum terbuka)
- Test: `PasarSpiritual/Assets/Editor/Tests/PasarCoreTests.cs` (`CurrencyManager_AddXp_LevelsUpAndCarriesOverflow`)

- [ ] **Step 1:** Tulis EditMode test `CurrencyManager_AddXp_LevelsUpAndCarriesOverflow()` (RED).
- [ ] **Step 2:** Implementasi `MarketLevel` + `AddXp` di `CurrencyManager.cs`, `unlockLevel` di `BuildingPlacer.Def`, dan tampilan level/lock di `HudUI.cs` (GREEN).
- [ ] **Step 3:** Jalankan `run_tests(mode="EditMode")` → PASS, commit & push ke `main`.

---

### Task 15: Fluid Bounds-Based Placement, Edge Snapping & Locked Area Fog

**Goal:** Menghilangkan kesan kaku dari `tileSize = 2f` agar bangunan bisa ditempatkan secara **fluid & nempel rapat** seperti *Oboro no Ichi* (menggunakan *bounds overlap* + *micro-snap `0.25m`* + *edge-snap*), sekaligus menambahkan **kabut pembatas (`LockedAreaFog`)** yang menandai area terkunci di luar lahan aktif dan otomatis mundur saat pemain memperluas lahan (`Perluas 40`).

**Files:**
- Create: `PasarSpiritual/Assets/Scripts/World/LockedAreaFog.cs` (4 panel/partikel kabut di sisi Utara/Selatan/Timur/Barat luar batas `GridManager` aktif + update otomatis saat `Expand()`)
- Modify: `PasarSpiritual/Assets/Scripts/Core/GridManager.cs` (tambah `CanPlaceBounds(Bounds b, Building ignore)` & event `OnGridExpanded`)
- Modify: `PasarSpiritual/Assets/Scripts/Buildings/BuildingPlacer.cs` (micro-snap `0.25m`, edge-snap `< 0.35m` ke sisi bangunan terdekat, dan validasi `CanPlaceBounds`)
- Test: `PasarSpiritual/Assets/Editor/Tests/PasarCoreTests.cs` (`GridManager_CanPlaceBounds_AllowsFlushAdjacentPlacement`, `LockedAreaFog_UpdatesBoundsOnExpand`)

- [ ] **Step 1:** Tulis EditMode tests `GridManager_CanPlaceBounds_AllowsFlushAdjacentPlacement()` & `LockedAreaFog_UpdatesBoundsOnExpand()` (RED).
- [ ] **Step 2:** Implementasi `CanPlaceBounds` + `OnGridExpanded` di `GridManager.cs`, `LockedAreaFog.cs`, dan micro-snap/edge-snap di `BuildingPlacer.cs` (GREEN).
- [ ] **Step 3:** Jalankan `run_tests(mode="EditMode")` → PASS, commit & push ke `main`.

---

### Task 16: *Niwa*-Inspired Center Pop-Up Building UI & Figma Design Sync

**Goal:** Mendesain ulang pop-up pembelian bangunan di Figma (`e5YgsEkmDu2IeofJHmoZUM`) dan mengimplementasikannya di `HudUI.cs` dengan gaya **Niwa** (*center-bottom floating dark-glass pop-up*, grid **4×2 thumbnail 3D isometrik**, tab kategori `Esensial / Dekorasi / Jalan & Lampu`, footer hint `Klik pasang · T putar`, dan bottom pill bar yang ringkas) agar selaras dengan HUD manajemen ala *Oboro no Ichi*.

**Tools & MCP:** `figma_figma` (`get_design_context`, `generate_figma_design` / `use_figma`), `ThumbnailGenerator.cs` (`Assets/Resources/Thumbnails/`), `HudUI.cs`.

**Files:**
- Figma: File `e5YgsEkmDu2IeofJHmoZUM` — frame baru `"05 Niwa-Oboro Build Popup"` (pill bar bawah + pop-up 4×2 grid thumbnail + footer hint).
- Modify: `PasarSpiritual/Assets/Scripts/UI/HudUI.cs` (layout pop-up center-bottom 4×2 grid thumbnail + footer hint bar + bottom pill bar).
- Test: `PasarSpiritual/Assets/Editor/Tests/PasarCoreTests.cs` (`HudUI_CatalogFilter_MatchesCategoryAndSearch`).

- [ ] **Step 1:** Buat/update frame UI `"05 Niwa-Oboro Build Popup"` di Figma (`e5YgsEkmDu2IeofJHmoZUM`) sebagai acuan visual.
- [ ] **Step 2:** Pastikan `ThumbnailGenerator` sudah menghasilkan PNG thumbnail 3D untuk semua item katalog di `Assets/Resources/Thumbnails/`.
- [ ] **Step 3:** Implementasikan pop-up center-bottom 4×2 grid thumbnail + footer hint di `HudUI.cs` sesuai desain Figma.
- [ ] **Step 4:** Jalankan `run_tests(mode="EditMode")` → PASS, commit & push ke `main`.

---

### Task 17: *Oboro no Ichi*-Style Market Level XP & Tiered Building Unlocks

**Goal:** Menambahkan sistem **Market Level & XP Bar** ala *Oboro no Ichi* ke `PasarSpiritual`: setiap transaksi roh memberi **Energi + Market XP**, mengisi bar level di kiri-atas HUD, dan saat **Level Up** otomatis membuka bangunan/dekorasi baru di katalog (`unlockLevel` per item di `BuildingPlacer.Def`).

**Files:**
- Modify: `PasarSpiritual/Assets/Scripts/Core/CurrencyManager.cs` (tambah `MarketLevel`, `MarketXp`, `XpToNextLevel`, `AddXp(int amount)`)
- Modify: `PasarSpiritual/Assets/Scripts/Buildings/BuildingPlacer.cs` (tambah `public int unlockLevel = 1;` pada `BuildingPlacer.Def`)
- Modify: `PasarSpiritual/Assets/Scripts/UI/HudUI.cs` (tampilkan `Lv N` + XP bar di kiri-atas & kunci/label `Lv N` pada item katalog yang belum terbuka)
- Test: `PasarSpiritual/Assets/Editor/Tests/PasarCoreTests.cs` (`CurrencyManager_AddXp_LevelsUpAndCarriesOverflow`)

- [ ] **Step 1:** Tulis EditMode test `CurrencyManager_AddXp_LevelsUpAndCarriesOverflow()` (RED).
- [ ] **Step 2:** Implementasi `MarketLevel` + `AddXp` di `CurrencyManager.cs`, `unlockLevel` di `BuildingPlacer.Def`, dan tampilan level/lock di `HudUI.cs` (GREEN).
- [ ] **Step 3:** Jalankan `run_tests(mode="EditMode")` → PASS, commit & push ke `main`.
