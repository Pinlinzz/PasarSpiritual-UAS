using System;
using System.Collections.Generic;
using UnityEngine;

public enum DayPhase
{
    Pagi,
    Siang,
    Senja,
    Malam
}

/// <summary>
/// Continuous 0..1 Time-of-Day Dial (Phase 6):
/// 0.00 = Pagi, 0.25 = Siang, 0.50 = Senja, 0.75 = Malam, 1.00 = Pagi.
/// Synchronizes directional lighting, ambient color, fog, lantern glow, and night fireflies
/// on Built-in Render Pipeline with optional Lock support.
/// </summary>
public class TimeOfDayController : MonoBehaviour
{
    public static TimeOfDayController Instance { get; private set; }

    [Header("Cycle Settings")]
    public float dayDurationSeconds = 240f;

    public float NormalizedTime { get; private set; } = 0.50f;
    public DayPhase CurrentPhase { get; private set; } = DayPhase.Senja;
    public bool IsLocked { get; private set; }
    public float NightFactor => ComputeNightFactor(NormalizedTime);

    public event Action OnPhaseChanged;
    public event Action<float> OnTimeUpdated;

    Light sun;
    ParticleSystem fireflies;
    ParticleSystem.EmissionModule firefliesEmission;
    readonly List<Renderer> lanternRenderers = new List<Renderer>();
    readonly List<Light> lanternLights = new List<Light>();
    MaterialPropertyBlock propBlock;
    float lastAppliedLanternGlow = -1f;

    static readonly Color[] SunColors =
    {
        new Color(1.00f, 0.92f, 0.78f), // Pagi (0.00)
        new Color(1.00f, 0.99f, 0.96f), // Siang (0.25)
        new Color(1.00f, 0.68f, 0.42f), // Senja (0.50)
        new Color(0.45f, 0.55f, 0.82f)  // Malam (0.75)
    };

    static readonly float[] SunIntensities = { 1.25f, 1.45f, 1.35f, 0.65f };
    static readonly float[] SunPitches = { 34f, 62f, 24f, 42f };
    static readonly float[] SunYaws = { 55f, 145f, 235f, 325f };

    static readonly Color[] AmbientColors =
    {
        new Color(0.42f, 0.41f, 0.36f),
        new Color(0.50f, 0.54f, 0.58f),
        new Color(0.36f, 0.28f, 0.32f),
        new Color(0.18f, 0.21f, 0.32f)
    };

    static readonly Color[] FogColors =
    {
        new Color(0.55f, 0.62f, 0.72f, 1f),
        new Color(0.65f, 0.75f, 0.85f, 1f),
        new Color(0.24f, 0.18f, 0.28f, 1f),
        new Color(0.12f, 0.14f, 0.22f, 1f)
    };

    static readonly float[] FogDensities = { 0.005f, 0.0035f, 0.0065f, 0.0085f };

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        propBlock = new MaterialPropertyBlock();
    }

    void OnEnable()
    {
        GameplayEvents.OnBuildingPlaced += HandleBuildingPlaced;
    }

    void OnDisable()
    {
        GameplayEvents.OnBuildingPlaced -= HandleBuildingPlaced;
    }

    void Start()
    {
        RefreshLanternCache();
        EnsureFireflies();
        ApplyLighting();
    }

    void Update()
    {
        if (IsLocked) return;
        if (GameSession.Instance != null && !GameSession.Instance.Started) return;
        if (HudUI.Paused) return;

        float dur = Mathf.Max(10f, dayDurationSeconds);
        AdvanceTime(Time.deltaTime / dur);
    }

    public void AdvanceTime(float deltaNormalized)
    {
        if (IsLocked || deltaNormalized <= 0f) return;
        SetNormalizedTime(NormalizedTime + deltaNormalized);
    }

    public static DayPhase PhaseForTime(float t)
    {
        float wrapped = Mathf.Repeat(t, 1f);
        if (wrapped < 0.25f) return DayPhase.Pagi;
        if (wrapped < 0.50f) return DayPhase.Siang;
        if (wrapped < 0.75f) return DayPhase.Senja;
        return DayPhase.Malam;
    }

    public static float TimeForPhase(DayPhase phase)
    {
        return phase switch
        {
            DayPhase.Pagi => 0.00f,
            DayPhase.Siang => 0.25f,
            DayPhase.Senja => 0.50f,
            DayPhase.Malam => 0.75f,
            _ => 0.50f
        };
    }

    /// <summary>
    /// Smooth 0..1 night glow factor: 0 during Siang (0.25), ramps up through Senja (0.50),
    /// peaks at 1.0 during Malam (0.75), and fades back to 0 after Pagi (0.05..0.15).
    /// </summary>
    public static float ComputeNightFactor(float t)
    {
        float w = Mathf.Repeat(t, 1f);
        if (w >= 0.42f && w < 0.62f) return Mathf.SmoothStep(0f, 1f, (w - 0.42f) / 0.20f);
        if (w >= 0.62f && w < 0.90f) return 1f;
        if (w >= 0.90f) return Mathf.SmoothStep(1f, 0f, (w - 0.90f) / 0.18f);
        if (w < 0.08f) return Mathf.SmoothStep(0.55f, 0f, w / 0.08f);
        return 0f;
    }

    public void SetNormalizedTime(float t)
    {
        float wrapped = Mathf.Repeat(t, 1f);
        NormalizedTime = wrapped;
        DayPhase newPhase = PhaseForTime(wrapped);
        bool phaseChanged = newPhase != CurrentPhase;
        CurrentPhase = newPhase;

        if (Application.isPlaying)
            ApplyLighting();

        OnTimeUpdated?.Invoke(NormalizedTime);
        if (phaseChanged)
        {
            OnPhaseChanged?.Invoke();
            if (AudioManager.Instance != null)
                AudioManager.Instance.SyncWithDayPhase(CurrentPhase);
        }
    }

    /// <summary>
    /// Task 6B: Returns production speed multiplier for current phase.
    /// Disabled (1.0x) whenever time is locked.
    /// </summary>
    public float GetProductionModifier()
    {
        if (IsLocked) return 1f;
        return CurrentPhase switch
        {
            DayPhase.Pagi => 1.15f,
            DayPhase.Siang => 1.00f,
            DayPhase.Senja => 1.10f,
            DayPhase.Malam => 0.90f,
            _ => 1f
        };
    }

    /// <summary>
    /// Task 6B: Returns visitor concurrency modifier for current phase.
    /// Disabled (0) whenever time is locked.
    /// </summary>
    public int GetVisitorFlowModifier()
    {
        if (IsLocked) return 0;
        return CurrentPhase switch
        {
            DayPhase.Pagi => -1,
            DayPhase.Siang => 1,
            DayPhase.Senja => 2,
            DayPhase.Malam => 3,
            _ => 0
        };
    }

    /// <summary>
    /// Task 6B: Extra reward multiplier during Senja/Malam when unlocked.
    /// </summary>
    public float GetRewardModifier()
    {
        if (IsLocked) return 1f;
        return CurrentPhase switch
        {
            DayPhase.Senja => 1.10f,
            DayPhase.Malam => 1.15f,
            _ => 1f
        };
    }

    public string GetActiveBuffLabel()
    {
        if (IsLocked) return "Terkunci · Buff Nonaktif";
        return CurrentPhase switch
        {
            DayPhase.Pagi => "+15% Prod · -1 Tamu",
            DayPhase.Siang => "+1 Tamu",
            DayPhase.Senja => "+10% Prod · +2 Tamu · +10% Energi",
            DayPhase.Malam => "-10% Prod · +3 Tamu · +15% Energi",
            _ => ""
        };
    }

    public void SetPhase(DayPhase phase)
    {
        NormalizedTime = TimeForPhase(phase);
        CurrentPhase = phase;
        if (Application.isPlaying)
            ApplyLighting();
        OnTimeUpdated?.Invoke(NormalizedTime);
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

    public void SetLocked(bool locked)
    {
        if (IsLocked == locked) return;
        IsLocked = locked;
        OnPhaseChanged?.Invoke();
    }

    void HandleBuildingPlaced(string id, string kind, bool isProd, string item) => RefreshLanternCache();

    public void RefreshLanternCache()
    {
        lanternRenderers.Clear();
        lanternLights.Clear();
        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (b == null || string.IsNullOrEmpty(b.buildingId)) continue;
            string l = b.buildingId;
            if (!l.Contains("Lampu") && !l.Contains("Lampion") && !l.Contains("Lantern") && !l.Contains("Papan") && !l.Contains("Gerbang"))
                continue;
            foreach (var r in b.GetComponentsInChildren<Renderer>(true))
                if (r != null) lanternRenderers.Add(r);
            foreach (var lt in b.GetComponentsInChildren<Light>(true))
                if (lt != null) lanternLights.Add(lt);
        }
        lastAppliedLanternGlow = -1f;
    }

    void EnsureFireflies()
    {
        if (fireflies != null || !Application.isPlaying) return;
        var go = new GameObject("NightFireflies");
        go.transform.SetParent(transform, false);
        go.transform.position = new Vector3(0f, 1.1f, 0f);

        fireflies = go.AddComponent<ParticleSystem>();
        var main = fireflies.main;
        main.loop = true;
        main.maxParticles = 40;
        main.startLifetime = new ParticleSystem.MinMaxCurve(2.5f, 4.5f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.15f, 0.45f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.16f);
        main.startColor = new Color(1f, 0.88f, 0.42f, 0.9f);

        var shape = fireflies.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(26f, 1.8f, 26f);

        firefliesEmission = fireflies.emission;
        firefliesEmission.rateOverTime = 0f;

        var pr = go.GetComponent<ParticleSystemRenderer>();
        pr.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
    }

    void ApplyLighting()
    {
        float scaled = Mathf.Repeat(NormalizedTime, 1f) * 4f;
        int idxA = Mathf.FloorToInt(scaled) % 4;
        int idxB = (idxA + 1) % 4;
        float frac = scaled - Mathf.Floor(scaled);

        if (sun == null) sun = FindFirstObjectByType<Light>();
        if (sun != null)
        {
            sun.color = Color.Lerp(SunColors[idxA], SunColors[idxB], frac);
            sun.intensity = Mathf.Lerp(SunIntensities[idxA], SunIntensities[idxB], frac);
            float pitch = Mathf.Lerp(SunPitches[idxA], SunPitches[idxB], frac);
            float yaw = Mathf.LerpAngle(SunYaws[idxA], SunYaws[idxB], frac);
            sun.transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        RenderSettings.ambientLight = Color.Lerp(AmbientColors[idxA], AmbientColors[idxB], frac);
        RenderSettings.fogColor = Color.Lerp(FogColors[idxA], FogColors[idxB], frac);
        RenderSettings.fogDensity = Mathf.Lerp(FogDensities[idxA], FogDensities[idxB], frac);

        float night = ComputeNightFactor(NormalizedTime);
        if (fireflies != null)
            firefliesEmission.rateOverTime = night * 14f;

        if (Mathf.Abs(night - lastAppliedLanternGlow) > 0.01f)
        {
            lastAppliedLanternGlow = night;
            Color glow = new Color(1.0f, 0.72f, 0.28f) * (night * 1.15f);
            if (propBlock == null) propBlock = new MaterialPropertyBlock();
            for (int i = 0; i < lanternRenderers.Count; i++)
            {
                var r = lanternRenderers[i];
                if (r == null) continue;
                r.GetPropertyBlock(propBlock);
                propBlock.SetColor("_EmissionColor", glow);
                r.SetPropertyBlock(propBlock);
            }
            for (int i = 0; i < lanternLights.Count; i++)
            {
                var lt = lanternLights[i];
                if (lt != null) lt.intensity = night * 1.5f;
            }
        }
    }
}
