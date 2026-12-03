using System;
using UnityEngine;

// Sesi main: scene mulai kosong, semua sistem hidup setelah player tekan Start.
public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    public bool Started { get; private set; }
    public event Action OnStarted;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void Begin()
    {
        if (Started) return;
        Started = true;
        Time.timeScale = 1f;   // failsafe: sesi baru tak boleh mulai dalam keadaan jeda
        if (OnStarted != null) OnStarted();
        Debug.Log("[Sesi] mulai — pasar dibuka");
    }
}
