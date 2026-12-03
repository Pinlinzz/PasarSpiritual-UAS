# MCP for Unity — Setup Handoff

## STATUS: ✅ SELESAI

- [x] Hermes MCP server `UnityMCP` (stdio) — 48 tools, `hermes mcp test` lolos
- [x] Unity package `com.coplaydev.unity-mcp` 10.3.0 imported
- [x] Bridge RUNNING di port 6400 (`StdioBridgeHost started on port 6400`)
- [x] Scene `Assets/Scenes/GridTest.unity` dibangun + ter-wire
- [x] Prefab `TestBuilding`, materials `ValidMat`/`InvalidMat`
- [x] Play mode teruji — preview ghost muncul, 0 error

## GOTCHA (root cause)
Setup wizard mendaftarkan Claude Code dengan **HTTP transport** → `UseHttpTransport=true`.
`StdioBridgeHost.ShouldAutoStartBridge()` mengembalikan `!UseHttpTransport`, jadi
**listener TCP :6400 sengaja tidak dinyalakan** selama mode HTTP aktif.

Fix: EditorPref `MCPForUnity.UseHttpTransport` = false + `StdioBridgeHost.StartAutoConnect()`.
Di TUI Unity: dropdown transport di `Window → MCP for Unity` → pilih **Stdio**.

## Setup otomatis
`Assets/Editor/PasarSpiritualSetup.cs` (marker-guarded, jalan sekali):
- `Tools → Pasar Spiritual → Setup Bridge + Scene`
- `Tools → Pasar Spiritual → 1. Fix Transport (HTTP → Stdio)`
- `Tools → Pasar Spiritual → 2. Build GridTest Scene`

Marker: `Library/PasarSpiritual.setup-done`. Hapus marker + recompile untuk re-run.

## Pakai MCP tools
Tools (48) ke-load hanya di **sesi chat baru**. Verify:
```bash
hermes mcp test UnityMCP
netstat -ano | grep LISTENING | grep 6400
cat ~/.unity-mcp/unity-mcp-status-*.json    # harapan: reloading:false, reason:ready
```

## Scene layout
| Objek | Detail |
|---|---|
| Ground | Plane scale (2,1,2) @ (9,0,0,9) — menutupi grid x/z 0..18 |
| GridManager | 10x10, tileSize 2 |
| BuildingPlacer | TestBuilding + ValidMat/InvalidMat, currency 30 |
| Main Camera | (9, 20, -2.5), rot 60° — menghadap pusat grid |
| TestBuilding (prefab) | root y=0, kubus anak +0.5 supaya duduk di tanah |

## Project
- Path: `C:/Users/Vincent/IT Project/GameDev/PasarSpiritual`
- Unity: 6000.6.0f1 (Unity 6)
- PRD: `C:/Users/Vincent/IT Project/LLM_Wiki/Tesint_LLM_Wiki/projects/GameDev-Pasar-Spiritual-PRD.md`
