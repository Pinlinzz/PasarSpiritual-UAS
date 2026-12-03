# Pasar Spiritual Nusantara

**UTS IF581 Game Development - Unity 3D**  
Tema: Entrepreneurship/Technopreneurship (Request Saver Global)

## Quick Start

1. Open Unity Hub
2. Add project dari folder ini
3. Unity version: 2022.3 LTS (atau yang dipakai di lab)
4. Buka scene: `Assets/Scenes/GameplayDemo.unity`

## Project Structure

```
Assets/
├── Scenes/           - MainMenu + GameplayDemo
├── Scripts/Core/     - GameManager, GridManager, TimeManager
├── Scripts/Buildings/- Building base + production logic
├── Scripts/Spirits/  - Spirit AI (FSM) + spawner
├── Scripts/Items/    - ScriptableObject items
├── Scripts/UI/       - UI controllers
├── Prefabs/          - Buildings, Spirits, Items
├── Models/           - Blender exports (.fbx)
└── Materials/        - Shaders + textures
```

## Core Loop (MVP)

1. Place buildings (Stand Sesaji, Warung Kerajinan)
2. Buildings auto-produce items (timer-based)
3. Spirits spawn → pathfind → buy item → leave
4. Earn Energi Spiritual (currency)
5. Win: reach 100 Energi

## Build & Submit

```bash
# Unity: File → Build Settings → PC Standalone → Build
# Output: PasarSpiritual.exe + PasarSpiritual_Data/
# Upload ke Google Drive
# Submit: UTS_IF581_Lab_[NIM]_[Nama].txt (dengan link)
```

## Dev Timeline

- Week 1: Grid + placement ← YOU ARE HERE
- Week 2: Production + Spirit AI
- Week 3: Blender models
- Week 4: UI + polish

Ref: `../../LLM_Wiki/Tesint_LLM_Wiki/projects/GameDev-Pasar-Spiritual-PRD.md`
