# Week 1 Checklist: Foundation

**Goal:** Grid system + building placement working

## Tasks

- [ ] Unity project setup (2022.3 LTS atau versi lab)
- [ ] Folder structure: Scripts/Core, Scripts/Buildings, Scenes
- [ ] Grid visual (plane + grid lines material)
- [ ] GridManager.cs (2D array, coord conversion)
- [ ] Building.cs base class
- [ ] Placement preview (ghost + green/red feedback)
- [ ] Mouse raycast → grid coords
- [ ] Place building (check occupation, deduct currency)
- [ ] Test: bisa place 2 bangunan, nggak crash

## Acceptance Criteria

✅ Plane 10x10 ada di scene  
✅ Klik di plane → ghost preview muncul  
✅ Green = valid spot, red = occupied  
✅ Klik lagi → building instantiate  
✅ Nggak bisa place di tile yang udah ada bangunan  

## Files to Create

```
Assets/
  Scenes/
    GridTest.unity          ← start here
  Scripts/Core/
    GridManager.cs          ← singleton, grid logic
  Scripts/Buildings/
    Building.cs             ← base, size, cost
    BuildingPlacer.cs       ← raycast, preview, place
  Prefabs/
    TestBuilding.prefab     ← cube placeholder
```

## Skipped (Week 2+)

- Production timers
- Spirit AI
- Real models (use cubes)
- UI (hardcode starting currency)

---

**Estimated:** 2-3 jam  
**Next:** Week 2 = production system
