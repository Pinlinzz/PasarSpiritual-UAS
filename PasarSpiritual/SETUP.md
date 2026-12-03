# Unity Setup Steps

## 1. Create Unity Project
1. Open Unity Hub
2. New Project → 3D (URP optional)
3. Name: `PasarSpiritual`
4. Location: `C:/Users/Vincent/IT Project/GameDev/PasarSpiritual`

## 2. Import Scripts
Files sudah ada di `Assets/Scripts/`:
- Core/GridManager.cs
- Buildings/Building.cs
- Buildings/BuildingPlacer.cs

## 3. Scene Setup

### Create GridTest scene:
1. File → New Scene → Save as `Assets/Scenes/GridTest.unity`
2. Create ground plane:
   - GameObject → 3D Object → Plane
   - Transform: Position (0,0,0), Scale (5,1,5) untuk 10x10 grid dengan tileSize=2
   - Add Material → rename `GridMat`, color abu-abu
3. Create GridManager:
   - GameObject → Create Empty → rename `GridManager`
   - Add Component → GridManager script
   - Inspector: gridWidth=10, gridHeight=10, tileSize=2
4. Create test building prefab:
   - GameObject → 3D Object → Cube → rename `TestBuilding`
   - Add Component → Building script
   - Inspector: sizeX=1, sizeY=1, cost=10
   - Drag ke `Assets/Prefabs/` → menjadi prefab
   - Delete dari scene
5. Create materials:
   - Assets/Materials → Create → Material → `ValidMat` (green, alpha 0.5)
   - Assets/Materials → Create → Material → `InvalidMat` (red, alpha 0.5)
6. Create placer:
   - GameObject → Create Empty → rename `BuildingPlacer`
   - Add Component → BuildingPlacer script
   - Inspector:
     - buildingPrefab: drag TestBuilding prefab
     - validMaterial: drag ValidMat
     - invalidMaterial: drag InvalidMat
     - currentCurrency: 30

## 4. Camera Setup
- Main Camera: Position (5, 10, 0), Rotation (60, 0, 0)

## 5. Test
- Play → hover mouse → green/red cube preview
- Click → building placed, currency -10
- Try place on occupied tile → red preview

---

Week 1 done when: bisa place 2+ buildings, nggak crash.
