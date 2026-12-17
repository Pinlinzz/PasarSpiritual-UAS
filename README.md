# Pasar Spiritual Nusantara

Game **cozy spiritual market builder** 3D bertema arsitektur dan budaya Nusantara, terinspirasi oleh *Oboro no Ichi*. Dikembangkan dengan **Unity 6000.6.0f1** (Built-in Render Pipeline, uGUI) untuk **IF581 Game Development**.

---

## Backstory

Di sebuah lembah suci yang mulai dilupakan, hanya tersisa **satu Lentera Terakhir** bersama **Kitsune** (penjaga lentera) dan para **Kodama**. Kabut kelupaan (*Fog Wall*) perlahan menutup area pasar. Tugasmu sebagai penjaga pasar adalah menyalakan kembali kehangatan lembah—membangun stand bergaya Jawa tradisional, memproduksi sesaji serta kerajinan lokal, memulihkan aliran energi spiritual, dan menyambut arwah pengelana yang singgah.

---

## Goals & Kondisi Menang / Kalah

- **Tujuan Utama:** Mengembangkan pasar spiritual dari lahan kecil `10×10` hingga `20×20`, mencapai target progresi pasar (*Energi Spiritual* & *Koin*), serta menuntaskan kisah 5 bab ***The Last Lantern***.
- **Ekonomi & Energi:**
  - **Koin Pasar** untuk membangun properti, memperluas lahan, dan berdagang material (`Kayu` & `Batu`) dengan desa tetangga (*Desa Alasjati* & *Desa Watuagung*).
  - **Energi Spiritual** untuk menjaga lentera & pasokan daya pasar agar tidak padam (*blackout*), dipulihkan melalui **Telaga Roh** (*Spirit Spring*), generator, dan interaksi roh.
- **Kondisi Kalah:** Jika **Reputasi** turun hingga `0` atau energi/lentera mengalami *blackout* tanpa pemulihan sebelum masa tenggang berakhir.

---

## Cara Main & Kontrol

1. **Mulai dari Tutorial Interaktif (`Tutorial.unity`):**
   - Pemain baru diarahkan otomatis ke tutorial 7 langkah (kamera, membersihkan `Kayu`/`Batu`, membangun & memutar `Stand Sesaji`, menjual properti ekstra `40%` refund, menyapa `Kitsune` & `Roh Leluhur`, memasang `Path Batu` + `Lampu Jalan` + `Dial Waktu Malam`, pratinjau `Dagang Desa`, dan ekspansi lahan).
2. **Core Gameplay Loop (`GameplayDemo.unity`):**
   - **Bangun & Upgrade:** Buka katalog bangunan (29 item: stand produksi *Sesaji Bunga*, *Kain Batik*, *Dupa*, dekorasi peningkat *Appeal*, *Path Batu* `+35%` kecepatan jalan, *Lampu Jalan*, *Telaga Roh*). Klik stand untuk upgrade **Lv 1–3**.
   - **Layani Roh:** `Roh Leluhur` dan `Roh Pedagang` datang lewat gerbang, mencari barang yang diproduksi, dan memberi bonus saat disapa.
   - **Kelola Waktu & Event:** Atur fase waktu (`Pagi`, `Siang`, `Senja`, `Malam`), buka/tutup pasar (`Pasar Terbuka/Tutup`), percepat simulasi (`1× / 2×`), dan mitigasi *Random Event* lewat panduan di **Codex / Buku Pasar**.
   - **Simpan Progress:** Mendukung **3 Save Slot** (`Slot 1–3`) yang bisa dipilih saat menyimpan maupun saat menekan **Lanjutkan** di Main Menu.

### Kontrol
| Input | Fungsi |
| :--- | :--- |
| `W A S D` / Middle Mouse Drag | Geser & orbit kamera |
| `Scroll Wheel` | Zoom kamera (bubble dialog ikut menyesuaikan ukuran) |
| `Q` / `E` & `R` / `F` | Putar & atur sudut kemiringan kamera |
| `Home` | Reset posisi kamera |
| `T` | Putar bangunan `90°` sebelum dipasang |
| `Klik Kiri` | Pilih/pasang bangunan, buka kartu Upgrade, atau sapa Roh (`+2` bonus) |
| `Klik Kanan` | Batal pasang / Jual bangunan (`40%` refund) |
| `Esc` | Tutup menu/modal atau batalkan mode aktif |

---

## Menjalankan Proyek di Unity

- **Unity Version:** `Unity 6000.6.0f1` (Built-in Render Pipeline, uGUI)
- **Project Path:** `PasarSpiritual/`
- **Build Index Scenes:**
  - `0`: `Assets/Scenes/MainMenu.unity`
  - `1`: `Assets/Scenes/GameplayDemo.unity`
  - `2`: `Assets/Scenes/Tutorial.unity`
- **Automated Tests:** Buka Unity Editor → menu **`PasarSpiritual/Run EditMode Tests`** (hasil tersimpan di `Temp/EditModeTestResults.txt`).

---

## Struktur Repositori

```text
PasarSpiritual-UAS/
├── README.md
└── PasarSpiritual/
    ├── Assets/
    │   ├── Scenes/          # MainMenu, GameplayDemo, Tutorial
    │   ├── Scripts/         # Core, Buildings, NPC, LivingWorld, Story, Tutorial, UI, Audio
    │   ├── Prefabs/         # Bangunan, NPC Roh, VFX
    │   ├── Models/          # Model 3D FBX hasil export Blender
    │   ├── Resources/       # Audio (BGM/SFX), Data JSON, Portrait/Menu/Wayang, Thumbnails
    │   └── Editor/          # Tests (PasarCoreTests), BatchTestRunner, Scene Setup tools
    └── ProjectSettings/
```

---
 ### Credits -- Builder
    - Ardifa Rizky Saputra
    - Vijie Annisa Dzatil Izzah
    - Vincent Andresson
---
