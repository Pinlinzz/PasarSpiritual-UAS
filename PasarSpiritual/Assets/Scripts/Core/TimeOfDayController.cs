using System;
using UnityEngine;

public enum DayPhase
{
    Pagi,
    Siang,
    Senja,
    Malam
}

// Dial waktu ala Oboro no Ichi: Pagi -> Siang -> Senja -> Malam (dengan Lock)
public class TimeOfDayController : MonoBehaviour
{
    public static TimeOfDayController Instance { get; private set; }

    public DayPhase CurrentPhase { get; private set; } = DayPhase.Senja;
    public bool IsLocked { get; private set; }
    public event Action OnPhaseChanged;

    Light sun;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void SetPhase(DayPhase phase)
    {
        CurrentPhase = phase;
        ApplyLighting();
        OnPhaseChanged?.Invoke();
    }

    public void NextPhase()
    {
        if (IsLocked) return;
        int next = ((int)CurrentPhase + 1) % 4;
        SetPhase((DayPhase)next);
    }

    public void ToggleLock()
    {
        IsLocked = !IsLocked;
        OnPhaseChanged?.Invoke();
    }

    void ApplyLighting()
    {
        if (sun == null) sun = FindFirstObjectByType<Light>();
        switch (CurrentPhase)
        {
            case DayPhase.Pagi:
                if (sun != null) { sun.color = new Color(1f, 0.92f, 0.78f); sun.intensity = 1.25f; }
                RenderSettings.fogColor = new Color(0.55f, 0.62f, 0.72f, 1f);
                break;
            case DayPhase.Siang:
                if (sun != null) { sun.color = Color.white; sun.intensity = 1.45f; }
                RenderSettings.fogColor = new Color(0.65f, 0.75f, 0.85f, 1f);
                break;
            case DayPhase.Senja:
                if (sun != null) { sun.color = new Color(1f, 0.68f, 0.42f); sun.intensity = 1.35f; }
                RenderSettings.fogColor = new Color(0.24f, 0.18f, 0.28f, 1f);
                break;
            case DayPhase.Malam:
                // Malam tetap nyaman dilihat (menghindari kritik terlalu gelap di Oboro no Ichi)
                if (sun != null) { sun.color = new Color(0.45f, 0.55f, 0.82f); sun.intensity = 0.65f; }
                RenderSettings.fogColor = new Color(0.12f, 0.14f, 0.22f, 1f);
                break;
        }
    }
}
