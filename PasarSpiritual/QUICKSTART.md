# Unity Scene Setup - 5 Menit

## 1. Buat Scene Baru
- File → New Scene → Save as `Assets/Scenes/GridTest.unity`

## 2. Ground Plane
- Hierarchy → klik kanan → 3D Object → Plane
- Rename: `Ground`
- Inspector:
  - Position: (0, 0, 0)
  - Scale: (5, 1, 5)

## 3. GridManager GameObject
- Hierarchy → klik kanan → Create Empty
- Rename: `GridManager`
- Add Component → ketik `GridManager` → pilih script
- Inspector (GridManager script):
  - Grid Width: 10
  - Grid Height: 10
  - Tile Size: 2

## 4. Camera
- Pilih Main Camera
- Position: (10, 15, 0)
- Rotation: (60, -90, 0)

## 5. Buat Building Prefab
- Hierarchy → 3D Object → Cube → rename `TestBuilding`
- Add Component → `Building` script
- Inspector (Building script):
  - Size X: 1
  - Size Y: 1
  - Cost: 10
- Drag `TestBuilding` dari Hierarchy ke folder `Assets/Prefabs/`
- **Delete** TestBuilding dari Hierarchy (prefab udah kesave)

## 6. Buat Materials (untuk preview)
- Assets/Materials → klik kanan → Create → Material
- Buat 2x:
  1. `ValidMat`: Albedo = hijau (0, 255, 0), Alpha = 128
  2. `InvalidMat`: Albedo = merah (255, 0, 0), Alpha = 128
- Keduanya: Rendering Mode = Transparent (kalau URP: Surface = Transparent)

## 7. BuildingPlacer GameObject
- Hierarchy → Create Empty → rename `BuildingPlacer`
- Add Component → `BuildingPlacer` script
- Inspector (BuildingPlacer):
  - Building Prefab: drag `TestBuilding` dari Prefabs/
  - Valid Material: drag `ValidMat`
  - Invalid Material: drag `InvalidMat`
  - Current Currency: 30

## 8. Test
- Play ▶
- Hover mouse di plane → cube preview hijau/merah
- Klik → building placed, Console log: "Placed building. Currency: 20"

---

**Troubleshooting:**
- Preview nggak muncul? Check Console error
- Cube nggak klik-able? Ground perlu Collider (Plane default ada MeshCollider)
- Material nggak transparan? Rendering Mode = Transparent (Built-In) atau Surface Type = Transparent (URP)
