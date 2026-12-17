# Pasar Spiritual — New Development Roadmap v1.0 (Phase 2–7)

> **Status:** Resmi disetujui sebagai roadmap pengembangan lanjutan (*Enhancement & World Expansion* di atas fondasi *Pasar Spiritual* yang sudah berjalan).  
> **Baseline Terverifikasi:** Commit `2e9fb72` (`feat/phase0b-stabilize`, 27/27 EditMode tests PASS, 0 Console errors).  
> **Engine & Pipeline:** Unity `6000.6.0f1` · Built-in Render Pipeline (tanpa migrasi URP) · Stylized Low-Poly · Blender 5.2 → Preview → Approval → FBX → Unity Prefab.

---

## Ringkasan Phase 2–7

| Phase | Fokus | Prioritas | Status Awal |
|---|---|---|---|
| **Phase 2** | Environment Asset Pack & Sacred Valley Terrain Integration | High | **AUDIT & PLAN READY** |
| **Phase 3** | Build Catalog & Placement Polish (`MarketLevel` unlock, tooltip, terrain-aware raycast & slope, Drag-to-Paint) | High | Pending |
| **Phase 4** | Living World (`Roh Leluhur`, `Roh Pedagang`, `Kitsune`, `Kodama`, FSM, `DialogueBubblePool`, Fauna P0–P2) | High | Pending |
| **Phase 5** | Guided Story & Quest System (*The Last Lantern*: Prologue + Chapters 1–5, `StoryManager`, `QuestManager`, Main Quest Tracker) | High | Pending |
| **Phase 6** | Time-of-Day Dial (Kontinu `0–1`, Lock, sinkronisasi lighting, fog, lampion, fireflies, audio) | Medium | Pending |
| **Phase 7** | Balancing, Save Schema v2, `iTween` UI (IF581 Q6) & Final Windows Release | Final | Pending |

---

## Aturan Development (Wajib di Semua Phase)

1. **Preserve Existing Systems:** Jangan rewrite sistem yang sudah bekerja tanpa alasan teknis yang jelas.
2. **Audit Before Implementation:** Periksa script, prefab, scene, dan dependensi aktual sebelum mengubah apa pun.
3. **Incremental Development:** Kerjakan satu milestone per langkah; jangan eksekusi satu phase penuh sekaligus.
4. **Blender Preview-First:** Semua aset 3D & terrain blockout wajib melewati `Blender → Preview → User Approval → FBX Export → Unity Prefab`.
5. **Built-in Render Pipeline:** Tetap di Built-in RP (jangan migrasi ke URP/HDRP).
6. **Regression Testing & Reporting:** Jalankan `run_tests` + `read_console` (0 errors) + screenshot visual di setiap milestone.

---

## Phase 2 — Environment Asset Pack (Audit & Implementation Plan)

### Hasil Audit Disk Aktual (Read-Only)
- **File `.obj` & Terrain Valley:** Tidak ditemukan file `.obj` maupun file terrain `Sacred Valley` di `Asset_Blender/` atau `Downloads/`. `GameplayDemo.unity` saat ini masih memakai `Terrain_Custom.fbx` datar.
- **Sudah Ada di Unity (`Assets/Models/` & `Prefabs/`):** `Wooden_Bridge.fbx` (`Buildable_Wooden_Bridge.prefab`), `Bamboo_Poly.fbx`, `Stand_Sesaji.fbx`, `Prop_Dupa_Stick.fbx`, `Hut.fbx`, `Cart.fbx`, `Sumur.fbx`, `Lampion_Gantung.fbx`, `Path_Jalan.fbx`, `Water_Canal.fbx`, `Floating_Lantern.fbx`, `Menara_Kentongan.fbx`, `Rumah_Joglo.fbx`, `Pendopo_Agung.fbx`.
- **Sudah Ada di `Asset_Blender/Generated_Preview/` (menunggu konfirmasi integrasi):** `Gerbang_Masuk_v2`, `Candi_Mini_v2` (Ancestor Pavilion), `Tiang_Lampu_Batu_v2`, `Pohon_Beringin_v2`, `Pohon_Sakura_v2`, `Lumbung_v2`.
- **Sudah Ada di `Asset_Blender/Downloaded_Model/` (`.glb` siap normalisasi Blender):** `Bamboo`, `Bush with Berries`, `Rock`, `Large Rock Formation`, `Pine Tree`, `Tree`, `Mountain`/`Mountains`.
- **Belum Ada di Disk (perlu dibuat di Blender + Preview):** `Sacred Valley Terrain` (6 zona), `Tall Grass`, `Flower Bush`, `Spirit Rest Bench`, `Sacred Valley Signpost`.

### Urutan Milestone Phase 2 (Menunggu Approval)
1. **Milestone 2A — Sacred Valley Terrain Blockout (Blender → Preview → Approval):**
   - Buat blockout 3D `Sacred_Valley_Terrain.blend` dengan 6 zona (`Sacred Entrance`, `Spirit Market Plaza` datar di tengah untuk grid, `Sacred Pond`, `Bamboo Forest`, `Ancestor Shrine` teras bukit, `Forgotten Hamlet` area ekspansi).
   - Render preview multi-sudut (top-down, 3/4, eye-level) → **tunggu approval user** sebelum export FBX & integrasi ke `GameplayDemo.unity`.
2. **Milestone 2B — Environment Props Pack (Blender → Preview → Approval → Unity):**
   - Normalisasi prop yang sudah ada (`Gerbang_Masuk_v2`, `Candi_Mini_v2`, `Tiang_Lampu_Batu_v2`, `Pohon_Beringin_v2`, `Pohon_Sakura_v2`, `Lumbung_v2`, serta `Bamboo`, `Rock`, `Tree` dari `Downloaded_Model/`) + buat prop P0 yang belum ada (`Tall Grass`, `Flower Bush`, `Spirit Rest Bench`, `Sacred Valley Signpost`).
   - Render preview bersama skala referensi NPC → **tunggu approval user** → export FBX ke `Assets/Models/`, buat prefab `scale = 1.0`, dan generate thumbnail via `ThumbnailGenerator`.
3. **Milestone 2C — Terrain & Props Integration in `GameplayDemo.unity`:**
   - Pasang `Sacred_Valley_Terrain` dengan `Ground` layer & `MeshCollider`/`TerrainCollider` (tetap pertahankan `_Backup_GameplayDemo_Flat.unity`), verifikasi `GridManager`, `LockedAreaFog`, dan jalankan full EditMode + PlayMode regression check.
