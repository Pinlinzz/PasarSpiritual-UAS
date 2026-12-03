# Asset List — Pasar Spiritual Nusantara

Target: **5 model wajib + 1 ground + props kecil**. Itu yang diberi poin rubrik (P3: 3 bangunan + 2 spirit + props = 20 poin).
Skala: 1 Blender unit = 1 meter. Pivot: **base center** (biar snap ke grid). Grid tile = 2×2 m.

---

## 1. WAJIB — 5 model (MVP)

| # | Nama file | Footprint | Tris | Isi model | Dipakai di |
|---|-----------|-----------|------|-----------|------------|
| 1 | `Stand_Sesaji` | 2×2 m | 500-800 | Stand kayu, atap kecil, mangkuk sesaji di tengah | Produksi Sesaji Bunga |
| 2 | `Warung_Kerajinan` | 2×2 m | 700-1200 | Frame kayu + kain batik tergantung (2-3 kain) | Produksi Kain Batik |
| 3 | `Pendopo_Kecil` | 3×3 m | 900-1500 | 4 pilar (sokoguru), atap limasan, tanpa dinding | Dekorasi + boost happiness |
| 4 | `Roh_Leluhur` | 1.7 m | 400-800 | Humanoid berkebaya, **rigged** (idle + walk) | Spirit pengunjung |
| 5 | `Roh_Pedagang` | 1.7 m | 400-800 | Humanoid sarung + blangkon, **rigged** (idle + walk) | Spirit pengunjung |
| 6 | `Ground_Tile` | 2×2 m | ≤50 | Batu/tanah flat + sedikit detail | Base map |

**Lazy path buat 4 & 5:** model **satu** humanoid low-poly → rig sekali → duplicate → tukar baju/props + ganti material (kuning keemasan vs biru muda). Hemat ~40% kerja di sini. Jangan model 2 rig dari nol.

**Lazy path buat ground:** kotak + 1 material warna tanah (`#6B5B4A`) sudah cukup. Bikin plane 10×10 di Unity, tekstrutnya nanti kalau sempat. Ini bukan asset Blender.

---

## 2. PROPS — kecil, opsional (boleh nempel ke model bangunan)

| Nama | Tris | Catatan |
|------|------|---------|
| `Prop_Mangkuk_Sesaji` | 50-150 | Bisa langsung jadi 1 mesh dengan Stand_Sesaji |
| `Prop_Dupa_Stick` | 20-60 | Yang nyala + particle smoke di Unity |
| `Prop_Kain_Batik` | 50-100 | Plane dengan texture batik, bisa dipakai ulang |
| `Prop_Pohon_Pot` | 100-200 | 1 model, taruh acak buat isi ruang kosong |
| `Prop_Lampion` | 80-150 | Cukup 1 model, banyak instance → vibes mistis murah |
| `Gerbang_Masuk` | 400-800 | Gapura/archway Jawa di pinggir map, dekorasi saja |

Aturan: kalau props bisa jadi bagian dari mesh bangunan, **jangan** dipisah jadi asset sendiri. File lebih sedikit = kerja lebih sedikit.

---

## 3. Spec export Blender (yang bikin model gagal import)

- Scale **1.0**, Forward **-Z**, Up **Y**, ✅ Apply Transform (wajib — kalau nggak, model gede/kecil 100× di Unity)
- Pivot **base center** (origin ke titik tengah alas)
- **1 material per object**, warna flat, tanpa texture map — mewah nggak kelihatan di low-poly
- UV unwrap: Smart UV Project, no overlap
- Export: Mesh ✅ · Armature ✅ (kalau rigged) · Materials ❌ (bikin di Unity)
- Nama file deskriptif: `Stand_Sesaji.fbx`, `Roh_Leluhur_Rigged.fbx`

---

## 4. YANG JANGAN DIBIKIN (buang waktu, nggak dapat poin)

| Skip | Alasan | Kalau nanti perlu |
|------|--------|-------------------|
| LOD levels | Overkill buat demo 10 menit | Jangan |
| Animasi kain (cloth) | Mahal di Blender | Texture batik + obstacle kecil = cukup |
| Texture hand-painted / atlas | Nggak kelihatan di low-poly flat | Warna material flat saja |
| Rig detail (jari, wajah di-rig) | Nggak kelihatan dari kamera isometrik | Rig tulang utama saja |
| Variasi roh ke-3+ | PRD bilang post-MVP | Tambah kalau semua wajib sudah kelar |
| Main menu 3D | UI 2D pakai Unity UI = sesuai rubrik | Jangan |

---

## 5. Kalau nggak sempat model sendiri (fallback)

- **Mixamo** (gratis, perlu akun Adobe): base humanoid + animasi walk/idle siap pakai → tinggal tambah baju kebaya/sarung. Ini jalur tercepat buat #4 & #5.
- **Kenney / Poly Pizza / Sketchfab CC0**: ada kayu, pot, lampion, pohon. **Arsitektur Jawa praktis nggak ada yang gratis** — 3 bangunan itu wajib model sendiri.
- Urutan aman: pakai **primitive Unity** (cube/cylinder) duluan biar game tetap playable, ganti model Blender belakangan. Jangan block progress nunggu model.

---

## 6. Urutan kerja yang disarankan

1. `Stand_Sesaji` (paling simpel — sekaligus latihan pipeline Blender→Unity)
2. `Ground_Tile` (≤50 tris, kelar cepat)
3. `Roh_Leluhur` + rig + walk ← **paling makan waktu, mulai awal**
4. `Warung_Kerajinan`
5. `Pendopo_Kecil` (atap limasan = bagian tersulit, taruh belakang)
6. `Roh_Pedagang` (duplicate dari #3, tukar baju)
7. Props + gerbang kalau ada sisa waktu

---

Ref PRD: `../LLM_Wiki/Tesint_LLM_Wiki/Project/GameDev-Pasar-Spiritual/PRD GameDev-Pasar-Spiritual.md` §5
