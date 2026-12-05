# PasarSpiritual — Detailed Execution Roadmap (Phase 0.5 – Phase 4)

> **Untuk Agen & Engineer Eksekutor:** Gunakan `superpowers:subagent-driven-development` (direkomendasikan) atau `superpowers:executing-plans` bersama `using-unity` (`craft-game-floors`, `test-driven-development`, `verification-before-completion`) untuk mengeksekusi roadmap ini tugas demi tugas. Jangan memodifikasi aset/kode tanpa membaca file target dan memverifikasi hasil test (`run_tests` + `read_console`).

**Goal:** Mengubah vertical slice Phase 0 `PasarSpiritual` menjadi game cozy spiritual town-builder ala *Oboro no Ichi* yang utuh, berkarakter Nusantara, teruji otomatis, dan siap rilis (`PasarSpiritual/Build/PasarSpiritual.exe`) melalui penambahan resource 3D terstruktur (**Phase 0.5: Tasks R1–R3**) serta pengembangan fitur lengkap (**Phases 1–4: Tasks 3–14**).

**Architecture:** Dibangun secara inkremental di atas arsitektur singleton `MonoBehaviour` yang sudah stabil di Phase 0 (`GameSession`, `CurrencyManager`, `GridManager`, `BuildingPlacer`, `VisitorSpawner`, `HudUI`, `UIKit`), dengan tetap mendukung alur **Blender (`blender_bridge`) Normalization Gate** (`1u = 1m`, pivot bawah-tengah, `Apply All Transforms`, `scale = 1.0`, `importCameras = 0`, `importLights = 0`). Penambahan UI tetap menjaga konsistensi desain *true-black flat* + kaca transparan (`UIKit.cs`), sedangkan peningkatan grafis mempertimbangkan transisi terukur dari **Built-in Render Pipeline** ke **URP** (untuk Bloom & Tilt-Shift DOF ala *Oboro no Ichi*) atau fallback Built-in yang aman.

**Tech Stack:**
- **Engine:** Unity `6000.6.0f1 (f7f8ed4d1e24)`
- **Render Pipeline Baseline:** Built-in Render Pipeline (`m_CustomRenderPipeline: {fileID: 0}` — opsi migrasi ke URP dibahas di Task 5)
- **Installed Packages:** `com.unity.ugui` (`2.6.0`), `com.unity.test-framework` (`1.4.5`), `com.coplaydev.unity-mcp`, `com.unity.ide.rider` (`3.0.38`), `com.unity.ide.visualstudio` (`2.0.26`)
- **Asset & Design Pipeline:** 42 file `.blend` di `Asset_Blender/`, Blender 5.2 + `blender-mcp` (`unityMCP` `blender_bridge`), Mixamo (gratis), audio CC0 (Gamelan + SFX), referensi visual `Referensi_oboro/` (8 screenshot *Oboro no Ichi*), dan pola MIT `MengTo/Skills`.

**Spec & Baseline Referensi:**
- Master Plan: `C:\Users\Vincent\.gemini\antigravity\brain\6200e2b3-a534-4d21-b05b-322ad22a2a71\pasar_spiritual_master_plan.md`
- UAS Plan (Phase 0): `docs/superpowers/plans/2026-12-03-pasar-spiritual-uas-plan.md` `[Sudah Ada]`
- Audit Aset & Kode Terverifikasi: `Asset_Blender/` (42 `.blend`) & `PasarSpiritual/Assets/` (26 `.cs`, 23 `.prefab`, 19 `.fbx`, 3 custom `.unity`)

---

## 1. Status Baseline Saat Ini (Phase 0 Selesai di `HEAD`)

Berdasarkan audit langsung terhadap repository `c:\Users\Vincent\IT Project\GameDev`, **Phase 0 (Tasks 1–2 dari UAS Plan)** sudah **selesai dan ter-commit** pada `HEAD`:

| Item Baseline | Kondisi Terverifikasi di `HEAD` | Bukti / Lokasi File |
|---|---|---|
| **Git Commits Phase 0** | `dfce30d` (Build Settings, `DiagProbe` guard & strip, `MainMenuUI` copy, Test Framework) & `b3a88e2` (5 hero `.blend` export & normalisasi skala `1.0`) | `git log -n 3` (`3691f94` → `dfce30d` → `b3a88e2`) |
| **Build Settings** | Index 0: `MainMenu.unity` (enabled), Index 1: `GameplayDemo.unity` (enabled) | `PasarSpiritual/ProjectSettings/EditorBuildSettings.asset` `[Sudah Ada]` |
| **EditMode Tests** | 4 test lulus (`BuildSettings_IncludesMainMenuFirst`, `GameplayDemo_HasNoDiagProbeComponent`, `HeroBlendModels_ExportedWithoutCameras`, `CatalogPrefabs_HaveUnitScaleAndStandSesajiModel`) | `PasarSpiritual/Assets/Editor/Tests/PasarCoreTests.cs` `[Sudah Ada]` |
| **Scripts & Scenes** | 26 `.cs` (global namespace, 0 `.asmdef`), 23 `.prefab`, 3 custom `.unity` (`MainMenu`, `GameplayDemo`, `GridTest`), 4 `.mat`, 1 `NPC.controller` | `PasarSpiritual/Assets/Scripts/`, `Prefabs/`, `Scenes/` `[Sudah Ada]` |
| **3D Models (FBX)** | 19 `.fbx` di `Assets/Models/` (`Kolam_Air`, `Lampion_Gantung`, `Path_Batu`, `Prop_Dupa_Stick`, `Stand_Sesaji` + 14 model lama) | `PasarSpiritual/Assets/Models/` `[Sudah Ada]` |

### Kendala Arsitektural Kritis yang Ditemukan saat Audit (Wajib Ditangani di Plan Ini)

1. **Inline `BuildingPlacer.Def[]` di Scene:** `PasarSpiritual/Assets/Scripts/Buildings/BuildingPlacer.cs` `[Sudah Ada]` menyimpan katalog di `Def[] catalog` yang diserialisasi langsung dalam `PasarSpiritual/Assets/Scenes/GameplayDemo.unity` `[Sudah Ada]`, dan `Place()` menambahkan `Building`/`ProductionBuilding`/`Gate` secara dinamis saat runtime (belum memakai `ScriptableObject` `BuildingData`).
2. **Batas Kapasitas `HudUI.BuildCatalog()` (Maksimal 9 Baris):** Di `PasarSpiritual/Assets/Scripts/UI/HudUI.cs` `[Sudah Ada]` (baris 202–236), panel katalog berukuran tetap `540x660` dengan posisi baris `y = 74 + i * 58f` dan footer di `y = 622`. Saat ini sudah terisi 9 item (`y` baris ke-9 = `538`; baris ke-10 = `596` akan bertabrakan dengan footer `622`). **Menambahkan 4 prefab yang belum terpakai atau item Phase 2 akan mematahkan UI bila `ScrollRect` + tab kategori tidak dipasang terlebih dahulu.**
3. **Polusi FBX (`importCameras=1` & `importLights=1` pada 13/19 FBX):** Hanya 6 model (`Kolam_Air.fbx`, `Lampion_Gantung.fbx`, `Path_Batu.fbx`, `Prop_Dupa_Stick.fbx`, `Stand_Sesaji.fbx`, `Terrain_Custom.fbx`) yang bersih (`cam=0, light=0`). **13 FBX lainnya masih mengimpor kamera & lampu bawaan Blender** (`Bamboo_Poly.fbx`, `Candi_Bentar.fbx`, `Cart.fbx`, `Gazebo.fbx`, `Hut.fbx`, `Market_Stand.fbx`, `Nature_Terrain.fbx`, `Pagar.fbx`, `Path_Jalan.fbx`, `Pendopo_Kecil.fbx`, `StreetLamps.fbx`, `Sumur.fbx`, `Warung_Kerajinan.fbx`).
4. **Missing `AudioListener` & Zero Audio Pipeline:** `MainMenu.unity` dan `GridTest.unity` punya `AudioListener`, tetapi `Main Camera` di `GameplayDemo.unity` **tidak memiliki `AudioListener`**. Folder `PasarSpiritual/Assets/Audio/` belum ada sama sekali (`0` clip, `0` mixer).
5. **Prefab Siap Pakai yang Belum Terpasang:**
   - 4 prefab `Buildable_*` sudah ada tetapi belum masuk `BuildingPlacer.catalog`: `Buildable_KolamAir.prefab`, `Buildable_LampionGantung.prefab`, `Buildable_PathBatu.prefab`, `Buildable_WarungDupa.prefab` (catatan: `Buildable_WarungDupa.prefab` saat ini hanya berisi `Prop_Dupa_Stick.fbx`, bukan stan lengkap).
   - 3 prefab `NPC_Merchant_*` (`NPC_Merchant_Chef.prefab`, `NPC_Merchant_Farmer.prefab`, `NPC_Merchant_Wizard.prefab`) belum masuk `VisitorSpawner` dan masih memakai `Visitor.cs`.
   - 2 roh utama Nusantara (`Asset_Blender/Roh_Leluhur.blend` & `Asset_Blender/Roh_Pedagang.blend`) **belum diexport/rig ke Unity**; `VisitorSpawner.visitorPrefabs` masih memakai 6 karakter generik `VoxelCharacterCollection`.
6. **Paket UPM yang Belum Terpasang & Pengaruhnya ke MCP Tools:** `manifest.json` **tidak memiliki** `com.unity.textmeshpro`, `com.unity.render-pipelines.universal`, `com.unity.ai.navigation`, `com.unity.probuilder`, `com.unity.cinemachine`, atau `com.unity.inputsystem`. Artinya:
   - `unityMCP` `manage_ui` (UI Toolkit) tidak mengubah UI uGUI saat ini (`UIKit.cs` + `LegacyRuntime.ttf`); edit UI dilakukan lewat C# (`apply_text_edits` / `script_apply_edits`).
   - `unityMCP` `manage_graphics` (fitur Volume/Post-Processing URP) butuh instalasi URP terlebih dahulu; untuk Built-in RP gunakan `Light`, `RenderSettings`, dan `manage_material`.
   - `unityMCP` `manage_probuilder` butuh instalasi `com.unity.probuilder` jika digunakan.
   - `unityMCP` `generate_model` / `generate_image` / `generate_audio` / `import_model` memerlukan API key BYOK eksternal (dihindari demi menjaga **pipeline 100% gratis**).
7. **Working Tree Hygiene:** Terdapat `PasarSpiritual/Assets/Editor/Tests.meta` untracked yang perlu dirapikan saat Phase 4 (atau di awal R1) tanpa menyentuh test yang berjalan.

### Global Constraints & Review Focus (Kontrak Lintas Phase)

- **Pipeline 100% Gratis:** Mengutamakan 42 `.blend` di `Asset_Blender/`, `blender_bridge`, Mixamo, dan audio CC0 (tanpa Tripo/Meshy/fal.ai berbayar).
- **Standar Normalisasi Aset 3D:** `1 Blender unit = 1 meter`, pivot di **bottom-center** (`min.y = 0`, `center.x/z = 0`), `Apply All Transforms`, `localScale = (1, 1, 1)` di prefab Unity, dan `.fbx.meta` memiliki `importCameras: 0` & `importLights: 0`.
- **Bahasa UI & Salinan Pemain:** Seluruh UI berbahasa Indonesia konsisten dengan `UIKit.cs` / `HudUI.cs` (`Energi spiritual`, `Reputasi`, `Pasar Terbuka/Tutup`, `Lanjutkan`).
- **5 Review Focus Edge Cases (Wajib Teruji di Task Pemilik & Task 13):**
  1. *Menutup pasar saat transaksi berlangsung:* Toggle `Tutup Pasar` ketika roh sedang menuju stan atau membeli tidak boleh memicu penalti `MissedSale` (`-5 Reputasi`) atau membuat roh tersangkut.
  2. *Menjual/memindah stan saat Upgrade Card aktif:* Klik kanan jual atau pindah stan ketika `StallUpgradeCardUI` & wireframe emas aktif harus menutup kartu secara bersih tanpa `MissingReferenceException`.
  3. *Ekspansi grid simetris dengan bangunan lama:* `GridManager.Expand(2)` harus menjaga posisi dunia bangunan lama tetap identik dan `GridManager.CellOf(b)` tetap valid.
  4. *Save file hilang atau rusak:* Boot `MainMenu` atau memanggil `SaveManager.TryLoad()` saat `pasar_save.json` hilang, kosong, atau JSON korup tidak boleh throw exception dan harus menonaktifkan `Lanjutkan`.
  5. *Build `.exe` & round-trip menu:* `PasarSpiritual/Build/PasarSpiritual.exe` harus mendaftarkan `MainMenu.unity` (`level0`) dan `GameplayDemo.unity` (`level1`), bebas log `DiagProbe`, dan lolos round-trip menu tanpa error.

---

## 2. Keputusan Penempatan Fase Penambahan Resource 3D (`Phase 0.5`)

### Di Mana Penambahan Resource 3D Ditempatkan?
Penambahan, rigging, dan normalisasi resource 3D ditempatkan sebagai **fase gerbang khusus bernama `Phase 0.5 — Gate Resource 3D` (Tasks R1–R3)**, tepat **SETELAH Phase 0** dan **SEBELUM Phase 1 & Phase 2**, serta dibagi menjadi dua batch:

1. **Batch A — Mandatory Resource Gate (Wajib sebelum Phase 1 & Phase 2):**
   - Membersihkan `importCameras=0/importLights=0` pada 13 FBX yang sudah ada (**Task R1**).
   - Mengekspor aset prioritas yang sudah ada di `Asset_Blender/` (`Tiang_Lampu_Batu`, `Prop_Lampion`, `Red_Lantern`, `Gerbang_Masuk`, `Candi_Mini`, `Lumbung`, `Prop_Pohon_Pot`, `Pohon_Sakura`, `Pohon_Beringin`, `Pohon_Pinus`, `Bambu_Rumpun`, `Semak`, `Batu`, `Formasi_Batu`) (**Task R1**).
   - Mengekspor dan me-rigging 2 roh utama (`Roh_Leluhur.blend`, `Roh_Pedagang.blend`) via Blender + Mixamo dengan animasi `Idle`, `Walk`, dan `Sit` (**Task R2**).
   - Membuat model 3D baru yang kritis untuk Phase 1 & Phase 2 di Blender: **`Warung_Dupa`** (stan utuh + anglo dupa menggabungkan `Prop_Dupa_Stick`), **`Bangku_Kayu`** (kursi istirahat roh ala *Oboro*), **`Lampion_Untai`** (lampu gantung tali festival), **3 prop stok visual** (`Prop_Sesaji_Tray`, `Prop_Batik_Gulung`, `Prop_Dupa_Bundle`), dan **attachment upgrade stan Lv2/Lv3** (**Task R3**).
2. **Batch B — Optional Scenic Dressing (Sebelum/Selama Phase 2 Scene Dressing & Phase 3 Horizon):**
   - Mengekspor sisa `.blend` dekoratif (`Crate`, `Crate_Carrots`, `Fruit_Crate`, `Gunung`, `Pegunungan`).
   - Membuat prop penguat atmosfer ala *Oboro no Ichi* yang tidak memblokir Phase 1: `Jembatan_Kayu` (jembatan di atas `Kolam_Air`), `Papan_Nama_Pasar`, `Umbul_Umbul` / `Penjor`, `Batu_Nisan_Prasasti`, dan `Rumah_Warga_Jawa` (skyline latar pinggir peta).

### Mengapa Ditempatkan di Phase 0.5 (Bukan di Akhir atau Di Tengah Phase 2)?
1. **Ketergantungan ke Bawah (Phase 0 Normalization Gate):** Phase 0 mengunci standar `1u = 1m`, pivot bawah-tengah, `scale = 1.0`, `importCameras = 0` di `PasarCoreTests.cs`. Semua model baru harus langsung melewati gate ini sebelum dibuat prefab-nya.
2. **Ketergantungan ke Atas oleh Phase 1 (Lighting & VFX):** Phase 1 Task 4 memasang `PointLight`, material `_EMISSION`, dan `ParticleSystem` (`VFX_IncenseSmoke` pada `Buildable_WarungDupa`, `VFX_SpiritAura` pada `NPC_RohLeluhur`/`NPC_RohPedagang`, serta lampu pada `LampuJalan`, `LampionGantung`, `Tiang_Lampu_Batu`, `Lampion_Untai`). Saat ini `Buildable_WarungDupa.prefab` hanya berisi 1 batang dupa (`Prop_Dupa_Stick.fbx`) dan roh Nusantara belum ada di Unity. Bila Phase 1 berjalan tanpa Batch A, lampu dan VFX akan ditempel ke placeholder dan harus di-rewire ulang di Phase 2.
3. **Ketergantungan ke Atas oleh Phase 2 (Gameplay Depth):** Task 6–10 membutuhkan `Bangku_Kayu` (tempat duduk roh), prop stok visual pada stan (`Prop_Sesaji_Tray`, `Prop_Batik_Gulung`, `Prop_Dupa_Bundle`), attachment upgrade Lv2/Lv3, `Roh_Leluhur`/`Roh_Pedagang`, serta `Path_Batu`/`Path_Jalan` yang sudah bersih dari kamera/lampu liar.
4. **Isolasi Risiko Jadwal (Split Batch A vs Batch B):** Memisahkan prop wajib gameplay/lighting (Batch A) dari prop scenic kota (Batch B) memastikan Phase 1 & Phase 2 tidak pernah tertahan oleh pemodelan latar kota.

### Diagram Ketergantungan Antar-Phase

```mermaid
flowchart TD
    P0["Phase 0 (Selesai di HEAD)<br/>Build Settings, DiagProbe Strip,<br/>5 Hero FBX, Unit Scale 1.0, 4 Tests"] --> R1

    subgraph P05["Phase 0.5: Gate Resource 3D (Batch A - Wajib)"]
        R1["Task R1: Cleanup 13 FBX (cam=0/light=0)<br/>+ Export Batch A .blend (Lampu, Gerbang, Pohon)"]
        R2["Task R2: Export & Mixamo Rig<br/>Roh_Leluhur & Roh_Pedagang (Idle/Walk/Sit)"]
        R3["Task R3: Model Baru Kritis<br/>Warung_Dupa, Bangku_Kayu, Lampion_Untai,<br/>Visual Stock & Lv2/Lv3 Upgrade Attachments"]
        R1 --> R2 --> R3
    end

    R3 --> P1_T3

    subgraph P1["Phase 1: Cozy Sensory Polish"]
        P1_T3["Task 3: AudioListener, AudioMixer,<br/>AudioManager, CC0 Gamelan/SFX & BGM UI"]
        P1_T4["Task 4: Lantern PointLight + Emissive,<br/>4 ParticleSystem VFX & Dusk Fog"]
        P1_T5["Task 5: Post-Processing Cozy<br/>(Bloom & Tilt-Shift DOF: Built-in vs URP)"]
        P1_T3 --> P1_T4 --> P1_T5
    end

    R3 -.->|"Batch B (Opsional Scenic:<br/>Jembatan, Papan Nama, Rumah Jawa, Gunung)"| P2_T10

    subgraph P2["Phase 2: Town-Building Depth (Oboro no Ichi)"]
        P2_T6["Task 6: HudUI ScrollRect + 3 Tab,<br/>Wire 4 Prefab + MarketState (Open/Close, 2X)"]
        P2_T7["Task 7: Decoration Appeal Aura,<br/>Bangku Istirahat & MainMenu Facts"]
        P2_T8["Task 8: Warung Dupa (Item ke-3),<br/>Visual Stock & StallUpgradeCardUI"]
        P2_T9["Task 9: Integrasi Roh Nusantara<br/>+ Duduk + SpiritSpeechBubbleUI"]
        P2_T10["Task 10: Stone Path + Weighted A*<br/>+ Symmetric Grid Expand + Batch B Dressing"]
        P2_T6 --> P2_T7 --> P2_T8 --> P2_T9 --> P2_T10
    end

    P1_T5 --> P2_T6

    subgraph P3["Phase 3: Progresi, Time Dial, Photo & Save/Load"]
        P3_T11["Task 11: Normal vs Free Mode,<br/>TimeOfDayController (Dial+Lock) & Photo Mode"]
        P3_T12["Task 12: SaveManager JSON,<br/>Simpan Manual, AutoSave & Lanjutkan"]
        P3_T11 --> P3_T12
    end

    P2_T10 --> P3_T11

    subgraph P4["Phase 4: QA Otomatis, Rubrik & Final Build"]
        P4_T13["Task 13: Suite Test EditMode + PlayMode<br/>(Pin 5 Review Focus Edge Cases)"]
        P4_T14["Task 14: 15m Playtest, Rubrik >= 8/10,<br/>Cleanup & Clean Windows .exe Build"]
        P4_T13 --> P4_T14
    end

    P3_T12 --> P4_T13
```

---

## 3. Daftar Lengkap Model 3D (Phase 1–4) & Rekonsiliasi 42 File `.blend`

### 3.1 Tabel A — Daftar Model 3D Relevan per Phase 1–4 (3 Status Terpisah)

#### A.1 Status 1: `[Sudah Ada di Unity]` (`PasarSpiritual/Assets/Models/` & `Prefabs/`)

| Model FBX (`Assets/Models/`) | Prefab (`Assets/Prefabs/`) | Status Hygiene FBX | Status Catalog `GameplayDemo` | Target Phase / Task | Catatan Tindak Lanjut |
|---|---|---|---|---|---|
| `Stand_Sesaji.fbx` | `Buildable_Stand_Sesaji.prefab` | **Bersih** (`cam=0, light=0`) | Terdaftar (`Stand Sesaji`, 15) | Phase 0.5 (R3), Phase 2 (T8) | Tambah socket visual stock (`Prop_Sesaji_Tray`) & attachment upgrade Lv2/Lv3 |
| `Warung_Kerajinan.fbx` | `Buildable_Warung_kerajinan.prefab` | **Polusi** (`cam=1, light=1`) | Terdaftar (`Warung kerajinan`, 25) | Phase 0.5 (R1, R3), Phase 2 (T8) | Set `importCameras=0, importLights=0`; tambah prop `Prop_Batik_Gulung` & upgrade Lv2/Lv3 |
| `Prop_Dupa_Stick.fbx` | `Buildable_WarungDupa.prefab` | **Bersih** (`cam=0, light=0`) | **Belum terdaftar** | Phase 0.5 (R3), Phase 1 (T4), Phase 2 (T6, T8) | Saat ini hanya 1 batang dupa; gabungkan ke `Warung_Dupa.fbx` `[Baru / Akan Dibuat]` (booth + anglo) + pasang `VFX_IncenseSmoke` |
| `Lampion_Gantung.fbx` | `Buildable_LampionGantung.prefab` | **Bersih** (`cam=0, light=0`) | **Belum terdaftar** | Phase 1 (T4), Phase 2 (T6) | Tambah `PointLight` hangat + `_EMISSION`; daftarkan ke tab `Jalan & Lampu` |
| `StreetLamps.fbx` | `Buildable_LampuJalan.prefab` | **Polusi** (`cam=1, light=1`) | Terdaftar (`Lampu Jalan`, 8) | Phase 0.5 (R1), Phase 1 (T4) | Set `cam=0/light=0`; tambah `PointLight` + `Lampu_Jalan.mat` `_EMISSION` |
| `Pendopo_Kecil.fbx` | `Buildable_Pendopo.prefab` | **Polusi** (`cam=1, light=1`) | Terdaftar (`Pendopo`, 35) | Phase 0.5 (R1), Phase 2 (T7) | Set `cam=0/light=0`; beri `appealBonus=15, appealRadius=3` |
| `Gazebo.fbx` | `Buildable_Gazebo.prefab` | **Polusi** (`cam=1, light=1`) | Terdaftar (`Gazebo`, 25) | Phase 0.5 (R1), Phase 2 (T7) | Set `cam=0/light=0`; beri `appealBonus=10, appealRadius=2` |
| `Hut.fbx` | `Buildable_Hut.prefab` | **Polusi** (`cam=1, light=1`) | Terdaftar (`Hut`, 25) | Phase 0.5 (R1), Phase 2 (T7) | Set `cam=0/light=0`; beri `appealBonus=8, appealRadius=2` |
| `Cart.fbx` | `Buildable_Cart.prefab` | **Polusi** (`cam=1, light=1`) | Terdaftar (`Cart`, 10) | Phase 0.5 (R1), Phase 2 (T7) | Set `cam=0/light=0`; beri `appealBonus=5, appealRadius=2` |
| `Sumur.fbx` | `Buildable_Sumur.prefab` | **Polusi** (`cam=1, light=1`) | Terdaftar (`Sumur`, 10) | Phase 0.5 (R1), Phase 2 (T7) | Set `cam=0/light=0`; beri `appealBonus=6, appealRadius=2` |
| `Kolam_Air.fbx` | `Buildable_KolamAir.prefab` | **Bersih** (`cam=0, light=0`) | **Belum terdaftar** | Phase 1 (T5), Phase 2 (T6, T7) | Beri material air reflektif/specular + `appealBonus=12, appealRadius=3` + masuk tab `Dekorasi` |
| `Candi_Bentar.fbx` | `Buildable_Monumen_Teleport_Pengunjung.prefab` | **Polusi** (`cam=1, light=1`) | Terdaftar (gate=1, 35) | Phase 0.5 (R1), Phase 2 (T9) | Set `cam=0/light=0`; titik spawn roh Nusantara (`Gate.cs`) |
| `Path_Batu.fbx` | `Buildable_PathBatu.prefab` | **Bersih** (`cam=0, light=0`) | **Belum terdaftar** | Phase 2 (T6, T10) | Daftarkan di tab `Jalan & Lampu`; aktifkan `isWalkablePath = true` + weighted A* |
| `Path_Jalan.fbx` | `[Belum Ada / Akan Dibuat]` (`Buildable_PathJalan.prefab`) | **Polusi** (`cam=1, light=1`) | **Belum terdaftar** | Phase 0.5 (R1), Phase 2 (T10) | Set `cam=0/light=0`; buat prefab varian jalan batu alternatif |
| `Pagar.fbx` | `[Belum Ada / Akan Dibuat]` (`Buildable_Pagar.prefab`) | **Polusi** (`cam=1, light=1`) | **Belum terdaftar** | Phase 0.5 (R1), Phase 2 (T7) | Set `cam=0/light=0`; jadikan dekorasi pembatas pasar |
| `Bamboo_Poly.fbx` | `[Belum Ada]` (kandidat varian/skip) | **Polusi** (`cam=1, light=1`) | Tidak | Phase 0.5 (R1) | Bersihkan `cam=0/light=0`; utamakan `Bambu_Rumpun.blend` untuk varian Nusantara |
| `Market_Stand.fbx` | `[Belum Ada]` (superseded) | **Polusi** (`cam=1, light=1`) | Tidak | Phase 0.5 (R1) | Bersihkan `cam=0/light=0`; simpan sebagai cadangan stan ke-4 / props |
| `Terrain_Custom.fbx` | Scene Instance (`GameplayDemo`, `GridTest`) | **Bersih** (`cam=0, light=0`) | Scene Terrain | Phase 1 (T4), Phase 2 (T10) | Pastikan warna/roughness terrain selaras kabut senja & ekspansi 20x20 |
| `Nature_Terrain.fbx` | `[Belum Ada]` (varian terrain) | **Polusi** (`cam=1, light=1`) | Tidak | Phase 0.5 (R1) | Bersihkan `cam=0/light=0`; simpan atau jadikan backdrop luar grid |

#### A.2 Status 2: `[Ada di Asset_Blender/ — Belum Diexport/Rig]`

| File Sumber (`Asset_Blender/`) | Target FBX (`Assets/Models/`) | Target Prefab (`Assets/Prefabs/`) | Batch | Target Phase / Task | Kebutuhan Teknis |
|---|---|---|---|---|---|
| `Roh_Leluhur.blend` | `Assets/Models/Roh_Leluhur.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/NPC_RohLeluhur.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R2), Phase 1 (T4), Phase 2 (T9) | Export mesh → Mixamo auto-rig (`Humanoid`) + animasi `Idle`, `Walk`, `Sit` + `CapsuleCollider` + `VFX_SpiritAura` (emas) |
| `Roh_Pedagang.blend` | `Assets/Models/Roh_Pedagang.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/NPC_RohPedagang.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R2), Phase 1 (T4), Phase 2 (T9) | Export mesh → Mixamo auto-rig (`Humanoid`) + animasi `Idle`, `Walk`, `Sit` + `CapsuleCollider` + `VFX_SpiritAura` (biru/cyan) |
| `Tiang_Lampu_Batu.blend` | `Assets/Models/Tiang_Lampu_Batu.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_TiangLampuBatu.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R1), Phase 1 (T4), Phase 2 (T6) | Lampu batu *ishidoro* Nusantara; tambah `PointLight` + emissive |
| `Prop_Lampion.blend` | `Assets/Models/Prop_Lampion.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_PropLampion.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R1), Phase 1 (T4), Phase 2 (T6) | Lampion meja/berdiri untuk pinggir jalan & stan |
| `Red_Lantern.blend` | `Assets/Models/Red_Lantern.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_RedLantern.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R1), Phase 1 (T4), Phase 2 (T6) | Lampion merah aksen hangat |
| `Gerbang_Masuk.blend` | `Assets/Models/Gerbang_Masuk.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_GerbangMasuk.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R1), Phase 2 (T7, T9) | Gapura masuk alternatif (`gate = true` / dekorasi) |
| `Candi_Mini.blend` | `Assets/Models/Candi_Mini.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_CandiMini.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R1), Phase 2 (T7) | Dekorasi shrine bernilai Appeal tinggi |
| `Lumbung.blend` | `Assets/Models/Lumbung.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_Lumbung.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R1), Phase 2 (T7) | Arsitektur Nusantara (lumbung padi) untuk Appeal |
| `Prop_Pohon_Pot.blend` | `Assets/Models/Prop_Pohon_Pot.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_PohonPot.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R1), Phase 2 (T7) | Tanaman pot kecil ala *Oboro* di sudut stan |
| `Pohon_Sakura.blend` | `Assets/Models/Pohon_Sakura.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_PohonSakura.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R1), Phase 2 (T7) | Pohon berbunga untuk kontras cahaya senja & tab Dekorasi |
| `Pohon_Beringin.blend` | `Assets/Models/Pohon_Beringin.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_PohonBeringin.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R1), Phase 2 (T7) | Pohon beringin landmark Nusantara (`2x2` atau `1x1` besar) |
| `Pohon_Pinus.blend` | `Assets/Models/Pohon_Pinus.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Prop_Pinus_Wild.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R1), Phase 2 (T10) | Pengganti/peningkat `TerrainProp.Kind.Pine` liar |
| `Bambu_Rumpun.blend` | `Assets/Models/Bambu_Rumpun.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_BambuRumpun.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R1), Phase 2 (T7) | Rumpun bambu Nusantara + kandidat `TerrainProp.Kind.Bamboo` |
| `Semak.blend` | `Assets/Models/Semak.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Prop_Semak_Wild.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R1), Phase 2 (T10) | Pengisi foliage liar `PropSpawner` / `TerrainProp.Kind.Bush` |
| `Batu.blend` & `Formasi_Batu.blend` | `Assets/Models/Batu.fbx`, `Formasi_Batu.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_FormasiBatu.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R1), Phase 2 (T7) | Batu taman zen & `TerrainProp.Kind.Rock` |
| `Crate.blend`, `Crate_Carrots.blend`, `Fruit_Crate.blend` | `Assets/Models/Crate*.fbx` `[Baru / Akan Dibuat]` | Prop anak untuk `Buildable_Cart` / `Warung` | **Batch B** | Phase 0.5 (R3), Phase 2 (T8) | Prop aksen kargo/stok di sekitar Cart & Stand |
| `Gunung.blend`, `Pegunungan.blend` | `Assets/Models/Pegunungan.fbx`, `Gunung.fbx` `[Baru / Akan Dibuat]` | Backdrop luar peta di `GameplayDemo.unity` | **Batch B** | Phase 0.5 (R3), Phase 3 (T11) | Siluet cakrawala saat Time-of-Day Dial & Photo Mode |

#### A.3 Status 3: `[Model Baru — Harus Dibuat/Disiapkan]` (Terinspirasi *Oboro no Ichi* & Kebutuhan Phase 1–4)

| Nama Model Baru | Target FBX (`Assets/Models/`) `[Baru / Akan Dibuat]` | Target Prefab (`Assets/Prefabs/`) `[Baru / Akan Dibuat]` | Batch | Target Phase / Task | Tool Pembuatan |
|---|---|---|---|---|---|
| **`Warung_Dupa`** (Booth lengkap + meja + anglo dupa menggabungkan `Prop_Dupa_Stick`) `[Baru / Akan Dibuat]` | `Assets/Models/Warung_Dupa.fbx` `[Baru / Akan Dibuat]` | Update `Assets/Prefabs/Buildable_WarungDupa.prefab` `[Sudah Ada]` | **Batch A** | Phase 0.5 (R3), Phase 1 (T4), Phase 2 (T8) | `[External Tool]` Blender 5.2 + `unityMCP` `blender_bridge` |
| **`Bangku_Kayu`** (Bangku kayu istirahat roh ala *Oboro* `ss_7cf0ce3d`) `[Baru / Akan Dibuat]` | `Assets/Models/Bangku_Kayu.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_BangkuKayu.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R3), Phase 2 (T7, T9) | `[External Tool]` Blender 5.2 + `blender_bridge` |
| **`Lampion_Untai`** (Tiang & tali lampu gantung festoon/shide ala *Oboro* `ss_7a65cabe`) `[Baru / Akan Dibuat]` | `Assets/Models/Lampion_Untai.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_LampionUntai.prefab` `[Baru / Akan Dibuat]` | **Batch A** | Phase 0.5 (R3), Phase 1 (T4), Phase 2 (T6) | `[External Tool]` Blender 5.2 + `blender_bridge` |
| **`Prop_Sesaji_Tray`**, **`Prop_Batik_Gulung`**, **`Prop_Dupa_Bundle`** (3 prop stok visual di atas meja stan) `[Baru / Akan Dibuat]` | `Assets/Models/Prop_Sesaji_Tray.fbx` `[Baru / Akan Dibuat]`, `Assets/Models/Prop_Batik_Gulung.fbx` `[Baru / Akan Dibuat]`, `Assets/Models/Prop_Dupa_Bundle.fbx` `[Baru / Akan Dibuat]` | Child slot `Stock_1..3` (`stockVisuals[]`) `[Baru / Akan Dibuat]` di `Buildable_Stand_Sesaji.prefab` `[Sudah Ada]`, `Buildable_Warung_kerajinan.prefab` `[Sudah Ada]`, `Buildable_WarungDupa.prefab` `[Sudah Ada]` | **Batch A** | Phase 0.5 (R3), Phase 2 (T8) | `[External Tool]` Blender 5.2 + `blender_bridge` |
| **`Stall_Upgrade_Kit`** (Ornamen modular Lv2: lentera samping + banner; Lv3: atap bertingkat + ukiran emas) `[Baru / Akan Dibuat]` | `Assets/Models/Stall_Upgrade_Lv2.fbx` `[Baru / Akan Dibuat]`, `Assets/Models/Stall_Upgrade_Lv3.fbx` `[Baru / Akan Dibuat]` | Child slot `Upgrade_Lv2`, `Upgrade_Lv3` `[Baru / Akan Dibuat]` di 3 prefab stan produksi | **Batch A** | Phase 0.5 (R3), Phase 2 (T8) | `[External Tool]` Blender 5.2 + `blender_bridge` |
| **`Jembatan_Kayu`** (Jembatan kayu kecil melintasi `Kolam_Air` / kanal ala `ss_8fd2dc7e`) `[Baru / Akan Dibuat]` | `Assets/Models/Jembatan_Kayu.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_JembatanKayu.prefab` `[Baru / Akan Dibuat]` | **Batch B** | Phase 0.5 (R3), Phase 2 (T10) | `[External Tool]` Blender 5.2 + `blender_bridge` |
| **`Papan_Nama_Pasar`** & **`Umbul_Umbul`** (Papan nama kayu & panji festival Nusantara ala `ss_c171467a`) `[Baru / Akan Dibuat]` | `Assets/Models/Papan_Nama_Pasar.fbx` `[Baru / Akan Dibuat]`, `Assets/Models/Umbul_Umbul.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_PapanNama.prefab` `[Baru / Akan Dibuat]`, `Assets/Prefabs/Buildable_UmbulUmbul.prefab` `[Baru / Akan Dibuat]` | **Batch B** | Phase 0.5 (R3), Phase 2 (T7/T10) | `[External Tool]` Blender 5.2 + `blender_bridge` |
| **`Batu_Nisan_Prasasti`** (Penanda batu mistis ala `ASSET-INVENTORY.md:91` & `ss_8fd2dc7e`) `[Baru / Akan Dibuat]` | `Assets/Models/Batu_Nisan_Prasasti.fbx` `[Baru / Akan Dibuat]` | `Assets/Prefabs/Buildable_Prasasti.prefab` `[Baru / Akan Dibuat]` | **Batch B** | Phase 0.5 (R3), Phase 2 (T10) | `[External Tool]` Blender 5.2 + `blender_bridge` |
| **`Rumah_Warga_Jawa`** (2 variasi siluet rumah latar untuk *town skyline* di tepi peta) `[Baru / Akan Dibuat]` | `Assets/Models/Rumah_Warga_Jawa.fbx` `[Baru / Akan Dibuat]` | Backdrop non-buildable `[Baru / Akan Dibuat]` di luar grid `Assets/Scenes/GameplayDemo.unity` `[Sudah Ada]` | **Batch B** | Phase 0.5 (R3), Phase 2 (T10) | `[External Tool]` Blender 5.2 + `blender_bridge` |

---

### 3.2 Tabel B — Rekonsiliasi Lengkap Seluruh 42 File `.blend` di `Asset_Blender/`

Seluruh **42 file `.blend`** yang terverifikasi di `c:\Users\Vincent\IT Project\GameDev\Asset_Blender\` dipertanggungjawabkan di bawah ini (tidak ada file yang terlewat):

| # | Nama Exact File `.blend` | Kategori | Status Rekonsiliasi | FBX / Target Asset di Unity |
|---:|---|---|---|---|
| 1 | `Bamboo_Poly.blend` | Vegetasi | **Exported — Needs FBX Hygiene** | `Assets/Models/Bamboo_Poly.fbx` `[Sudah Ada]` (`cam=1, light=1`) |
| 2 | `Bambu_Rumpun.blend` | Vegetasi | **Pending Export — Batch A** | `Assets/Models/Bambu_Rumpun.fbx` `[Baru / Akan Dibuat]` |
| 3 | `Batu.blend` | Alam / Batu | **Pending Export — Batch A** | `Assets/Models/Batu.fbx` `[Baru / Akan Dibuat]` |
| 4 | `Candi_Bentar.blend` | Arsitektur / Gerbang | **Exported — Needs FBX Hygiene** | `Assets/Models/Candi_Bentar.fbx` `[Sudah Ada]` (`Buildable_Monumen_Teleport_Pengunjung.prefab`) |
| 5 | `Candi_Mini.blend` | Arsitektur / Shrine | **Pending Export — Batch A** | `Assets/Models/Candi_Mini.fbx` `[Baru / Akan Dibuat]` |
| 6 | `Cart.blend` | Prop / Gerobak | **Exported — Needs FBX Hygiene** | `Assets/Models/Cart.fbx` `[Sudah Ada]` (`Buildable_Cart.prefab`) |
| 7 | `Chiikawa_NPC.blend` | Karakter (Non-Nusantara) | **Deprecated — Chiikawa** | Tidak diimport (IP/gaya tidak sesuai; referensi lama saja) |
| 8 | `Crate.blend` | Prop / Peti | **Pending Export — Batch B** | `Assets/Models/Crate.fbx` `[Baru / Akan Dibuat]` |
| 9 | `Crate_Carrots.blend` | Prop / Peti Sayur | **Pending Export — Batch B** | `Assets/Models/Crate_Carrots.fbx` `[Baru / Akan Dibuat]` |
| 10 | `Formasi_Batu.blend` | Alam / Gugus Batu | **Pending Export — Batch A** | `Assets/Models/Formasi_Batu.fbx` `[Baru / Akan Dibuat]` |
| 11 | `Fruit_Crate.blend` | Prop / Peti Buah | **Pending Export — Batch B** | `Assets/Models/Fruit_Crate.fbx` `[Baru / Akan Dibuat]` |
| 12 | `Gazebo.blend` | Arsitektur / Paviliun | **Exported — Needs FBX Hygiene** | `Assets/Models/Gazebo.fbx` `[Sudah Ada]` (`Buildable_Gazebo.prefab`) |
| 13 | `Gerbang_Masuk.blend` | Arsitektur / Gapura | **Pending Export — Batch A** | `Assets/Models/Gerbang_Masuk.fbx` `[Baru / Akan Dibuat]` |
| 14 | `Gunung.blend` | Latar / Cakrawala | **Pending Export — Batch B** | `Assets/Models/Gunung.fbx` `[Baru / Akan Dibuat]` |
| 15 | `Hut.blend` | Arsitektur / Pondok | **Exported — Needs FBX Hygiene** | `Assets/Models/Hut.fbx` `[Sudah Ada]` (`Buildable_Hut.prefab`) |
| 16 | `Kolam_Air.blend` | Air / Dekorasi | **Exported — Clean** | `Assets/Models/Kolam_Air.fbx` `[Sudah Ada]` (`Buildable_KolamAir.prefab`) |
| 17 | `Lampion_Gantung.blend` | Lentera / Pencahayaan | **Exported — Clean** | `Assets/Models/Lampion_Gantung.fbx` `[Sudah Ada]` (`Buildable_LampionGantung.prefab`) |
| 18 | `Lumbung.blend` | Arsitektur / Lumbung | **Pending Export — Batch A** | `Assets/Models/Lumbung.fbx` `[Baru / Akan Dibuat]` |
| 19 | `Market_Stand.blend` | Stan Generik | **Exported — Needs FBX Hygiene** | `Assets/Models/Market_Stand.fbx` `[Sudah Ada]` (cadangan/re-skin) |
| 20 | `Nature_Terrain.blend` | Terrain / Alam | **Exported — Needs FBX Hygiene** | `Assets/Models/Nature_Terrain.fbx` `[Sudah Ada]` |
| 21 | `Pagar.blend` | Arsitektur / Pagar | **Exported — Needs FBX Hygiene** | `Assets/Models/Pagar.fbx` `[Sudah Ada]` (belum ada prefab) |
| 22 | `Path_Batu.blend` | Jalan / Tile | **Exported — Clean** | `Assets/Models/Path_Batu.fbx` `[Sudah Ada]` (`Buildable_PathBatu.prefab`) |
| 23 | `Path_Jalan.blend` | Jalan / Tile Varian | **Exported — Needs FBX Hygiene** | `Assets/Models/Path_Jalan.fbx` `[Sudah Ada]` (belum ada prefab) |
| 24 | `Pegunungan.blend` | Latar / Pegunungan | **Pending Export — Batch B** | `Assets/Models/Pegunungan.fbx` `[Baru / Akan Dibuat]` |
| 25 | `Pendopo_Kecil.blend` | Arsitektur / Paviliun | **Exported — Needs FBX Hygiene** | `Assets/Models/Pendopo_Kecil.fbx` `[Sudah Ada]` (`Buildable_Pendopo.prefab`) |
| 26 | `Pohon_Beringin.blend` | Vegetasi / Pohon | **Pending Export — Batch A** | `Assets/Models/Pohon_Beringin.fbx` `[Baru / Akan Dibuat]` |
| 27 | `Pohon_Pinus.blend` | Vegetasi / Pohon | **Pending Export — Batch A** | `Assets/Models/Pohon_Pinus.fbx` `[Baru / Akan Dibuat]` |
| 28 | `Pohon_Sakura.blend` | Vegetasi / Pohon | **Pending Export — Batch A** | `Assets/Models/Pohon_Sakura.fbx` `[Baru / Akan Dibuat]` |
| 29 | `Prop_Dupa_Stick.blend` | Prop / Dupa | **Exported — Clean** | `Assets/Models/Prop_Dupa_Stick.fbx` `[Sudah Ada]` (diperluas jadi `Warung_Dupa.fbx` di R3) |
| 30 | `Prop_Lampion.blend` | Lentera / Pencahayaan | **Pending Export — Batch A** | `Assets/Models/Prop_Lampion.fbx` `[Baru / Akan Dibuat]` |
| 31 | `Prop_Pohon_Pot.blend` | Vegetasi / Pot | **Pending Export — Batch A** | `Assets/Models/Prop_Pohon_Pot.fbx` `[Baru / Akan Dibuat]` |
| 32 | `Red_Lantern.blend` | Lentera / Pencahayaan | **Pending Export — Batch A** | `Assets/Models/Red_Lantern.fbx` `[Baru / Akan Dibuat]` |
| 33 | `Roh_Leluhur.blend` | Karakter / Spirit (Emas) | **Pending Export — Batch A (Rig)** | `Assets/Models/Roh_Leluhur.fbx` `[Baru / Akan Dibuat]` → `NPC_RohLeluhur.prefab` |
| 34 | `Roh_Pedagang.blend` | Karakter / Spirit (Biru) | **Pending Export — Batch A (Rig)** | `Assets/Models/Roh_Pedagang.fbx` `[Baru / Akan Dibuat]` → `NPC_RohPedagang.prefab` |
| 35 | `Scene_Main.blend` | Master Scene Assembly | **Master Assembly / Reference Only** | Tidak diimport sebagai single mesh ke Unity (referensi komposisi Blender) |
| 36 | `Semak.blend` | Vegetasi / Semak | **Pending Export — Batch A** | `Assets/Models/Semak.fbx` `[Baru / Akan Dibuat]` |
| 37 | `Stand_Sesaji.blend` | Stan Produksi | **Exported — Clean** | `Assets/Models/Stand_Sesaji.fbx` `[Sudah Ada]` (`Buildable_Stand_Sesaji.prefab`) |
| 38 | `StreetLamps.blend` | Lentera / Jalan | **Exported — Needs FBX Hygiene** | `Assets/Models/StreetLamps.fbx` `[Sudah Ada]` (`Buildable_LampuJalan.prefab`) |
| 39 | `Sumur.blend` | Prop / Sumur | **Exported — Needs FBX Hygiene** | `Assets/Models/Sumur.fbx` `[Sudah Ada]` (`Buildable_Sumur.prefab`) |
| 40 | `Terrain_Custom.blend` | Terrain / Tanah | **Exported — Clean** | `Assets/Models/Terrain_Custom.fbx` `[Sudah Ada]` (di `GameplayDemo.unity`) |
| 41 | `Tiang_Lampu_Batu.blend` | Lentera / Batu | **Pending Export — Batch A** | `Assets/Models/Tiang_Lampu_Batu.fbx` `[Baru / Akan Dibuat]` |
| 42 | `Warung_Kerajinan.blend` | Stan Produksi | **Exported — Needs FBX Hygiene** | `Assets/Models/Warung_Kerajinan.fbx` `[Sudah Ada]` (`Buildable_Warung_kerajinan.prefab`) |

*Catatan Rekonsiliasi Tambahan (Non-`.blend`):*
- 18 file `.blend1` di `Asset_Blender/` adalah backup otomatis Blender (jangan diimport).
- `Asset_Blender/FBX/Nature_Props.fbx` (50.1 MB pack gabungan) **tidak diimport** utuh; gunakan aset terpisah Batch A (`Bambu_Rumpun`, `Pohon_*`, `Semak`, `Batu`, `Formasi_Batu`).
- `Asset_Blender/Carved Teak Wood Buddha/` & `Asset_Blender/Chiikawa/` berstatus **Unused/Archive** (tidak masuk scope gameplay UAS).

---

## 4. Perincian Lengkap Phase & Task (Phase 0.5 Tasks R1–R3 & Phases 1–4 Tasks 3–14)

> **Konvensi Penandaan Status di Setiap Step:**
> - `[Sudah Ada]` — File/komponen sudah ada di disk saat baseline `HEAD` (terverifikasi).
> - `[Baru / Akan Dibuat]` — File/komponen/aset baru yang belum ada di disk dan akan dibuat pada task bersangkutan.
> - `[Workspace Skill]` — Skill lokal terpasang di workspace (`superpowers`, `using-unity`, `.agents/skills`).
> - `[Workspace MCP Tool]` — Tool dari MCP server terpasang (`unityMCP`, `figma_figma`) beserta prasyaratnya.
> - `[External Tool]` — Perangkat lunak/sumber di luar MCP/skill workspace (mis. Blender 5.2, Mixamo, Freesound, Audacity).

---

### Phase 0.5 — Penambahan, Rigging & Normalisasi Resource 3D

**Phase Goals:**
1. Seluruh 19 FBX eksisting + aset Batch A dari `Asset_Blender/` bersih dari kamera/lampu bawaan (`importCameras = 0`, `importLights = 0`), berskala `1u = 1m`, pivot bawah-tengah, dan prefab ber-`localScale = (1, 1, 1)`.
2. Dua karakter roh Nusantara (`Roh_Leluhur`, `Roh_Pedagang`) ter-rigging Humanoid (Mixamo), memiliki animasi `Idle`, `Walk`, dan `Sit`, serta siap dipakai di Unity sebagai `NPC_RohLeluhur.prefab` & `NPC_RohPedagang.prefab`.
3. Seluruh model 3D baru kritis untuk Phase 1 & Phase 2 (`Warung_Dupa`, `Bangku_Kayu`, `Lampion_Untai`, prop stok visual, dan attachment upgrade Lv2/Lv3) sudah menjadi prefab siap pakai sebelum Phase 1 Lighting/VFX dimulai.

**Phase Step by Step (Ringkasan Eksekusi):**
Task R1 (FBX hygiene + Export Batch A `.blend`) → Task R2 (Rigging & animasi `Roh_Leluhur` & `Roh_Pedagang`) → Task R3 (Pemodelan baru Batch A + opsional Batch B).

**Phase Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `test-driven-development`, `verification-before-completion`, `fix-3d-physics-collisions`
- `[Workspace MCP Tool]`: `unityMCP` (`blender_bridge` [butuh Blender + BlenderMCP addon port `9876` & grup `asset_gen` aktif], `import_model_file`, `manage_asset`, `manage_prefabs`, `manage_components`, `manage_animation`, `manage_material`, `run_tests`, `read_console`)
- `[External Tool]`: Blender 5.2 + `blender-mcp` (`addon.py`), Mixamo (Adobe), `MengTo/Skills` (`site-3d-game-structures`, `build-rigged-game-assets`)

---

#### Task R1: FBX Import Hygiene (13 FBX) & Export Batch A Dekorasi, Lentera, dan Vegetasi Nusantara

**Goals:**
- Mengubah `importCameras: 0` dan `importLights: 0` pada semua 13 FBX berpolusi di `PasarSpiritual/Assets/Models/`.
- Mengekspor 14 model Batch A dari `Asset_Blender/*.blend` (lentera, gerbang, arsitektur, vegetasi, batu) ke `Assets/Models/` dan membuat prefab `Buildable_*` / `Prop_*` dengan `localScale == (1, 1, 1)`.
- Memperluas test `HeroBlendModels_ExportedWithoutCameras` di `PasarCoreTests.cs` menjadi pemeriksaan menyeluruh untuk seluruh `.fbx` di `Assets/Models/`.

**Step by Step:**
- [ ] **Step 1: Perluas EditMode test pemeriksaan FBX hygiene di `PasarSpiritual/Assets/Editor/Tests/PasarCoreTests.cs` `[Sudah Ada]`**
  Tambahkan test `AllModelsInAssets_HaveNoImportedCamerasOrLights()` menggunakan `AssetDatabase.FindAssets("t:Model", new[] { "Assets/Models" })` yang memverifikasi `importer.importCameras == false` dan `importer.importLights == false`. Jalankan `unityMCP` `run_tests(mode="EditMode")` dan pastikan gagal pada 13 FBX berpolusi (`Bamboo_Poly.fbx` s.d. `Warung_Kerajinan.fbx`).
- [ ] **Step 2: Bersihkan 13 `.fbx.meta` berpolusi di `PasarSpiritual/Assets/Models/` `[Sudah Ada]`**
  Untuk setiap dari 13 FBX (`Bamboo_Poly.fbx`, `Candi_Bentar.fbx`, `Cart.fbx`, `Gazebo.fbx`, `Hut.fbx`, `Market_Stand.fbx`, `Nature_Terrain.fbx`, `Pagar.fbx`, `Path_Jalan.fbx`, `Pendopo_Kecil.fbx`, `StreetLamps.fbx`, `Sumur.fbx`, `Warung_Kerajinan.fbx`), set `importCameras: 0` dan `importLights: 0` via Editor script / `ModelImporter` reimport dan jalankan `refresh_unity`.
- [ ] **Step 3: Export 14 aset Batch A dari `Asset_Blender/` via Blender + `blender_bridge`**
  Hubungkan `unityMCP` `blender_bridge(action="status")` ke Blender 5.2 (`127.0.0.1:9876`). Jalankan script normalisasi (`1u = 1m`, pivot di bottom-center, `Apply All Transforms`, exclude camera/light) dan export FBX ke `PasarSpiritual/Assets/Models/`:
  - Lentera: `Tiang_Lampu_Batu.blend` `[Sudah Ada]` → `Tiang_Lampu_Batu.fbx` `[Baru / Akan Dibuat]`, `Prop_Lampion.blend` `[Sudah Ada]` → `Prop_Lampion.fbx` `[Baru / Akan Dibuat]`, `Red_Lantern.blend` `[Sudah Ada]` → `Red_Lantern.fbx` `[Baru / Akan Dibuat]`.
  - Arsitektur: `Gerbang_Masuk.blend` `[Sudah Ada]` → `Gerbang_Masuk.fbx` `[Baru / Akan Dibuat]`, `Candi_Mini.blend` `[Sudah Ada]` → `Candi_Mini.fbx` `[Baru / Akan Dibuat]`, `Lumbung.blend` `[Sudah Ada]` → `Lumbung.fbx` `[Baru / Akan Dibuat]`.
  - Vegetasi & Batu: `Prop_Pohon_Pot.blend` `[Sudah Ada]` → `Prop_Pohon_Pot.fbx`, `Pohon_Sakura.blend` `[Sudah Ada]` → `Pohon_Sakura.fbx`, `Pohon_Beringin.blend` `[Sudah Ada]` → `Pohon_Beringin.fbx`, `Pohon_Pinus.blend` `[Sudah Ada]` → `Pohon_Pinus.fbx`, `Bambu_Rumpun.blend` `[Sudah Ada]` → `Bambu_Rumpun.fbx`, `Semak.blend` `[Sudah Ada]` → `Semak.fbx`, `Batu.blend` `[Sudah Ada]` → `Batu.fbx`, `Formasi_Batu.blend` `[Sudah Ada]` → `Formasi_Batu.fbx` (semua FBX target `[Baru / Akan Dibuat]`).
- [ ] **Step 4: Buat Prefab Unity berskala `(1, 1, 1)` & collider dasar + guard `PasarWorld.cs` `[Sudah Ada]`**
  Gunakan `unityMCP` `manage_prefabs` & `manage_components` untuk membuat prefab `[Baru / Akan Dibuat]` di `PasarSpiritual/Assets/Prefabs/`:
  `Buildable_TiangLampuBatu.prefab`, `Buildable_PropLampion.prefab`, `Buildable_RedLantern.prefab`, `Buildable_GerbangMasuk.prefab`, `Buildable_CandiMini.prefab`, `Buildable_Lumbung.prefab`, `Buildable_PohonPot.prefab`, `Buildable_PohonSakura.prefab`, `Buildable_PohonBeringin.prefab`, `Buildable_BambuRumpun.prefab`, `Buildable_FormasiBatu.prefab`, `Buildable_PathJalan.prefab`, `Buildable_Pagar.prefab`, plus prefab alam liar `Prop_Pinus_Wild.prefab` dan `Prop_Semak_Wild.prefab`. Pastikan tiap prefab punya `BoxCollider` sesuai footprint grid (`1x1` = `2m`, `2x2` = `4m`) dan `localScale == Vector3.one`.
  - **Penting (`PasarWorld.cs:18` `"candi"` substring guard):** `PasarSpiritual/Assets/Scripts/World/PasarWorld.cs` `[Sudah Ada]` saat ini otomatis menambahkan `Gate` ke setiap transform yang namanya mengandung substring `"candi"`. Persempit filter `PasarWorld.Awake()` dari `.Contains("candi")` menjadi `"candi_bentar"` / `"monumen_teleport"` (atau cek komponen `Gate` eksplisit pada prefab gerbang) agar `Buildable_CandiMini.prefab` `[Baru / Akan Dibuat]` tetap menjadi dekorasi Appeal murni dan tidak berubah menjadi gerbang spawn roh.
- [ ] **Step 5: Verifikasi ulang EditMode tests & Console**
  Jalankan `unityMCP` `run_tests(mode="EditMode")` dan `read_console`. Target: `AllModelsInAssets_HaveNoImportedCamerasOrLights` PASS, 0 error.

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `fix-3d-physics-collisions`, `test-driven-development`, `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`blender_bridge`, `import_model_file`, `manage_asset`, `manage_prefabs`, `manage_components`, `run_tests`, `read_console`, `refresh_unity`)
- `[External Tool]`: Blender 5.2 + `blender-mcp` (`addon.py` port `9876`)

---

#### Task R2: Export, Mixamo Auto-Rigging, & Animasi Spirit Nusantara (`Roh_Leluhur` & `Roh_Pedagang`)

**Goals:**
- Mengekspor `Asset_Blender/Roh_Leluhur.blend` `[Sudah Ada]` dan `Asset_Blender/Roh_Pedagang.blend` `[Sudah Ada]` dengan proporsi seragam (`tinggi ~1.65–1.75m`), pivot di kaki bawah-tengah, dan T-pose/A-pose bersih.
- Melakukan auto-rigging dan mengunduh 3 animasi inti (`Idle`, `Walk`, `Sit`) dari Mixamo untuk kedua roh tanpa merusak siluet kebaya/sarung/blangkon.
- Membuat `NPC_RohLeluhur.prefab` `[Baru / Akan Dibuat]`, `NPC_RohPedagang.prefab` `[Baru / Akan Dibuat]`, serta `Roh_Spirit.controller` `[Baru / Akan Dibuat]` (parameter `Moving` bool & `Sitting` bool) yang kompatibel dengan `Visitor.cs` `[Sudah Ada]`.

**Step by Step:**
- [ ] **Step 1: Inspeksi & normalisasi mesh karakter di Blender**
  Buka `Asset_Blender/Roh_Leluhur.blend` `[Sudah Ada]` dan `Asset_Blender/Roh_Pedagang.blend` `[Sudah Ada]` di Blender (atau lewat `blender_bridge(action="object_info")` / `run_python`). Pastikan tinggi mesh `~1.7m` (`1u = 1m`), wajah menghadap `-Z` (standar Blender ke Unity), origin di tengah kedua kaki (`Z = 0`), dan seluruh modifier di-apply. Export sementara ke `.fbx` bersih (tanpa kamera/lampu) untuk diunggah ke Mixamo.
- [ ] **Step 2: Auto-rig & unduh animasi via Mixamo `[External Tool]`**
  Unggah `Roh_Leluhur` dan `Roh_Pedagang` ke Mixamo (`mixamo.com`):
  - Pasang marker auto-rig (Chin, Wrists, Elbows, Knees, Groin).
  - Unduh base T-Pose/A-Pose **With Skin** + 3 klip animasi (**Without Skin** atau **With Skin** FBX for Unity): `Idle` (calm floating/breathing), `Walk` (gentle stroll), dan `Sit` (sitting idle untuk bangku di Phase 2).
  - Simpan hasil akhir ke `PasarSpiritual/Assets/Models/Roh_Leluhur.fbx` `[Baru / Akan Dibuat]`, `PasarSpiritual/Assets/Models/Roh_Pedagang.fbx` `[Baru / Akan Dibuat]`, dan klip animasi ke `PasarSpiritual/Assets/Animations/Roh/` `[Baru / Akan Dibuat]`.
- [ ] **Step 3: Konfigurasi `ModelImporter` Humanoid & buat `Roh_Spirit.controller` `[Baru / Akan Dibuat]`**
  Di Unity (`import_model_file` / `manage_asset`), set `animationType = Humanoid` (`AvatarDefinition = CreateFromThisModel` pada base model, `CopyFromOtherAvatar` pada klip animasi), `importCameras = 0`, `importLights = 0`, dan aktifkan `Loop Time` pada `Idle`, `Walk`, `Sit`. Gunakan `unityMCP` `manage_animation` untuk membuat `PasarSpiritual/Assets/Animations/Roh_Spirit.controller` `[Baru / Akan Dibuat]` dengan parameter `bool Moving` dan `bool Sitting` (sehingga tetap mendukung `anim.SetBool("Moving", ...)` di `Visitor.cs:59` `[Sudah Ada]`).
- [ ] **Step 4: Rakit `NPC_RohLeluhur.prefab` & `NPC_RohPedagang.prefab` `[Baru / Akan Dibuat]`**
  Gunakan `unityMCP` `manage_prefabs` dan `manage_components` untuk membuat kedua prefab di `PasarSpiritual/Assets/Prefabs/`:
  - Komponen: `Animator` (`Roh_Spirit.controller`), `Visitor.cs` `[Sudah Ada]`, dan `CapsuleCollider` (`center = (0, 0.85, 0)`, `radius = 0.35`, `height = 1.7`) agar spirit dapat di-raycast klik pada Task 9.
  - Verifikasi di `PasarCoreTests.cs` `[Sudah Ada]` bahwa kedua prefab punya `Animator.avatar != null`, `localScale == Vector3.one`, dan `GetComponent<CapsuleCollider>() != null`.

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `craft-game-floors` (`references/character-motion.md`), `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`blender_bridge`, `import_model_file`, `manage_animation`, `manage_prefabs`, `manage_components`, `run_tests`, `read_console`)
- `[External Tool]`: Blender 5.2, Mixamo (`mixamo.com`), `MengTo/Skills` (`build-rigged-game-assets`)

---

#### Task R3: Pembuatan Model 3D Baru Kritis (*Oboro*-Inspired) + Batch B Scenic Props Opsional

**Goals:**
- Membangun 5 kelompok model baru Batch A yang tidak tersedia di `Asset_Blender/`: `Warung_Dupa` booth, `Bangku_Kayu`, `Lampion_Untai`, 3 prop stok visual (`Prop_Sesaji_Tray`, `Prop_Batik_Gulung`, `Prop_Dupa_Bundle`), serta attachment upgrade modular Lv2/Lv3 untuk 3 stan produksi.
- Menyiapkan Batch B (opsional/non-blocking) berupa export `Crate*`/`Gunung`/`Pegunungan` serta pembuatan `Jembatan_Kayu`, `Papan_Nama_Pasar`, `Umbul_Umbul`, `Batu_Nisan_Prasasti`, dan `Rumah_Warga_Jawa`.
- Memastikan seluruh FBX & prefab baru lolos test `AllModelsInAssets_HaveNoImportedCamerasOrLights` dan `localScale == (1, 1, 1)`.

**Step by Step:**
- [ ] **Step 1: Modelkan `Warung_Dupa` booth lengkap di Blender `[External Tool]`**
  Gabungkan `Asset_Blender/Prop_Dupa_Stick.blend` `[Sudah Ada]` ke dalam stan kayu Nusantara `2x2m` (`Warung_Dupa.blend` `[Baru / Akan Dibuat]`) lengkap dengan atap pelana kecil, meja saji, dan anglo/pedupaan tembaga di tengah. Export ke `PasarSpiritual/Assets/Models/Warung_Dupa.fbx` `[Baru / Akan Dibuat]` dan perbarui `PasarSpiritual/Assets/Prefabs/Buildable_WarungDupa.prefab` `[Sudah Ada]` agar mereferensikan `Warung_Dupa.fbx` (bukan hanya batang dupa tunggal). Tambahkan empty child `VFX_IncensePoint` di ujung dupa untuk Task 4.
- [ ] **Step 2: Modelkan `Bangku_Kayu` & `Lampion_Untai` di Blender `[External Tool]`**
  - `Bangku_Kayu.blend` `[Baru / Akan Dibuat]`: bangku kayu jati rendah (`1.6m x 0.6m x 0.45m`, < 300 tris) untuk tempat duduk roh (ala `ss_7cf0ce3d`) + empty child `SeatPoint` menghadap depan. Export ke `Assets/Models/Bangku_Kayu.fbx` & buat `Assets/Prefabs/Buildable_BangkuKayu.prefab` `[Baru / Akan Dibuat]`.
  - `Lampion_Untai.blend` `[Baru / Akan Dibuat]`: dua tiang bambu ramping dengan tali melengkung berisi 3–4 lampion gantung & rumbai kertas (*shide* Nusantara, ala `ss_7a65cabe`). Export ke `Assets/Models/Lampion_Untai.fbx` & buat `Assets/Prefabs/Buildable_LampionUntai.prefab` `[Baru / Akan Dibuat]`.
- [ ] **Step 3: Modelkan 3 prop stok visual & kit upgrade Lv2/Lv3 `[External Tool]`**
  - Prop stok visual (< 150 tris per prop): `Prop_Sesaji_Tray.fbx` (nampan janur & bunga), `Prop_Batik_Gulung.fbx` (gulungan kain batik), `Prop_Dupa_Bundle.fbx` (ikat kotak dupa) di `Assets/Models/` `[Baru / Akan Dibuat]`. Pasang 2–3 slot anak dengan nama persis **`Stock_1`**, **`Stock_2`**, **`Stock_3`** di atas meja pada `Buildable_Stand_Sesaji.prefab` `[Sudah Ada]`, `Buildable_Warung_kerajinan.prefab` `[Sudah Ada]`, dan `Buildable_WarungDupa.prefab` `[Sudah Ada]` (non-aktif awal).
  - Modular upgrade kit: `Stall_Upgrade_Lv2.fbx` (lentera samping + papan nama kecil) dan `Stall_Upgrade_Lv3.fbx` (ornamen atap ukiran emas + bendera kain) `[Baru / Akan Dibuat]`, dipasang sebagai child non-aktif bernama persis **`Upgrade_Lv2`** dan **`Upgrade_Lv3`** pada 3 prefab stan produksi (`scripts=[]` pada prefab saat ini tetap aman karena Task 8 mewajibkan `ProductionBuilding.Awake()` auto-bind `transform.Find("Stock_1..3")` dan `Upgrade_Lv2`/`Upgrade_Lv3` ketika `BuildingPlacer.Place()` memanggil `AddComponent<ProductionBuilding>()` — atau gunakan pre-attached `ProductionBuilding` yang tidak diduplikasi oleh `Place()`).
- [ ] **Step 4: Siapkan Batch B Scenic Props (Opsional sebelum Phase 2 selesai)**
  Export `Crate.blend`, `Crate_Carrots.blend`, `Fruit_Crate.blend`, `Gunung.blend`, `Pegunungan.blend` `[Sudah Ada]` ke `Assets/Models/` `[Baru / Akan Dibuat]`, serta buat `Jembatan_Kayu.fbx`, `Papan_Nama_Pasar.fbx`, `Umbul_Umbul.fbx`, `Batu_Nisan_Prasasti.fbx`, dan `Rumah_Warga_Jawa.fbx` `[Baru / Akan Dibuat]` + prefab terkait di `Assets/Prefabs/`.
- [ ] **Step 5: Validasi otomatis skala & kebersihan FBX**
  Jalankan `unityMCP` `run_tests(mode="EditMode")` dan pastikan `AllModelsInAssets_HaveNoImportedCamerasOrLights` PASS untuk seluruh aset Batch A & Batch B.

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `craft-game-floors` (`references/placeholder-assets.md`), `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`blender_bridge`, `import_model_file`, `manage_prefabs`, `manage_components`, `manage_material`, `run_tests`, `read_console`)
- `[External Tool]`: Blender 5.2 + `blender-mcp`, `MengTo/Skills` (`site-3d-game-structures`)

---

### Phase 1 — Cozy Sensory Polish: Audio, Lighting & VFX

**Phase Goals:**
1. Menghidupkan lanskap suara `PasarSpiritual`: `GameplayDemo.unity` memiliki `AudioListener`, tersedia `PasarAudioMixer.mixer`, `AudioManager.cs` dengan BGM Gamelan looping + 6 SFX inti + mini BGM player di `HudUI.cs` + kontrol volume di `SettingsUI.cs`.
2. Menciptakan kontras cahaya senja/malam yang hangat ala *Oboro no Ichi*: lentera bercahaya (`PointLight` + `_EMISSION`), 4 `ParticleSystem` ringan (asap dupa, aura roh, kilau transaksi, debu konstruksi), dan fog senja yang selaras.
3. Mengambil dan mengeksekusi keputusan teknis yang bersih untuk Post-Processing **Bloom** & **Tilt-Shift Depth of Field** (migrasi terukur ke URP vs Built-in Post-Processing) tanpa merusak material/shader yang sudah ada.

**Phase Step by Step (Ringkasan Eksekusi):**
Task 3 (Audio pipeline + BGM widget) → Task 4 (Lantern lights + 4 VFX + fog) → Task 5 (Post-Processing Bloom & Tilt-Shift DOF + visual contrast tuning).

**Phase Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `optimize-audio`, `route-audio-to-mixer-groups`, `craft-game-floors` (`references/scene-lighting.md`, `references/vfx.md`, `references/game-audio.md`), `migrate-birp-to-urp`, `urp-postprocessing`, `test-driven-development`, `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`create_script`, `apply_text_edits`, `manage_components`, `manage_prefabs`, `manage_material`, `manage_vfx`, `manage_graphics`, `manage_packages`, `manage_camera`, `run_tests`, `read_console`)
- `[External Tool]`: Freesound / OpenGameArt / Kenney CC0 Audio, Audacity, `MengTo/Skills` (`author-game-foley`)

---

#### Task 3: `AudioListener` Fix, `PasarAudioMixer`, `AudioManager.cs`, CC0 Audio & Mini BGM Player

**Goals:**
- Memperbaiki hilangnya `AudioListener` pada `Main Camera` di `PasarSpiritual/Assets/Scenes/GameplayDemo.unity` `[Sudah Ada]`.
- Membuat `PasarAudioMixer.mixer` (`Master`, `BGM`, `SFX`, `Ambient`) dengan exposed parameter `MasterVol`, `BgmVol`, `SfxVol` dan mengimpor minimal 2 trek BGM Gamelan CC0 + 6 SFX (`Place`, `Sell`, `Purchase`, `SpiritArrive`, `Upgrade`, `UiClick`).
- Mengimplementasikan `AudioManager.cs` (singleton `DontDestroyOnLoad`, voice cap maks 4 SFX serentak, pitch jitter `0.95f–1.05f`, persistensi `PlayerPrefs`), menghubungkan slider volume di `SettingsUI.cs` `[Sudah Ada]`, serta menambahkan widget mini BGM Player di kanan-atas `HudUI.cs` `[Sudah Ada]` (ala *Oboro* `ss_119185f6`).

**Step by Step:**
- [ ] **Step 1: Tulis EditMode test gagal di `PasarSpiritual/Assets/Editor/Tests/PasarCoreTests.cs` `[Sudah Ada]`**
  Tambahkan test `[Baru / Akan Dibuat]`:
  - `GameplayDemo_MainCamera_HasAudioListener()` (cek `Camera.main.GetComponent<AudioListener>() != null`).
  - `AudioManager_LinearToDb_ClampsAndPersistsVolume()` (cek `0f -> -80f`, `1f -> 0f`, dan `PlayerPrefs` save/load).
  - `AudioManager_Playlist_WrapsForwardAndBackward()` (cek `NextTrack()` & `PrevTrack()` wrap-around pada list trek).
  Jalankan `unityMCP` `run_tests(mode="EditMode")` dan pastikan gagal.
- [ ] **Step 2: Pasang `AudioListener` di `GameplayDemo.unity` `[Sudah Ada]`**
  Gunakan `unityMCP` `manage_scene(load="Assets/Scenes/GameplayDemo.unity")` pada `PasarSpiritual/Assets/Scenes/GameplayDemo.unity` `[Sudah Ada]` dan `manage_components(add="AudioListener")` pada `Main Camera`, lalu simpan scene.
- [ ] **Step 3: Siapkan aset audio CC0 & `PasarAudioMixer.mixer`**
  - Kumpulkan audio CC0 `[External Tool]` (Freesound / OpenGameArt / Kenney; potong & loop rapi di Audacity `[External Tool]`) dan impor ke `PasarSpiritual/Assets/Audio/BGM/` `[Baru / Akan Dibuat]` (`Gamelan_Malam.ogg`, `Gamelan_Senja.ogg`) serta `PasarSpiritual/Assets/Audio/SFX/` `[Baru / Akan Dibuat]` (`sfx_place.wav`, `sfx_sell.wav`, `sfx_purchase.wav`, `sfx_spirit_arrive.wav`, `sfx_upgrade.wav`, `sfx_ui_click.wav`).
  - Terapkan `optimize-audio`: set `Load Type = Streaming` & `Compression Format = Vorbis` untuk BGM; `Decompress On Load` untuk SFX pendek (`< 1s`).
  - Buat `PasarSpiritual/Assets/Audio/PasarAudioMixer.mixer` `[Baru / Akan Dibuat]` dengan grup `Master` → `BGM`, `SFX`, `Ambient`, lalu expose `MasterVol`, `BgmVol`, `SfxVol` (terapkan `route-audio-to-mixer-groups`).
- [ ] **Step 4: Implementasikan `PasarSpiritual/Assets/Scripts/Audio/AudioManager.cs` `[Baru / Akan Dibuat]`**
  Buat `public class AudioManager : MonoBehaviour` (global namespace, konsisten dengan 26 script lain) via `create_script`:
  - `public enum SfxId { Place, Sell, Purchase, SpiritArrive, Upgrade, UiClick }`
  - `public static AudioManager Instance { get; private set; }` (`DontDestroyOnLoad`)
  - `public void PlaySfx(SfxId id)` dengan voice-count cap (`maxConcurrentSfx = 4`) dan pitch acak `0.95f–1.05f` (pola `MengTo/Skills` `author-game-foley`).
  - `public void NextTrack()`, `PrevTrack()`, `TogglePlayPause()`, `string CurrentTrackName`, `bool IsPlaying`.
  - `public static float LinearToDb(float v)` (`Mathf.Log10(Mathf.Clamp(v, 0.0001f, 1f)) * 20f`) & `SetVolume(string param, float linear01)`.
  Tambahkan prefab/GameObject `AudioManager` di `MainMenu.unity` `[Sudah Ada]` (dan auto-instantiate fallback bila `GameplayDemo.unity` dijalankan langsung dari Editor).
- [ ] **Step 5: Hubungkan ke `SettingsUI.cs`, `HudUI.cs`, `BuildingPlacer.cs`, `Visitor.cs`, & `MainMenuUI.cs`**
  - Di `PasarSpiritual/Assets/Scripts/UI/SettingsUI.cs` `[Sudah Ada]`: perbesar panel dari `520` menjadi `680` px tinggi, tambah 3 baris slider step (`Volume Master`, `Volume BGM`, `Volume SFX`, range `0%–100%` step `10%`) tersimpan di `PlayerPrefs` (`set.vol.master`, `set.vol.bgm`, `set.vol.sfx`) dan panggil `AudioManager.Instance?.SetVolume(...)` di `Apply()`.
  - Di `PasarSpiritual/Assets/Scripts/UI/HudUI.cs` `[Sudah Ada]`: tambahkan widget mini BGM Player di kanan-atas di sebelah kiri tombol `Opsi` (menampilkan judul lagu, tombol `<`, `II / >`, `>` memakai `UIKit.Anchored` & `UIKit.Plate` `[Sudah Ada]`).
  - Di `PasarSpiritual/Assets/Scripts/Buildings/BuildingPlacer.cs` `[Sudah Ada]`: panggil `AudioManager.Instance?.PlaySfx(SfxId.Place)` di `Place()` & `EndMove()`, serta `SfxId.Sell` di `TrySell()` & `HandleCleaning()`.
  - Di `PasarSpiritual/Assets/Scripts/NPC/Visitor.cs` `[Sudah Ada]`: panggil `SfxId.Purchase` di `FinishPurchase()`.
- [ ] **Step 6: Verifikasi test & Play Mode**
  Jalankan `run_tests(mode="EditMode")` (target: seluruh test PASS) dan `read_console` (0 error).

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `optimize-audio`, `route-audio-to-mixer-groups`, `craft-game-floors` (`references/game-audio.md`), `test-driven-development`, `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`create_script`, `apply_text_edits`, `manage_components`, `manage_scene`, `manage_asset`, `run_tests`, `read_console`)
- `[External Tool]`: Freesound / OpenGameArt / Kenney CC0 Audio, Audacity, `MengTo/Skills` (`author-game-foley`)

---

#### Task 4: Lantern `PointLight` + Emissive Glow, 4 Cozy `ParticleSystem` VFX & Dusk Fog

**Goals:**
- Menambahkan pencahayaan hangat `PointLight` + material `_EMISSION` pada seluruh prefab lentera (`Buildable_LampuJalan.prefab`, `Buildable_LampionGantung.prefab`, `Buildable_TiangLampuBatu.prefab`, `Buildable_PropLampion.prefab`, `Buildable_RedLantern.prefab`, `Buildable_LampionUntai.prefab`).
- Membuat 4 prefab `ParticleSystem` ringan (`maxParticles <= 30`) di `PasarSpiritual/Assets/Prefabs/VFX/`: `VFX_IncenseSmoke`, `VFX_PurchaseSparkle`, `VFX_BuildDust`, `VFX_SpiritAura`.
- Mengaktifkan exponential dusk fog & menyelaraskan intensitas `Sunset_Sun` di `GameplayDemo.unity` agar pendar lentera menonjol.

**Step by Step:**
- [ ] **Step 1: Tulis EditMode test di `PasarCoreTests.cs` `[Sudah Ada]`**
  Tambahkan `LanternPrefabs_HaveWarmPointLight()` yang memeriksa `Buildable_LampuJalan.prefab` `[Sudah Ada]`, `Buildable_LampionGantung.prefab` `[Sudah Ada]`, dan `Buildable_TiangLampuBatu.prefab` masing-masing memiliki komponen `Light` bertipe `LightType.Point` dengan `range >= 4f`, serta `VfxPrefabs_ExistWithParticleSystem()` yang mengecek 4 prefab VFX. Jalankan `run_tests` dan pastikan gagal.
- [ ] **Step 2: Pasang `PointLight` hangat & material emissive pada seluruh prefab lentera**
  Gunakan `unityMCP` `manage_prefabs`, `manage_components`, dan `manage_material` (referensi `Lampu_Jalan.mat` `[Sudah Ada]`):
  - Tambahkan child `LanternLight` ber-`Light` (`type = Point`, `color = #FFAF55`, `intensity = 2.2f`, `range = 6.5f`, `shadows = LightShadows.None` demi performa).
  - Buat/modifikasi material `Lampion_Glow.mat` `[Baru / Akan Dibuat]` (Shader `Standard`, `_EmissionColor` `(1.5, 0.85, 0.35)` untuk emas atau `(1.6, 0.35, 0.25)` untuk `Red_Lantern`) dan assign ke mesh kap lentera.
- [ ] **Step 3: Buat 4 prefab `ParticleSystem` di `PasarSpiritual/Assets/Prefabs/VFX/` `[Baru / Akan Dibuat]`**
  Gunakan `unityMCP` `manage_vfx` & `manage_prefabs`:
  1. `VFX_IncenseSmoke.prefab`: asap dupa tipis naik perlahan (`startLifetime = 2.4s`, `startSpeed = 0.35`, `maxParticles = 20`, loop = true) → tempelkan pada child `VFX_IncensePoint` di `Buildable_WarungDupa.prefab` `[Sudah Ada]` (dan `Buildable_Stand_Sesaji.prefab` `[Sudah Ada]`).
  2. `VFX_SpiritAura.prefab`: kunang-kunang/motes lembut mengelilingi roh (`maxParticles = 16`, loop = true, warm gold untuk `NPC_RohLeluhur`, soft cyan untuk `NPC_RohPedagang`).
  3. `VFX_PurchaseSparkle.prefab`: burst partikel emas saat transaksi berhasil (`loop = false`, `stopAction = Destroy`, burst 18 partikel) → dipanggil di `Visitor.FinishPurchase()` (`Visitor.cs` `[Sudah Ada]`).
  4. `VFX_BuildDust.prefab`: kepulan debu tanah lembut saat pasang/pindah/jual/bersihkan (`loop = false`, `stopAction = Destroy`, burst 16 partikel) → dipanggil di `BuildingPlacer.Place()`, `EndMove()`, `TrySell()`, `HandleCleaning()` (`BuildingPlacer.cs` `[Sudah Ada]`).
- [ ] **Step 4: Setel kabut & kontras cahaya senja di `GameplayDemo.unity` `[Sudah Ada]`**
  Gunakan `unityMCP` `manage_graphics` / `manage_components` pada `GameplayDemo.unity`:
  - Aktifkan `RenderSettings.fog = true`, `FogMode.ExponentialSquared`, warna senja hangat keunguan `#2B2233`, `fogDensity = 0.012f`.
  - Turunkan `Sunset_Sun` (`Directional Light`) `intensity` dari `1.5` ke `1.2` dan `ambientIntensity` ke `0.45` agar genangan cahaya lentera terlihat kontras.
- [ ] **Step 5: Verifikasi test & tangkapan layar Editor**
  Jalankan `run_tests(mode="EditMode")` (PASS) dan inspeksi viewport dengan `unityMCP` `manage_camera`.

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `craft-game-floors` (`references/scene-lighting.md`, `references/vfx.md`), `test-driven-development`, `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`manage_vfx`, `manage_prefabs`, `manage_components`, `manage_material`, `manage_graphics`, `manage_camera`, `apply_text_edits`, `run_tests`, `read_console`)
- `[External Tool]`: Tidak ada (100% Unity native `ParticleSystem` + `Standard` material)

---

#### Task 5: Post-Processing Cozy (Bloom & Tilt-Shift DOF) — Migrasi Terukur URP vs Fallback Built-in RP

**Goals:**
- Menghasilkan efek visual khas *Oboro no Ichi* (`ss_7cf0ce3d`, `ss_4c6a95c9`): **Warm Amber Bloom** pada lentera/shoji dan **Tilt-Shift Depth of Field** (latar depan & jauh sedikit buram untuk kesan diorama miniatur).
- Mengambil keputusan arsitektural eksplisit dan aman terhadap Render Pipeline (Jalur Utama: instalasi URP 17 via `migrate-birp-to-urp` + `urp-postprocessing` dengan fallback aman Built-in RP bila ada material pihak ketiga yang bermasalah).
- Memastikan seluruh material kustom (`Bambu.mat`, `Lampu_Jalan.mat`, `ValidMat.mat`, `InvalidMat.mat`, `VoxelCharacterCollection`) tetap ter-render bersih tanpa error pink shader.

**Step by Step:**
- [ ] **Step 1: Backup commit & audit kompatibilitas shader sebelum perubahan pipeline**
  Pastikan working tree bersih (`git status`) sebelum mengubah paket render. Periksa `Assets/VoxelCharacterCollection/` (memakai `Assets/VoxelCharacterCollection/SimpleToon/Shader/ToonLightBase.shader` `[Sudah Ada]`) dan `Assets/Materials/` (`Bambu.mat`, `Lampu_Jalan.mat`, `ValidMat.mat`, `InvalidMat.mat` `[Sudah Ada]`).
- [ ] **Step 2: Pasang `com.unity.render-pipelines.universal` & jalankan migrasi terarah (`migrate-birp-to-urp`)**
  Ikuti workflow `[Workspace Skill]` `migrate-birp-to-urp` & `unity-package-management`:
  - Install `com.unity.render-pipelines.universal` via `unityMCP` `manage_packages`.
  - Buat `PasarURPAsset.asset` + `PasarURP_Renderer.asset` di `PasarSpiritual/Assets/Settings/` `[Baru / Akan Dibuat]`, assign ke `GraphicsSettings` & `QualitySettings`.
  - Jalankan Render Pipeline Converter pada 4 material di `Assets/Materials/` & material FBX (untuk `VoxelCharacterCollection` `ToonLightBase.shader` bila tidak kompatibel URP, convert ke `Universal Render Pipeline/Lit` atau `Simple Lit` — terlebih `Roh_Leluhur` & `Roh_Pedagang` dari R2 akan menggantikannya).
  - *Fallback terkendali (bila terjadi regresi berat):* Rollback commit URP dan pasang package Post-Processing Built-in (`com.unity.postprocessing`) dengan `PostProcessLayer` + `PostProcessVolume` (Bloom + DepthOfField). Keputusan final dicatat di commit message.
- [ ] **Step 3: Konfigurasi `Global Volume` (`Bloom`, `DepthOfField`, `Tonemapping`, `ColorAdjustments`)**
  Ikuti `[Workspace Skill]` `urp-postprocessing` dan gunakan `unityMCP` `manage_graphics`:
  - Buat GameObject `Global PostVolume` di `GameplayDemo.unity` `[Sudah Ada]` dengan `VolumeProfile` `PasarDuskVolume.asset` `[Baru / Akan Dibuat]`.
  - `Bloom`: `Threshold = 0.9f`, `Intensity = 0.85f`, `Scatter = 0.65f`, tint hangat `#FFD9A0`.
  - `DepthOfField` (Mode `Bokeh` atau `Gaussian` ringan untuk diorama): set fokus di jarak kamera awal (`~34m` sesuai `CameraController.startDistance` di `GameplayDemo.unity`) dengan blur halus di tepi jauh & sangat dekat (efek Tilt-Shift mini).
  - `Tonemapping`: `ACES` untuk mencegah highlight lentera terlalu silau (*blown out*).
- [ ] **Step 4: Verifikasi zero pink shaders & FPS stabil**
  Jalankan Play Mode via `unityMCP` `manage_editor(play)` + `manage_profiler` + `read_console`. Pastikan 0 shader error, frame rate stabil, dan simpan tangkapan layar verifikasi dengan `manage_camera`.

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `migrate-birp-to-urp`, `urp-postprocessing`, `unity-package-management`, `craft-game-floors` (`references/scene-lighting.md`), `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`manage_packages`, `manage_graphics`, `manage_material`, `manage_camera`, `manage_profiler`, `manage_editor`, `read_console`)
- `[External Tool]`: Tidak ada

---

### Phase 2 — Kedalaman Town-Building ala *Oboro no Ichi*

**Phase Goals:**
1. Menghilangkan batas 9 item pada `HudUI` dengan `ScrollRect` + 3 tab kategori (`Esensial`, `Dekorasi`, `Jalan & Lampu`) dan mendaftarkan prefab siap pakai yang menganggur (`KolamAir`, `LampionGantung`, `PathBatu`, `WarungDupa`, `TiangLampuBatu`, `BangkuKayu`, dll).
2. Menghadirkan kontrol tempo ala *Oboro no Ichi*: `Pasar Terbuka / Tutup` (`MarketState`) dan kecepatan `1X / 2X`, lengkap dengan pengamanan *Review Focus #1* (tidak memicu penalti reputasi saat pasar ditutup di tengah transaksi).
3. Mengubah bangunan dekorasi menjadi sistem **Appeal / Ketenangan** fungsional (memengaruhi bonus transaksi & laju kunjungan roh) serta menyediakan `Bangku_Kayu` sebagai titik istirahat roh.
4. Menghadirkan item ke-3 (`Warung Dupa`), prop stok visual di meja stan, dan **Stall Upgrade Card** (`Lv 1 → Lv 2 → Lv 3` + wireframe emas) yang aman dari *Review Focus #2*.
5. Mengganti NPC Voxel generik dengan `Roh_Leluhur` & `Roh_Pedagang` yang bisa diklik untuk memunculkan `SpiritSpeechBubbleUI`, serta mengimplementasikan jalur batu + **Weighted A*** + **Symmetric `GridManager.Expand`** (*Review Focus #3*).

**Phase Step by Step (Ringkasan Eksekusi):**
Task 6 (`HudUI` Tab/Scroll + `MarketState` Open/Close & 2X) → Task 7 (Appeal Aura + `Bangku_Kayu` + `MainMenuUI` facts) → Task 8 (`Warung Dupa` + Visual Stock + `StallUpgradeCardUI`) → Task 9 (Nusantara Spirits AI + Speech Bubble) → Task 10 (Stone Paths + Weighted A* + Symmetric Grid Expand + Batch B Dressing).

**Phase Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `create-ui`, `craft-game-floors` (`references/playable-loop.md`, `references/game-feel.md`, `references/character-motion.md`), `fix-3d-physics-collisions`, `test-driven-development`, `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`create_script`, `apply_text_edits`, `script_apply_edits`, `manage_scene`, `manage_prefabs`, `manage_components`, `manage_scriptable_object`, `run_tests`, `read_console`), `figma_figma` (`get_design_context`, `get_screenshot`)
- `[External Tool]`: `MengTo/Skills` (`design-glass-game-hud`, `site-3d-game-structures`, `animate-3d-construction`)

---

#### Task 6: Refactor `HudUI` Catalog (`ScrollRect` + 3 Tab), Wire Prefab Siap Pakai, & `MarketState` (`Open/Close Market` + `1X/2X`)

**Goals:**
- Memecah batas 9 item pada `HudUI.BuildCatalog()` `[Sudah Ada]` dengan `ScrollRect` + 3 tab kategori (`Esensial`, `Dekorasi`, `Jalan & Lampu`) dalam gaya *true-black flat* (`UIKit.cs`).
- Mendaftarkan prefab siap pakai yang belum masuk `BuildingPlacer.catalog` (`Buildable_KolamAir`, `Buildable_LampionGantung`, `Buildable_PathBatu`, `Buildable_WarungDupa`, `Buildable_TiangLampuBatu`, `Buildable_BangkuKayu`, `Buildable_LampionUntai`, `Buildable_PohonSakura`, `Buildable_CandiMini`, dll).
- Mengimplementasikan `MarketState.cs` (`IsOpen`, `SpeedMultiplier` `1f`/`2f`, `SetMarketOpen(bool)`, `ToggleSpeed()`) beserta pill `Pasar Terbuka / Tutup` & tombol `1X / 2X` di `HudUI.cs` dengan proteksi **Review Focus #1**.

**Step by Step:**
- [ ] **Step 1: Tulis EditMode tests di `PasarCoreTests.cs` `[Sudah Ada]`**
  Tambahkan test:
  - `MarketState_CloseMarket_PreventsMissedSalePenalty()` (menutup pasar saat `Visitor` dalam `Phase.Walk`/`Buying` membatalkan penalti `-5 Reputasi` `MissedSale`).
  - `MarketState_ToggleSpeed_SwitchesBetween1xAnd2xAndRespectsPause()` (memastikan `Time.timeScale` menjadi `2f` saat `2X` & tetap `0f` jika `HudUI.Paused == true`).
  - `HudUI_CatalogSupportsMoreThanNineItems()` (memastikan `BuildingPlacer.catalog.Length > 9` dapat dibangun tanpa overlap y-koordinat).
  Jalankan `run_tests` dan pastikan gagal.
- [ ] **Step 2: Buat `PasarSpiritual/Assets/Scripts/Core/MarketState.cs` `[Baru / Akan Dibuat]`**
  Implementasikan singleton `MarketState`:
  - `public bool IsOpen { get; private set; } = true;`
  - `public float SpeedMultiplier { get; private set; } = 1f;` (`1f` atau `2f`)
  - `public void SetMarketOpen(bool open)` — memicu `OnMarketStateChanged` dan menerapkan `Time.timeScale = HudUI.Paused ? 0f : SpeedMultiplier`.
  - `public void ToggleSpeed()` — mengubah `SpeedMultiplier` `1f <-> 2f` & memperbarui `Time.timeScale` jika tidak pause.
- [ ] **Step 3: Perbarui `BuildingPlacer.cs` `[Sudah Ada]` & `Building.cs` `[Sudah Ada]` untuk kategori bangunan**
  Tambahkan `public enum BuildingCategory { Esensial, Dekorasi, JalanLampu }` di `Building.cs` dan field `public BuildingCategory category;` di `BuildingPlacer.Def` & `Building` (fallback otomatis dari `d.kind` / `d.production` / `d.gate`).
- [ ] **Step 4: Refactor `HudUI.BuildCatalog()` & tambah kontrol Market/Speed di `HudUI.cs` `[Sudah Ada]`**
  - Ganti loop statis `y = 74 + i * 58f` di `HudUI.cs:217` menjadi `ScrollRect` (`Viewport` + `RectMask2D` + `Content` dengan `VerticalLayoutGroup` & `ContentSizeFitter`) + 3 tombol tab filter (`Semua` / `Esensial` / `Dekorasi` / `Jalan & Lampu`) sehingga puluhan bangunan tampil rapi di `540x660`.
  - Tambahkan pill **Open/Close Market** (`Pasar Terbuka` aksen emas vs `Pasar Tutup` netral) di atas-tengah di bawah panel `Energi spiritual` (`HudUI.BuildEnergy()`), serta tombol **`1X / 2X`** di kiri-bawah (`HudUI.cs`).
  - Sinkronkan `HudUI.TogglePause()` agar saat resume mengembalikan `Time.timeScale = MarketState.Instance != null ? MarketState.Instance.SpeedMultiplier : 1f` (bukan hardcoded `1f`).
- [ ] **Step 5: Hubungkan `MarketState` di `VisitorSpawner.cs` `[Sudah Ada]` & `Visitor.cs` `[Sudah Ada]`**
  - Di `VisitorSpawner.Update()`: hentikan spawn roh baru jika `MarketState.Instance != null && !MarketState.Instance.IsOpen`.
  - Di `Visitor.MissedSale()` (`Visitor.cs:187`): jika `MarketState.Instance != null && !MarketState.Instance.IsOpen`, **lewati** `AddReputation(-5)` dan langsung panggil `GoLeave()` (memenuhi *Review Focus #1*).
- [ ] **Step 6: Daftarkan prefab baru ke `BuildingPlacer.catalog` di `GameplayDemo.unity` `[Sudah Ada]`**
  Tambahkan `Buildable_WarungDupa`, `Buildable_PathBatu`, `Buildable_LampionGantung`, `Buildable_KolamAir`, `Buildable_TiangLampuBatu`, `Buildable_BangkuKayu`, `Buildable_LampionUntai`, `Buildable_PohonSakura`, `Buildable_CandiMini`, `Buildable_GerbangMasuk` ke `BuildingPlacer.catalog` (total >= 18 item terkelompok rapi dalam 3 tab).
- [ ] **Step 7: Verifikasi EditMode tests & Console**
  Jalankan `run_tests(mode="EditMode")` dan `read_console`. Target: PASS, 0 error.

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `create-ui`, `craft-game-floors` (`references/playable-loop.md`), `test-driven-development`, `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`create_script`, `apply_text_edits`, `manage_scene`, `manage_components`, `run_tests`, `read_console`), `figma_figma` (`get_design_context`, `get_screenshot`)
- `[External Tool]`: `MengTo/Skills` (`design-glass-game-hud`)

---

#### Task 7: Dekorasi Fungsional (Appeal Aura), `Bangku_Kayu` Istirahat, & Pembaruan `MainMenuUI`

**Goals:**
- Mengubah seluruh bangunan dekorasi (`Pendopo`, `Gazebo`, `Hut`, `Sumur`, `KolamAir`, `Cart`, `PohonSakura`, `CandiMini`, `Lumbung`, `BangkuKayu`) menjadi pemberi **Appeal / Ketenangan** dengan radius grid nyata.
- Mengalikan reward transaksi stan produksi berdasarkan Appeal di sekitar sel stan dan meningkatkan frekuensi/batas kedatangan roh di `VisitorSpawner.cs` seiring naiknya `TotalAppeal`.
- Menambahkan perilaku duduk (`SitPoint`) pada `Bangku_Kayu` dan memperbarui fakta di `MainMenuUI.cs:55` `[Sudah Ada]` secara dinamis/akurat.

**Step by Step:**
- [ ] **Step 1: Tulis EditMode test di `PasarCoreTests.cs` `[Sudah Ada]`**
  Tambahkan `MarketState_AppealMultiplier_IncreasesWhenDecorationInRadius()` yang menempatkan `Pendopo` (`appealBonus = 15`, `appealRadius = 3`) di grid sebelah `Stand_Sesaji` dan memverifikasi `MarketState.RewardMultiplierForCell(stallCell) == 1.15f` (capped wajar mis. `1.75f` maks). Jalankan `run_tests` dan pastikan gagal.
- [ ] **Step 2: Tambah data Appeal & Rest Seat ke `Building.cs` `[Sudah Ada]`, `BuildingPlacer.cs` `[Sudah Ada]`, & verifikasi guard `PasarWorld.cs` `[Sudah Ada]`**
  - Di `Building.cs`: tambahkan `public int appealBonus = 0;`, `public int appealRadius = 0;`, `public bool isRestBench = false;`, dan helper `public Vector3 GetSeatPosition()`.
  - Di `BuildingPlacer.Def`: tambahkan `public int appealBonus;` dan `public int appealRadius;` agar tiap entri katalog di `GameplayDemo.unity` langsung mengonfigurasi nilai Appeal saat `Place()` (dengan `gate = false` untuk `Buildable_CandiMini.prefab` `[Baru / Akan Dibuat]`):
    - `Pendopo`: `+15` radius `3`; `KolamAir`: `+12` radius `3`; `CandiMini`: `+12` radius `2`; `Gazebo`: `+10` radius `2`; `PohonSakura`: `+8` radius `2`; `Sumur`/`Lumbung`/`BangkuKayu`: `+6` radius `2`; lentera (`LampuJalan`, `LampionGantung`, `TiangLampuBatu`, `LampionUntai`): `+4` radius `2`.
  - Pastikan guard `PasarWorld.cs:18` (`!t.name.ToLowerInvariant().Contains("candi")`) dari Task R1 sudah dipersempit menjadi `"candi_bentar"` / `"monumen_teleport"` agar `Candi_Mini` tidak pernah otomatis dipasangi komponen `Gate`.
- [ ] **Step 3: Implementasikan kalkulasi Appeal di `MarketState.cs` `[Baru / Akan Dibuat]` & `HudUI.cs` `[Sudah Ada]`**
  - Di `MarketState.cs`: tambahkan `public int TotalAppeal { get; private set; }`, `public void RecalculateAppeal()`, dan `public float RewardMultiplierForCell(Vector2Int cell)` (menjumlahkan `appealBonus` semua `Building` yang berjarak Chebyshev `<= appealRadius`, dikonversi menjadi `1f + Mathf.Min(0.75f, localAppeal / 100f)`).
  - Di `Visitor.FinishPurchase()` (`Visitor.cs` `[Sudah Ada]`): kalikan `reward` transaksi dengan `MarketState.Instance.RewardMultiplierForCell(stallCell)` dan dengan upgrade multiplier stan (Task 8).
  - Di `VisitorSpawner.cs` `[Sudah Ada]`: kurangi `spawnInterval` secara halus seiring naiknya `TotalAppeal` (mis. `Mathf.Clamp(6f - totalAppeal * 0.03f, 2.5f, 6f)`) dan naikkan `maxConcurrent` bertahap (`6` hingga `12`).
  - Di `HudUI.cs`: tampilkan label `Ketenangan +<TotalAppeal>` di sebelah indikator `Reputasi` pada header atas-tengah.
- [ ] **Step 4: Perbarui `MainMenuUI.cs` `[Sudah Ada]` (baris 55)**
  Sinkronkan panel fakta kanan-bawah dari hardcoded `"9"` ke jumlah aktual bangunan di katalog (atau angka terukur yang akurat seperti `"18+"` / dibaca dari config) dan pastikan copy menyebut `"Roh Leluhur & Pedagang"`.
- [ ] **Step 5: Verifikasi EditMode tests & Console**
  Jalankan `run_tests(mode="EditMode")` (PASS) dan `read_console` (0 error).

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `craft-game-floors` (`references/playable-loop.md`, `references/game-feel.md`), `test-driven-development`, `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`apply_text_edits`, `script_apply_edits`, `manage_scene`, `run_tests`, `read_console`)
- `[External Tool]`: `MengTo/Skills` (`site-3d-game-structures`)

---

#### Task 8: `Warung Dupa` (Item ke-3), Visual Stock di Stan, & Clickable `StallUpgradeCardUI` (Golden Wireframe)

**Goals:**
- Menambahkan item produksi ke-3 **`Dupa`** (`ItemType.Dupa`) via `Buildable_WarungDupa.prefab` dengan `productionTime = 7f`, `rewardMin = 5`, `rewardMax = 9`.
- Menampilkan prop stok visual 3D (`Prop_Sesaji_Tray`, `Prop_Batik_Gulung`, `Prop_Dupa_Bundle` dari Task R3) secara nyata di atas meja stan sesuai jumlah stok (`0..maxStack`).
- Mengimplementasikan `StallUpgradeCardUI.cs` ala *Oboro no Ichi* (`ss_dbc63ec3`) lengkap dengan **golden wireframe bounding box** (`LineRenderer`) di sekeliling stan terpilih, tombol `Upgrade Level` (`Lv 1 → Lv 2` `1.25x` reward & `-15%` prodTime; `Lv 2 → Lv 3` `1.5x` reward & `-30%` prodTime), tombol `Pindah` & `Jual 40%`, serta proteksi **Review Focus #2** (menjual/memindah stan menutup kartu dengan bersih).

**Step by Step:**
- [ ] **Step 1: Tulis EditMode tests di `PasarCoreTests.cs` `[Sudah Ada]`**
  Tambahkan test:
  - `ProductionBuilding_Upgrade_ScalesRewardAndCapsAtLevel3()` (cek Lv1 `1.0x` → Lv2 `1.25x` → Lv3 `1.5x`, `maxStack` naik dari `2` ke `3` di Lv3, `CanUpgrade == false` di Lv3, `CurrencyManager.Spend` terpanggil).
  - `StallUpgradeCardUI_TargetDestroyedOrSold_HidesWithoutException()` (*Review Focus #2*: memanggil `BuildingPlacer.OnBuildingRemoved` atau menghancurkan `ProductionBuilding` target saat kartu terbuka harus menyembunyikan kartu & menonaktifkan wireframe dengan 0 exception).
  Jalankan `run_tests` dan pastikan gagal.
- [ ] **Step 2: Perbarui `PasarSpiritual/Assets/Scripts/Buildings/ProductionBuilding.cs` `[Sudah Ada]` & wiring di `BuildingPlacer.cs` `[Sudah Ada]`**
  - Tambahkan `public enum ItemType { Sesaji, Batik, Dupa }`, `public ItemType itemType;`, `public int level = 1;`, `public const int MaxLevel = 3;`, serta field opsional `[SerializeField] Transform[] stockVisuals;` dan `[SerializeField] GameObject upgradeLv2, upgradeLv3;`.
  - **Auto-bind runtime (penting karena prefab `Buildable_*.prefab` saat ini `scripts=[]` dan `BuildingPlacer.Place()` di `BuildingPlacer.cs:208` memanggil `go.AddComponent<ProductionBuilding>()`):**
    - Di `ProductionBuilding.Awake()` / `Start()`: lakukan auto-bind `stockVisuals` dari child transforms `transform.Find("Stock_1")`, `Stock_2`, `Stock_3` (jika belum diisi di Inspector) serta `upgradeLv2 = transform.Find("Upgrade_Lv2")?.gameObject` dan `upgradeLv3 = transform.Find("Upgrade_Lv3")?.gameObject` (pastikan awalnya non-aktif sesuai `level`).
    - Di `BuildingPlacer.Place()` (`BuildingPlacer.cs:206-213`) dan `RestoreFromSave()` (Task 12): gunakan `var p = go.GetComponent<ProductionBuilding>() ?? go.AddComponent<ProductionBuilding>();` (mencegah komponen ganda bila prefab diberi `ProductionBuilding`) dan petakan secara eksplisit `d.item` → `p.itemType` (mis. `ParseItemType(d.item)` untuk `"Sesaji Bunga"` → `ItemType.Sesaji`, `"Kain Batik"` → `ItemType.Batik`, `"Dupa"` → `ItemType.Dupa`).
  - Properti & method:
    - `public bool CanUpgrade => level < MaxLevel;`
    - `public int UpgradeCost => Mathf.Max(20, cost * (level + 1));`
    - `public float RewardMultiplier => 1f + (level - 1) * 0.25f;`
    - `public float EffectiveProductionTime => productionTime * (level == 1 ? 1f : level == 2 ? 0.85f : 0.70f);`
    - `public int Stock => stock;`
    - `public bool TryUpgrade(CurrencyManager cm)`: kurangi energi, naikkan `level++`, `maxStack = level >= 3 ? 3 : 2`, aktifkan `upgradeLv2` / `upgradeLv3` (`Upgrade_Lv2` / `Upgrade_Lv3`), mainkan `AudioManager.Instance?.PlaySfx(SfxId.Upgrade)` + `VFX_PurchaseSparkle`.
  - Di `Update()` & `TryTakeItem()`: sinkronkan tampilan array `stockVisuals` (`Stock_1..3`) agar hanya anak ke-`0..stock-1` yang aktif.
- [ ] **Step 3: Pisahkan Klik-Inspeksi vs Pindah di `BuildingPlacer.cs` `[Sudah Ada]`**
  Saat ini `BuildingPlacer.TryPickUp()` (`BuildingPlacer.cs:130`) langsung mengangkat bangunan pada LMB down! Refactor dengan perubahan minimal yang elegan:
  - Klik kiri singkat pada `Building` milik player membuka **Inspeksi (`SelectBuilding(b)`)** → jika `ProductionBuilding`, tampilkan `StallUpgradeCardUI.Show(pb)` + golden wireframe; jika dekorasi, tampilkan ringkasan Appeal + tombol `Pindah` / `Jual`.
  - Ekstrak logika angkat bangunan dari `TryPickUp()` (`BuildingPlacer.cs:130`) ke `public void StartMove(Building b)` `[Baru / Akan Dibuat — ekstrak dari TryPickUp()]`, yang dipanggil oleh tombol `Pindah` di kartu (atau drag LMB > 10px / tombol hotkey `M`) sehingga mekanik `HandleMove()` (`BuildingPlacer.cs:147`), `CancelMove()` (`BuildingPlacer.cs:169`), dan `EndMove()` (`BuildingPlacer.cs:176`) lama tetap utuh 100%.
  - Tambahkan `public static event System.Action<Building> OnBuildingRemoved;` yang dipanggil di `TrySell()` dan `StartMove(Building b)`.
- [ ] **Step 4: Implementasikan `PasarSpiritual/Assets/Scripts/UI/StallUpgradeCardUI.cs` `[Baru / Akan Dibuat]`**
  Ikuti pola `MengTo/Skills` `design-glass-game-hud` & *Oboro no Ichi* (`ss_dbc63ec3`) di atas `UIKit.cs` `[Sudah Ada]`:
  - Kartu *world-anchored* via `Camera.main.WorldToScreenPoint(target.transform.position + Vector3.up * 2.2f)`, di-clamp ke batas layar `1920x1080` dan otomatis *flip* ke bawah bila terlalu dekat tepi atas.
  - Konten (membaca `target.itemType` / `target.itemName`, `target.Stock` / `target.maxStack`, dan `target.level` yang sudah di-wire di Step 2): Nama stan + badge `Lv N`, Item (`Sesaji Bunga` / `Kain Batik` / `Dupa`), `Stok x / y`, `Nilai x1 -> x1.25`, tombol **`Upgrade [Cost]`**, tombol **`Pindah`** (memanggil `BuildingPlacer.Instance.StartMove(target)`), tombol **`Jual (+40%)`**.
  - **Golden Wireframe Bounding Box:** komponen `LineRenderer` (`width = 0.04f`, warna `UIKit.Accent` `#F2B33D`) menggambar 12 rusuk kubus `Collider/Renderer.bounds` di sekitar stan terpilih.
  - Subscribe ke `BuildingPlacer.OnBuildingRemoved` dan cek `if (target == null)` di `Update()` agar aman terhadap *Review Focus #2*.
- [ ] **Step 5: Verifikasi EditMode tests & Play Mode inspeksi**
  Jalankan `run_tests(mode="EditMode")` (PASS) dan uji klik stan + upgrade + jual di Editor Play Mode (`read_console` 0 error).

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `create-ui`, `craft-game-floors` (`references/game-feel.md`), `test-driven-development`, `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`create_script`, `apply_text_edits`, `script_apply_edits`, `manage_prefabs`, `manage_components`, `run_tests`, `read_console`), `figma_figma` (`get_design_context`, `get_screenshot`)
- `[External Tool]`: `MengTo/Skills` (`design-glass-game-hud`, `animate-3d-construction`)

---

#### Task 9: Integrasi Roh Nusantara (`Roh_Leluhur` & `Roh_Pedagang`), Duduk di Bangku & `SpiritSpeechBubbleUI`

**Goals:**
- Menggantikan 6 karakter Voxel generik di `VisitorSpawner.visitorPrefabs` dengan `NPC_RohLeluhur.prefab` & `NPC_RohPedagang.prefab` (hasil Task R2), lengkap dengan `VFX_SpiritAura`.
- Menambahkan `enum SpiritArchetype { RohLeluhur, RohPedagang }` pada `Visitor.cs`: `RohLeluhur` mengutamakan `Sesaji Bunga` (juga menerima `Dupa`), `RohPedagang` mengutamakan `Kain Batik` (juga menerima `Dupa`).
- Menambahkan perilaku **duduk di `Bangku_Kayu`** saat `Phase.Dwell` (mengaktifkan `Animator.SetBool("Sitting", true)`) serta ikon/teks item mengambang dan **`SpiritSpeechBubbleUI.cs`** ketika pemain mengklik roh.

**Step by Step:**
- [ ] **Step 1: Tulis EditMode test di `PasarCoreTests.cs` `[Sudah Ada]`**
  Tambahkan `Visitor_ItemPreference_MatchesArchetypeAndAcceptsDupa()` yang menguji fungsi penentuan preferensi item untuk `RohLeluhur` (`Sesaji Bunga` / `Dupa`) dan `RohPedagang` (`Kain Batik` / `Dupa`). Jalankan `run_tests` dan pastikan gagal.
- [ ] **Step 2: Perbarui `PasarSpiritual/Assets/Scripts/NPC/Visitor.cs` `[Sudah Ada]`**
  - Tambahkan `public enum SpiritArchetype { RohLeluhur, RohPedagang }` dan `public SpiritArchetype archetype;`.
  - Tambahkan method static/public `GetPreferredItems(SpiritArchetype a)` (Leluhur: `Sesaji Bunga` prioritas utama, `Dupa` sekunder; Pedagang: `Kain Batik` prioritas utama, `Dupa` sekunder).
  - Perbarui `Visitor.FindStall()` (`Visitor.cs:78-89`, yang sebelumnya hanya memfilter `if (!pb.HasStock || pb.itemName != desiredItem) continue;` di `Visitor.cs:84`) agar memfilter berdasarkan `GetPreferredItems(archetype)` + `desiredItem` (utamakan item primer/desiredItem berstok; jika tidak tersedia, terima item sekunder `Dupa` yang berstok).
  - Di `GoWander()`: jika ada `Building` dengan `isRestBench == true` di dalam jarak `12m` yang belum dipakai roh lain, arahkan roh menuju `GetSeatPosition()` dan saat `Phase.Dwell` aktifkan `anim.SetBool("Sitting", true)` sambil menghadap arah depan bangku (reset `Sitting = false` saat kembali ke `Idle`).
  - Di `FinishPurchase()`: panggil `VFX_PurchaseSparkle`, `AudioManager.Instance?.PlaySfx(SfxId.Purchase)`, dan kalikan `reward` dengan `target.RewardMultiplier * MarketState.Instance.RewardMultiplierForCell(stallCell)`.
- [ ] **Step 3: Buat `PasarSpiritual/Assets/Scripts/UI/SpiritSpeechBubbleUI.cs` `[Baru / Akan Dibuat]`**
  - Sistem *world-anchored* uGUI (`UIKit.Plate` / `UIKit.Rounded` + label teks + tombol tutup `x` ala *Oboro* `ss_4c6a95c9`) yang mengikuti `Transform target` selama `3.5s` dengan offset layar atas dan clamp tepi layar.
  - Kumpulan dialog Nusantara hangat per archetype (minimal 5 kalimat untuk `RohLeluhur` dan 5 kalimat untuk `RohPedagang`, mis. *"Aroma melati ini membawaku pulang ke masa silam..."*, *"Kain batik di sini halus sekali tenunannya!"*, *"Pasar malam ini terasa damai dan penuh berkah."*).
  - Deteksi klik LMB pada `Visitor` melalui `CapsuleCollider` saat `BuildingPlacer` tidak sedang `Busy`/`Cleaning` dan tidak mengenai `Building`.
- [ ] **Step 4: Wire `NPC_RohLeluhur.prefab` & `NPC_RohPedagang.prefab` ke `VisitorSpawner.cs` & `GameplayDemo.unity` `[Sudah Ada]`**
  - Ganti array `visitorPrefabs` di `VisitorSpawner` pada `GameplayDemo.unity` dari 6 Voxel prefabs menjadi `NPC_RohLeluhur.prefab` dan `NPC_RohPedagang.prefab` (set `archetype` masing-masing di prefab).
  - Perbarui `PasarSpiritual/Assets/Scripts/NPC/VisitorSpawner.cs` `[Sudah Ada]` (`VisitorSpawner.cs:27, 35-41`): hapus/ganti `v.desiredItem = RandomItem();` yang sebelumnya menimpa item secara acak tanpa melihat archetype. Ganti dengan pemilihan sadar-archetype (`PickPreferredItem(v.archetype)`: ambil irisan `Visitor.GetPreferredItems(v.archetype)` dengan item `ProductionBuilding` aktif di peta, atau fallback ke preferensi utama `GetPreferredItems(v.archetype)[0]`) sehingga preferensi `RohLeluhur` dan `RohPedagang` selalu konsisten.
  - Opsional non-blocking: gunakan 3 prefab `NPC_Merchant_Chef.prefab`, `NPC_Merchant_Farmer.prefab`, `NPC_Merchant_Wizard.prefab` `[Sudah Ada]` hanya bila ingin menempatkan penjaga stan statis di sebelah 3 stan produksi (dengan script ringan `StallKeeper` terpisah, bukan `Visitor.cs`).
- [ ] **Step 5: Verifikasi EditMode tests & Play Mode**
  Jalankan `run_tests(mode="EditMode")` (PASS) dan uji klik roh + duduk di bangku (`read_console` 0 error).

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `create-ui`, `craft-game-floors` (`references/character-motion.md`), `test-driven-development`, `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`create_script`, `apply_text_edits`, `manage_scene`, `manage_prefabs`, `manage_components`, `manage_animation`, `run_tests`, `read_console`)
- `[External Tool]`: `MengTo/Skills` (`design-glass-game-hud`)

---

#### Task 10: Stone Pathways (`Path_Batu`/`Path_Jalan`), Weighted A*, Symmetric `GridManager.Expand` & Scene Dressing Batch B

**Goals:**
- Memungkinkan pemain memasang ubin jalan batu (`Buildable_PathBatu.prefab` & `Buildable_PathJalan.prefab`) di grid sebagai lapisan jalan yang **dapat dilewati roh** (`isWalkablePath = true`) namun tidak ditumpuk bangunan lain.
- Meng-upgrade `GridPath.cs` `[Sudah Ada]` dari BFS 4-arah menjadi **Weighted A\*** (`cost = 0.65f` di jalan batu vs `1.0f` di rumput) dan memberi roh bonus kecepatan **+35%** saat berjalan di atas jalan batu.
- Mengubah `GridManager.Expand(int step = 2)` `[Sudah Ada]` dari asimetris (`+X/+Z` saja) menjadi **simetris** dengan mempertahankan posisi dunia bangunan yang sudah berdiri (*Review Focus #3*), serta menempatkan prop Batch B di `GameplayDemo.unity`.

**Step by Step:**
- [ ] **Step 1: Tulis EditMode tests di `PasarCoreTests.cs` `[Sudah Ada]`**
  Tambahkan test:
  - `GridManager_SymmetricExpand_PreservesExistingBuildingWorldPosAndCellOf()` (*Review Focus #3*: pasang bangunan di `(2,2)`, catat `worldPos`, panggil `Expand(2)`, pastikan posisi dunia bangunan tetap sama dan `CellOf(b)` mengembalikan indeks baru yang memetakan balik ke `worldPos` identik, serta `gridWidth` bertambah `+2`).
  - `GridPath_WeightedAStar_PrefersStonePathOverLongerGrass()` (pasang koridor `PathBatu` berbelok sedikit vs jalur rumput langsung, pastikan A* memilih koridor jalan batu karena bobot `0.65f` lebih murah).
  Jalankan `run_tests` dan pastikan gagal.
- [ ] **Step 2: Refactor `PasarSpiritual/Assets/Scripts/Core/GridManager.cs` `[Sudah Ada]`**
  - Tambahkan array terpisah `private Building[,] pathGrid;` (`maxWidth x maxHeight`) untuk bangunan dengan `isWalkablePath == true`, dan method `public bool IsPath(int x, int y)`, `public List<Building> GetAllBuildings()`, `public void RestoreSize(int w, int h)`.
  - Perbarui `CanPlace()`, `PlaceBuilding()`, `RemoveBuilding()`, `Blocked()`:
    - Jalan batu mengisi `pathGrid` (bisa dilewati roh, `Blocked()` tetap `false`), namun mencegah bangunan solid dipasang di atasnya (dan sebaliknya).
  - Perbarui `Expand(int step = 2)` untuk **ekspansi simetris**:
    - Hitung `newOffX = (maxWidth - newWidth) / 2`, `newOffY = (maxHeight - newHeight) / 2`.
    - Karena rumus `GridToWorld(x, y)` memakai `(x + offX - maxWidth * 0.5f + 0.5f) * tileSize`, bangunan lama pada slot array fisik `[i, j]` **tidak perlu dipindahkan** di ruang array/dunia! Cukup perbarui `offX = newOffX`, `offY = newOffY`, `gridWidth = newWidth`, `gridHeight = newHeight`. Verifikasi bahwa `CellOf(b)` kini otomatis mengembalikan `(i - newOffX, j - newOffY)` dan `GridToWorld` menghasilkan posisi dunia yang persis sama!
- [ ] **Step 3: Upgrade `PasarSpiritual/Assets/Scripts/Core/GridPath.cs` `[Sudah Ada]` ke Weighted A\* & speed boost di `Visitor.cs`**
  - Implementasikan A* dengan priority queue / sorted list + heuristik Manhattan (`Mathf.Abs(dx) + Mathf.Abs(dy)`) * `0.65f` (admissible heuristic karena biaya minimum per langkah adalah `0.65f`).
  - Biaya langkah ke `(nx, ny)`: `gm.IsPath(nx, ny) ? 0.65f : 1.0f`.
  - Di `Visitor.FollowPath()` (`Visitor.cs:133`): cek sel saat ini dengan `gm.WorldToGrid(transform.position, out cx, out cy)` & `gm.IsPath(cx, cy)`; bila `true`, kalikan `speed * 1.35f`.
- [ ] **Step 4: Scene Dressing Batch B di `GameplayDemo.unity` `[Sudah Ada]`**
  Tempatkan prop Batch B di pinggir grid/latar luar `GameplayDemo.unity` (`Pegunungan.fbx`, `Gunung.fbx`, `Rumah_Warga_Jawa.fbx` sebagai skyline luar area buildable; `Jembatan_Kayu`, `Papan_Nama_Pasar`, `Umbul_Umbul` masuk katalog tab `Dekorasi`). Tambahkan visual grid boundary border halus (`LineRenderer` di tepi `gridWidth x gridHeight`) yang otomatis membesar ketika `ExpandLand()` dipanggil.
- [ ] **Step 5: Verifikasi EditMode tests & Console**
  Jalankan `run_tests(mode="EditMode")` (PASS) dan `read_console` (0 error).

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `craft-game-floors` (`references/playable-loop.md`), `test-driven-development`, `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`apply_text_edits`, `script_apply_edits`, `manage_scene`, `manage_gameobject`, `run_tests`, `read_console`)
- `[External Tool]`: Tidak ada (Weighted A* custom di atas `GridManager` mempertahankan performa ringan tanpa overhead NavMesh runtime baking)

---

### Phase 3 — Progresi, Mode Permainan, Time-of-Day Dial, Photo Mode & Save/Load

**Phase Goals:**
1. Menghadirkan 2 mode bermain di `MainMenuUI.cs` & `StartPanelUI.cs`: **Mode Normal** (target milestone `100 → 200 → 350 → 550`, bangunan tingkat lanjut terbuka bertahap per milestone) dan **Mode Bebas / Sandbox** (energi tak terbatas / semua bangunan terbuka untuk berkreasi bebas).
2. Menghadirkan fitur signature *Oboro no Ichi* di pojok kiri-bawah HUD: **Time-of-Day Dial + Lock** (`Pagi` / `Siang` / `Senja` / `Malam` dengan interpolasi `Sunset_Sun`, warna sky/ambient, fog, & otomatis menyalakan/mematikan lentera saat malam/senja) serta **Photo Mode** (sembunyikan seluruh HUD, bebas geser/zoom kamera, & simpan screenshot ke `Pictures`/`persistentDataPath`).
3. Menghadirkan sistem **Save / Load JSON (`SaveManager.cs`)** yang tangguh: menyimpan state pasar, tombol `Simpan` + auto-save di `HudUI`, tombol `Lanjutkan` di `MainMenuUI`, dan tahan terhadap file hilang/korup (*Review Focus #4*).

**Phase Step by Step (Ringkasan Eksekusi):**
Task 11 (Normal vs Free Mode + `TimeOfDayController` + `PhotoModeController`) → Task 12 (`SaveManager.cs` JSON + AutoSave + `Lanjutkan`).

**Phase Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `create-ui`, `craft-game-floors` (`references/scene-lighting.md`, `references/camera-rigs.md`, `references/game-shell.md`), `test-driven-development`, `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`create_script`, `apply_text_edits`, `script_apply_edits`, `manage_scene`, `manage_components`, `manage_camera`, `run_tests`, `read_console`)
- `[External Tool]`: `MengTo/Skills` (`design-glass-game-hud`)

---

#### Task 11: Normal vs Free Mode, `TimeOfDayController` (Dial + Lock), & `PhotoModeController`

**Goals:**
- Memisahkan `Mode Normal` (progresi milestone dengan unlock bangunan per milestone `1..4`) vs `Mode Bebas` (sandbox tanpa Game Over & seluruh katalog terbuka sejak awal) yang dipilih dari `MainMenuUI.cs` / `StartPanelUI.cs`.
- Mengimplementasikan `TimeOfDayController.cs` dengan siklus 4 fase (`Pagi`, `Siang`, `Senja`, `Malam`), **Dial manual + tombol Lock** di kiri-bawah `HudUI.cs`, serta toggle otomatis cahaya `PointLight` lentera saat `Senja`/`Malam`.
- Mengimplementasikan `PhotoModeController.cs` untuk menyembunyikan seluruh UI HUD, memperluas batas zoom/tilt kamera sementara, dan mengambil tangkapan layar bersih (`ScreenCapture.CaptureScreenshot`).

**Step by Step:**
- [ ] **Step 1: Tulis EditMode tests di `PasarCoreTests.cs` `[Sudah Ada]`**
  Tambahkan test:
  - `GameMode_FreeMode_UnlocksAllCatalogAndPreventsLose()` (cek di Free Mode seluruh `unlockMilestone` terbuka dan `Spend` tidak memicu `Lost = true`).
  - `TimeOfDayController_SetPresetAndLock_UpdatesNormalizedTimeAndStopsCycle()` (cek preset `Malam` -> `timeOfDay ~0.88f`, `Locked = true` menahan nilai saat `Update` berjalan).
  Jalankan `run_tests` dan pastikan gagal.
- [ ] **Step 2: Tambah `GameMode` & unlock milestone ke `GameSession.cs`, `CurrencyManager.cs`, `BuildingPlacer.cs`, `MainMenuUI.cs`**
  - Di `GameSession.cs` `[Sudah Ada]`: tambah `public enum PlayMode { Normal, Bebas }` dan `public static PlayMode SelectedMode { get; set; } = PlayMode.Normal;`.
  - Di `CurrencyManager.cs` `[Sudah Ada]`: jika `GameSession.SelectedMode == PlayMode.Bebas`, abaikan `CheckLose()` & `Earn()` win screen (atau tampilkan mode sandbox) dan beri modal awal besar (`9999`).
  - Di `BuildingPlacer.Def` (`BuildingPlacer.cs` `[Sudah Ada]`): tambah `public int unlockMilestone = 1;` (mis. `Stand_Sesaji`/`Path_Batu`/`LampuJalan` = `1`; `Warung_Kerajinan`/`Gazebo`/`BangkuKayu` = `1`; `WarungDupa`/`KolamAir`/`PohonSakura` = `2`; `Pendopo`/`CandiMini`/`LampionUntai` = `3`). Di `HudUI.BuildCatalog()`, kunci tombol jika `milestone < d.unlockMilestone` pada `PlayMode.Normal` dengan label `"Buka di Sesi X"`.
  - Di `MainMenuUI.cs` `[Sudah Ada]` (`MainMenuUI.cs:33-36` saat ini menempatkan tombol di `y = 596 + i * 58`, yaitu `596, 654, 712` di bawah tagline `y = 506`): tambahkan toggle segmented horizontal **`Mode Normal | Mode Bebas`** di `y = 542` (tinggi `34f`, lebar `420f`, x = `120`) **di atas** daftar tombol utama (`y = 596`), sehingga sama sekali tidak bertabrakan dengan tombol menu pada `y >= 596`.
- [ ] **Step 3: Implementasikan `PasarSpiritual/Assets/Scripts/World/TimeOfDayController.cs` `[Baru / Akan Dibuat]`**
  - Kelola `float NormalizedTime` `[0..1)` (`0.25 = Pagi`, `0.5 = Siang`, `0.72 = Senja`, `0.90 = Malam`), `bool Locked`, dan `float cycleDurationSeconds = 180f`.
  - Interpolasikan `Directional Light` (`Sunset_Sun`) `transform.rotation`, `color`, `intensity`, `RenderSettings.ambientLight`, `RenderSettings.fogColor`, dan `Camera.main.backgroundColor` secara halus.
  - Kontrol nyala lentera (`Light` di `Buildable_LampuJalan`, `LampionGantung`, `TiangLampuBatu`, `LampionUntai`, `PropLampion`, `RedLantern`): aktif penuh saat `NormalizedTime >= 0.65f || NormalizedTime <= 0.18f` (Senja & Malam), redup/mati saat Siang terik.
- [ ] **Step 4: Implementasikan `PasarSpiritual/Assets/Scripts/Core/PhotoModeController.cs` `[Baru / Akan Dibuat]` & tombol HUD kiri-bawah**
  - Di `HudUI.cs` `[Sudah Ada]`: buat kelompok tombol vertikal kiri-bawah ala *Oboro* (`ss_119185f6`): `1X/2X` speed, `Dial Waktu` (`Pagi`/`Siang`/`Senja`/`Malam` + toggle `Kunci`), tombol `Mode Foto`, dan toggle `Tampilkan/Sembunyikan Foliage`.
  - **Penting (`HudUI.Update()` vs Photo Mode):** Di `HudUI.cs:335-336`, `Update()` setiap frame mengevaluasi `bool shouldShow = session != null && session.Started && !over; if (shouldShow != shown) SetVisible(shouldShow);`. Tambahkan guard `&& !(PhotoModeController.Instance != null && PhotoModeController.Instance.IsActive)` ke `shouldShow` agar `HudUI.Update()` tidak langsung memaksa HUD tampil kembali pada frame berikutnya saat Mode Foto aktif.
  - Saat `PhotoMode` aktif: sembunyikan Canvas HUD (`SetVisible(false)` tanpa memicu `Pause`), tampilkan bar mini transparan `[Ambil Foto (F12)] · [Esc Keluar Mode Foto]`, simpan PNG ke `Application.persistentDataPath/Photos/PasarSpiritual_yyyyMMdd_HHmmss.png` + toast konfirmasi.
- [ ] **Step 5: Verifikasi EditMode tests & Play Mode**
  Jalankan `run_tests(mode="EditMode")` (PASS) dan uji siklus waktu + Photo Mode di Editor (`read_console` 0 error).

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `create-ui`, `craft-game-floors` (`references/scene-lighting.md`, `references/camera-rigs.md`), `test-driven-development`, `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`create_script`, `apply_text_edits`, `manage_scene`, `manage_components`, `manage_camera`, `run_tests`, `read_console`)
- `[External Tool]`: `MengTo/Skills` (`design-glass-game-hud`)

---

#### Task 12: Sistem Save/Load JSON (`SaveManager.cs`), Auto-Save Milestone & Tombol `Lanjutkan`

**Goals:**
- Mengimplementasikan serialisasi penuh state permainan ke JSON (`Application.persistentDataPath/pasar_save.json`) via `SaveManager.cs`: energi, reputasi, milestone, served, mode permainan, waktu (`NormalizedTime` + `Locked`), ukuran grid (`gridWidth`, `gridHeight`), serta daftar bangunan (`buildingId`, `cellX`, `cellY`, `yaw`, `level`, `stock`).
- Mengaktifkan tombol **`Lanjutkan`** di `MainMenuUI.cs` `[Sudah Ada]` hanya jika `SaveManager.HasValidSave()` bernilai `true`.
- Memenuhi **Review Focus #4**: file save hilang, kosong, atau korup JSON tidak boleh memicu exception, dan `TryLoad()` mengembalikan `false` dengan aman.

**Step by Step:**
- [ ] **Step 1: Tulis EditMode tests di `PasarCoreTests.cs` `[Sudah Ada]`**
  Tambahkan test:
  - `SaveManager_RoundTrip_PreservesEnergyMilestoneGridAndBuildings()` (serialisasi `PasarSaveData` ke file sementara, deserialisasi ulang, dan pastikan `energy`, `reputation`, `milestone`, `gridWidth`, `timeOfDay`, serta daftar `SavedBuilding` identik).
  - `SaveManager_CorruptOrMissingFile_ReturnsFalseWithoutThrowing()` (*Review Focus #4*: uji path non-existent, string kosong `""`, dan JSON rusak `"{bad json"` -> semuanya mengembalikan `false` tanpa throw).
  Jalankan `run_tests` dan pastikan gagal.
- [ ] **Step 2: Buat `PasarSpiritual/Assets/Scripts/Core/SaveManager.cs` `[Baru / Akan Dibuat]`**
  Definisikan `[System.Serializable] public class PasarSaveData` & `SavedBuilding` (`string labelOrId`, `int cellX`, `int cellY`, `float yaw`, `int level`, `int stock`):
  - `public static string DefaultSavePath => Path.Combine(Application.persistentDataPath, "pasar_save.json");`
  - `public static bool LoadRequested { get; set; }` (flag ketika user klik `Lanjutkan` di `MainMenu`).
  - `public static bool Save(string path = null)` (menggunakan `JsonUtility.ToJson(data, true)` dalam `try/catch`).
  - `public static bool TryLoad(out PasarSaveData data, string path = null)` (validasi `File.Exists`, `!string.IsNullOrWhiteSpace`, `try/catch JsonUtility.FromJson`, dan validasi `data != null && data.version > 0 && data.gridWidth >= 10`).
  - `public static bool HasValidSave(string path = null)`
- [ ] **Step 3: Tambah `LoadState` & `Restore` pada `CurrencyManager.cs`, `GridManager.cs`, `BuildingPlacer.cs`, `GameSession.cs`**
  - Di `CurrencyManager.cs` `[Sudah Ada]`: tambah `public void LoadState(int energy, int reputation, int milestone, int served)`.
  - Di `GridManager.cs` `[Sudah Ada]`: tambah `public void RestoreSize(int width, int height)` yang men-set ulang `gridWidth`, `gridHeight`, `offX`, `offY`, dan `grid`/`pathGrid` secara bersih.
  - Di `BuildingPlacer.cs` `[Sudah Ada]`: tambah `public void RestoreFromSave(PasarSaveData data)` yang mencari `Def` dari `catalog`, meng-instantiate prefab di sel `(cellX, cellY)` + `yaw`, memulihkan `level` & `stock`, serta mendaftarkan `Gate` bila `d.gate == true`.
  - Di `GameSession.cs` `[Sudah Ada]`: jika `SaveManager.LoadRequested && SaveManager.TryLoad(out var data)` saat `GameplayDemo` dimulai, langsung pulihkan state dan lewati `StartPanelUI` (`Begin()`).
- [ ] **Step 4: Wire tombol `Simpan` di `HudUI.cs` `[Sudah Ada]`, Auto-Save di `EndScreenUI.cs` `[Sudah Ada]`, & `Lanjutkan` di `MainMenuUI.cs` `[Sudah Ada]`**
  - Di `HudUI.cs`: tambahkan tombol `Simpan` pada menu `Jeda` (`BuildPause()`) dan ikon cepat di bar kanan-atas, plus pesan toast `"Pasar tersimpan."` selama 2 detik.
  - Di `EndScreenUI.cs` / `CurrencyManager.cs`: panggil `SaveManager.Save()` otomatis saat naik milestone (`NextMilestone()`).
  - Di `MainMenuUI.cs`: ubah daftar tombol menjadi `{ "Lanjutkan", "Mulai Baru", "Pengaturan", "Keluar" }` dengan tata letak non-overlapping `y = 596 + i * 50` (`596, 646, 696, 746`, tinggi klik `46f`) di bawah segmented toggle `Mode Normal | Mode Bebas` (`y = 542`, jauh di atas footer kredit `y = 1014`). Tombol `Lanjutkan` tampil aktif dengan aksen emas jika `SaveManager.HasValidSave()`, atau redup/disabled jika belum ada save.
- [ ] **Step 5: Verifikasi EditMode tests & round-trip Save/Load**
  Jalankan `run_tests(mode="EditMode")` (PASS) dan uji `Simpan -> Keluar ke Menu -> Lanjutkan` di Play Mode (`read_console` 0 error).

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `create-ui`, `craft-game-floors` (`references/game-shell.md`), `test-driven-development`, `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`create_script`, `apply_text_edits`, `script_apply_edits`, `run_tests`, `read_console`, `manage_editor`)
- `[External Tool]`: Tidak ada

---

### Phase 4 — QA Otomatis, Penilaian Rubrik Estetika & Clean Windows Build

**Phase Goals:**
1. Memastikan seluruh logika inti & seluruh **5 Review Focus edge cases** terlindungi oleh suite **EditMode + PlayMode tests** di `com.unity.test-framework` (`unityMCP` `run_tests`).
2. Melakukan playtest end-to-end berdurasi 10–15 menit untuk memverifikasi gameplay loop, feel, audio, pencahayaan, dan mencapai skor **`>= 8/10`** pada seluruh 6 sumbu rubrik `craft-game-floors` (`visual-scorecard.md`).
3. Menghasilkan build final bersih `PasarSpiritual/Build/PasarSpiritual.exe` (`StandaloneWindows64`) tanpa log/komponen dev (`DiagProbe`), dengan urutan scene terverifikasi `level0: MainMenu` → `level1: GameplayDemo`.

**Phase Step by Step (Ringkasan Eksekusi):**
Task 13 (Ekspansi suite test EditMode + PlayMode) → Task 14 (Playtest 15 menit, Rubrik Scorecard, Cleanup & Clean Windows `.exe` Build).

**Phase Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `craft-game-floors` (`references/visual-scorecard.md`), `test-driven-development`, `systematic-debugging`, `verification-before-completion`, `finishing-a-development-branch`
- `[Workspace MCP Tool]`: `unityMCP` (`run_tests`, `get_test_job`, `read_console`, `manage_build`, `manage_profiler`, `manage_editor`, `manage_camera`, `execute_code`)
- `[External Tool]`: `MengTo/Skills` (`workflow-score-to-target`, `workflow-ship-change`)

---

#### Task 13: Ekspansi Suite Test Otomatis EditMode & PlayMode (`PasarCoreTests.cs` + PlayMode Tests)

**Goals:**
- Mengonsolidasikan dan menjalankan seluruh EditMode tests di `PasarSpiritual/Assets/Editor/Tests/PasarCoreTests.cs` `[Sudah Ada]` (cakupan: Build Settings, FBX hygiene seluruh `Assets/Models/`, skala prefab `1.0`, Lantern `PointLight`, `AudioManager`, `MarketState`, `ProductionBuilding` upgrade, `StallUpgradeCardUI`, `Visitor` preferences, `GridManager` symmetric expand, `GridPath` weighted A*, `SaveManager` round-trip & corrupt JSON).
- Menambahkan **PlayMode integration test suite** (`PasarSpiritual/Assets/Tests/PlayMode/PasarPlayModeTests.cs` `[Baru / Akan Dibuat]` + `.asmdef`) untuk memverifikasi siklus runtime nyata (`GameSession.Begin` → pasang stan → roh spawn → transaksi → `Close Market` tanpa penalti → `Expand` grid).

**Step by Step:**
- [ ] **Step 1: Audit kelengkapan seluruh test di `PasarCoreTests.cs` `[Sudah Ada]`**
  Pastikan kelima *Review Focus* sudah memiliki assertion eksplisit:
  1. `MarketState_CloseMarket_PreventsMissedSalePenalty`
  2. `StallUpgradeCardUI_TargetDestroyedOrSold_HidesWithoutException`
  3. `GridManager_SymmetricExpand_PreservesExistingBuildingWorldPosAndCellOf`
  4. `SaveManager_CorruptOrMissingFile_ReturnsFalseWithoutThrowing`
  5. `BuildSettings_IncludesMainMenuFirst` + `GameplayDemo_HasNoDiagProbeComponent`
- [ ] **Step 2: Buat PlayMode test assembly & `PasarPlayModeTests.cs` `[Baru / Akan Dibuat]`**
  Buat `PasarSpiritual/Assets/Tests/PlayMode/PasarSpiritual.PlayModeTests.asmdef` `[Baru / Akan Dibuat]` bersama `PasarSpiritual/Assets/Scripts/PasarSpiritual.Runtime.asmdef` `[Baru / Akan Dibuat]`. **Penting:** ketika `PasarSpiritual.Runtime.asmdef` dibuat (saat ini `0` `.asmdef` di proyek), `PasarSpiritual/Assets/Editor/` wajib diberi `PasarSpiritual/Assets/Editor/PasarSpiritual.Editor.asmdef` `[Baru / Akan Dibuat]` (platform `Editor`, referensi `PasarSpiritual.Runtime` dan `UnityEngine.TestRunner` / `UnityEditor.TestRunner`) agar `PasarCoreTests.cs` `[Sudah Ada]` dan seluruh script Editor tetap terkompilasi tanpa error visibilitas assembly. Tambahkan minimal 3 PlayMode tests:
  - `PlayMode_MainMenuLoads_AndCanTransitionToGameplayDemo()`
  - `PlayMode_GameplayLoop_PlacesStallProducesStockAndServesSpirit()`
  - `PlayMode_CloseMarketMidWalk_DoesNotReduceReputation()`
- [ ] **Step 3: Jalankan seluruh EditMode & PlayMode tests via `unityMCP`**
  Jalankan `unityMCP` `run_tests(mode="EditMode")` dan `run_tests(mode="PlayMode")`, pantau via `get_test_job` hingga 100% PASS, dan cek `read_console` (0 error, 0 unhandled exception).

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `test-driven-development`, `systematic-debugging`, `verification-before-completion`
- `[Workspace MCP Tool]`: `unityMCP` (`create_script`, `run_tests`, `get_test_job`, `read_console`, `manage_profiler`)
- `[External Tool]`: Tidak ada

---

#### Task 14: Playtest End-to-End, Penilaian Rubrik `craft-game-floors` (`>= 8/10`) & Clean Windows `.exe` Build

**Goals:**
- Menyelesaikan playtest penuh 10–15 menit mencakup seluruh fitur Phase 0.5–3 tanpa freeze, memory leak, atau bug UI.
- Menilai visual & game feel menggunakan `craft-game-floors` (`references/visual-scorecard.md`) dan `workflow-score-to-target` dengan skor **`>= 8/10`** (semua sumbu minimal `>= 3/5` di scorecard dan rata-rata terkonversi `>= 8/10`).
- Membersihkan residu repo (`PasarSpiritual/Assets/Editor/Tests.meta` untracked / aset tak terpakai jika perlu) dan membangun **`PasarSpiritual/Build/PasarSpiritual.exe`** (`StandaloneWindows64`) yang terverifikasi bersih.

**Step by Step:**
- [ ] **Step 1: Jalankan checklist pre-ship & bersihkan file sampah/untracked**
  Periksa `git status -s` (bereskan `PasarSpiritual/Assets/Editor/Tests.meta` yang untracked sejak Phase 0), pastikan `DiagProbe` terbungkus `#if UNITY_EDITOR` (`DiagProbe.cs` `[Sudah Ada]`) dan tidak menempel di scene mana pun, serta cek `PlayerSettings` (`ProductName: PasarSpiritual`, `1600x900` atau `Fullscreen` sesuai preferensi).
- [ ] **Step 2: Playtest 10–15 menit & Evaluasi Rubrik `craft-game-floors`**
  Ikuti prosedur `[Workspace Skill]` `craft-game-floors` → `references/visual-scorecard.md`:
  - Uji: `MainMenu (Mode Normal)` → `StartPanel` → pasang `Stand_Sesaji`, `Warung_Kerajinan`, `Warung_Dupa`, `Path_Batu`, `LampionGantung`, `BangkuKayu`, `Pendopo` → `Open/Close Market` → `1X/2X` → Upgrade Lv2/Lv3 → klik roh (`SpiritSpeechBubbleUI`) → `TimeOfDay Dial` (Senja/Malam) → `Photo Mode` → `Perluas Lahan` → `Simpan` → `Menu Utama` → `Lanjutkan` → capai milestone Win (`100`+).
  - Nilai seluruh 6 sumbu scorecard (Lighting & Atmosphere, Composition & Silhouette, Materials & Color Harmony, Game Feel & VFX, Audio Cohesion, UI Clarity). Lakukan satu putaran *fix pass* bila ada sumbu di bawah target hingga mencapai **`>= 8/10`**.
- [ ] **Step 3: Build `StandaloneWindows64` via `unityMCP` `manage_build`**
  Hapus terlebih dahulu binary lama yang untracked/gitignored (`PasarSpiritual/Build/PasarSpiritual.exe`, ~`667,136` bytes dari build awal) beserta folder `PasarSpiritual/Build/PasarSpiritual_Data/` lama jika ada agar tidak bercampur dengan artefak baru, lalu gunakan `PasarSpiritual/Assets/Settings/Build Profiles/Windows.asset` `[Sudah Ada]` / `unityMCP` `manage_build` untuk mem-build ulang `PasarSpiritual/Build/PasarSpiritual.exe` `[Baru / Akan Dibuat]` secara bersih (non-development build). Pastikan `Build` berhasil dengan 0 error di `read_console`.
- [ ] **Step 4: Verifikasi binary `.exe` & `globalgamemanagers` (*Review Focus #5*)**
  - Jalankan verifikasi `Build/PasarSpiritual_Data/globalgamemanagers` (atau `Build` log) untuk memastikan `MainMenu.unity` (`level0`) dan `GameplayDemo.unity` (`level1`) keduanya ter-pack dan urutan scene tepat.
  - Jalankan `PasarSpiritual/Build/PasarSpiritual.exe` secara langsung di Windows, uji transisi `MainMenu → GameplayDemo → Simpan → Keluar ke Menu → Lanjutkan → Keluar`, dan periksa `Player.log` (`%USERPROFILE%\AppData\LocalLow\...\Player.log`) bebas dari `DiagProbe` maupun `NullReferenceException`.
- [ ] **Step 5: Final Commit & Verification Report**
  Jalankan `run_tests(mode="EditMode")` + `run_tests(mode="PlayMode")` sekali lagi setelah build/cleanup terakhir, lalu commit seluruh perubahan proyek.

**Skills / Tools:**
- `[Workspace Skill]`: `using-unity`, `craft-game-floors` (`references/visual-scorecard.md`), `verification-before-completion`, `finishing-a-development-branch`
- `[Workspace MCP Tool]`: `unityMCP` (`manage_build`, `run_tests`, `get_test_job`, `read_console`, `manage_camera`, `manage_profiler`, `manage_editor`)
- `[External Tool]`: `MengTo/Skills` (`workflow-score-to-target`, `workflow-ship-change`), Windows Standalone Player (`PasarSpiritual.exe`)

---

## 5. Ringkasan Matriks Skills, MCP Tools & External Tools

| Kategori | Nama Exact Terverifikasi | Catatan Prasyarat | Task Pengguna |
|---|---|---|---|
| `[Workspace Skill]` | `using-superpowers`, `brainstorming`, `writing-plans`, `subagent-driven-development`, `executing-plans`, `test-driven-development`, `systematic-debugging`, `verification-before-completion`, `finishing-a-development-branch` | Terpasang di plugin `superpowers` | Seluruh Tasks (R1–R3, 3–14) |
| `[Workspace Skill]` | `using-unity`, `craft-game-floors`, `create-ui`, `optimize-audio`, `route-audio-to-mixer-groups`, `migrate-birp-to-urp`, `urp-postprocessing`, `fix-3d-physics-collisions`, `unity-package-management`, `unity-cli`, `unity-pipeline` | Terpasang di plugin `unity` (`using-unity/references/*`) | R1–R3, 3–14 |
| `[Workspace Skill]` | `design-taste-frontend`, `mermaid-diagramming` | Terpasang di `.agents/skills` | Dokumentasi & UI alignment (6, 8, 9, 11) |
| `[Workspace MCP Tool]` | `unityMCP`: `blender_bridge`, `import_model_file`, `create_script`, `apply_text_edits`, `script_apply_edits`, `validate_script`, `manage_scene`, `manage_gameobject`, `manage_components`, `manage_prefabs`, `manage_asset`, `manage_material`, `manage_vfx`, `manage_animation`, `manage_graphics`, `manage_camera`, `manage_packages`, `manage_build`, `manage_profiler`, `manage_editor`, `run_tests`, `get_test_job`, `read_console`, `refresh_unity` | Unity Editor aktif (`6000.6.0f1`); `blender_bridge` butuh grup `asset_gen` aktif + BlenderMCP port `9876`; `manage_graphics` Volume butuh URP terpasang | R1–R3, 3–14 |
| `[Workspace MCP Tool]` | `figma_figma`: `get_design_context`, `get_screenshot` | Sinkronisasi referensi UI *true-black flat* / layout | Task 6, 8 |
| `[External Tool]` | **Blender 5.2 + `blender-mcp` (`addon.py`)**, **Mixamo**, **Freesound / OpenGameArt / Kenney CC0**, **Audacity**, **`MengTo/Skills` (MIT patterns)** | 100% gratis (tanpa API key berbayar Tripo/Meshy/fal.ai) | R1–R3, 3, 6–11, 14 |
