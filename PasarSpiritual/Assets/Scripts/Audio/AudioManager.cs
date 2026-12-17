using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public enum SfxId
{
    Place,
    Sell,
    Purchase,
    SpiritArrive,
    Upgrade,
    UiClick,
    Leaves,
    Quest,
    Loss,
    Win,
    Save,
    Page,
    Warning,
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public const string KMaster = "vol.master";
    public const string KBgm = "vol.bgm";
    public const string KSfx = "vol.sfx";

    [Header("Mixer (Optional)")]
    public AudioMixer mixer;

    [Header("Clips")]
    public AudioClip[] bgmTracks = new AudioClip[0];
    public AudioClip sfxPlace;
    public AudioClip sfxSell;
    public AudioClip sfxPurchase;
    public AudioClip sfxSpiritArrive;
    public AudioClip sfxUpgrade;
    public AudioClip sfxUiClick;

    AudioSource bgmSource;
    readonly List<AudioSource> sfxPool = new List<AudioSource>();
    const string Theme = "Beneath_the_Canopy";
    int trackIndex;
    bool isPlaying = true;
    const int MaxConcurrentSfx = 4;

    public string CurrentTrackName =>
        (bgmTracks != null && bgmTracks.Length > 0 && bgmTracks[trackIndex] != null)
            ? bgmTracks[trackIndex].name.Replace('_', ' ')
            : "Gamelan Senja";

    public bool IsPlaying => isPlaying;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void AutoBoot()
    {
        if (Instance != null) return;
        var go = new GameObject("AudioManager");
        go.AddComponent<AudioManager>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;

        for (int i = 0; i < MaxConcurrentSfx; i++)
        {
            var src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            sfxPool.Add(src);
        }

        LoadDefaultsIfEmpty();
        ApplySavedVolumes();
        PlayCurrentTrack();
    }

    void LoadDefaultsIfEmpty()
    {
        if (bgmTracks == null || bgmTracks.Length == 0)
        {
            var loaded = Resources.LoadAll<AudioClip>("Audio/BGM");
            bgmTracks = loaded;
            // Resource enumeration order varies across builds.
            int theme = System.Array.FindIndex(loaded, clip => clip && clip.name == Theme);
            if (theme >= 0) trackIndex = theme;
        }
        if (sfxPlace == null) sfxPlace = Resources.Load<AudioClip>("Audio/SFX/sfx_place");
        if (sfxSell == null) sfxSell = Resources.Load<AudioClip>("Audio/SFX/sfx_sell");
        if (sfxPurchase == null) sfxPurchase = Resources.Load<AudioClip>("Audio/SFX/sfx_purchase");
        if (sfxSpiritArrive == null) sfxSpiritArrive = Resources.Load<AudioClip>("Audio/SFX/sfx_spirit_arrive");
        if (sfxUpgrade == null) sfxUpgrade = Resources.Load<AudioClip>("Audio/SFX/sfx_upgrade");
        if (sfxUiClick == null) sfxUiClick = Resources.Load<AudioClip>("Audio/SFX/sfx_ui_click");
    }

    public static float LinearToDb(float linear01)
    {
        float clamped = Mathf.Clamp01(linear01);
        if (clamped <= 0.0001f) return -80f;
        return Mathf.Log10(clamped) * 20f;
    }

    public static int WrapTrackIndex(int index, int count)
    {
        if (count <= 0) return 0;
        int m = index % count;
        return m < 0 ? m + count : m;
    }

    public void SetVolume(string prefKey, float linear01)
    {
        float v = Mathf.Clamp01(linear01);
        PlayerPrefs.SetFloat(prefKey, v);
        PlayerPrefs.Save();
        ApplySavedVolumes();
    }

    public float GetVolume(string prefKey, float defaultVal = 0.8f)
    {
        return Mathf.Clamp01(PlayerPrefs.GetFloat(prefKey, defaultVal));
    }

    public void ApplySavedVolumes()
    {
        float master = GetVolume(KMaster, 0.85f);
        float bgm = GetVolume(KBgm, 0.7f);
        float sfx = GetVolume(KSfx, 0.85f);

        if (bgmSource != null) bgmSource.volume = master * bgm;
        foreach (var s in sfxPool)
            if (s != null) s.volume = master * sfx;

        if (mixer != null)
        {
            mixer.SetFloat("MasterVol", LinearToDb(master));
            mixer.SetFloat("BgmVol", LinearToDb(bgm));
            mixer.SetFloat("SfxVol", LinearToDb(sfx));
        }
    }

    bool inPrologue;
    float resumeTime, resumePitch;

    public void SetPrologueMusic(bool active)
    {
        if (!bgmSource || active == inPrologue) return;
        if (active)
        {
            var clip = Resources.Load<AudioClip>("Audio/Rainwater_and_Bamboo");
            if (!clip) return;
            resumeTime = bgmSource.time;
            resumePitch = bgmSource.pitch;
            inPrologue = true;
            bgmSource.Stop();
            bgmSource.clip = clip;
            bgmSource.pitch = 1f;
            if (isPlaying) bgmSource.Play();
        }
        else
        {
            inPrologue = false;
            bgmSource.Stop();
            bgmSource.clip = null;
            bgmSource.pitch = resumePitch;
            PlayCurrentTrack();
            if (bgmSource.clip && resumeTime < bgmSource.clip.length)
                bgmSource.time = resumeTime;
        }
    }

    public void PlayCurrentTrack()
    {
        if (inPrologue) return;
        if (bgmTracks == null || bgmTracks.Length == 0 || bgmSource == null) return;
        trackIndex = WrapTrackIndex(trackIndex, bgmTracks.Length);
        var clip = bgmTracks[trackIndex];
        if (clip == null) return;
        if (clip.name == Theme) bgmSource.pitch = 1f;
        if (bgmSource.clip != clip) bgmSource.clip = clip;
        if (isPlaying && !bgmSource.isPlaying) bgmSource.Play();
    }

    public void SyncWithDayPhase(DayPhase phase)
    {
        if (bgmSource == null) return;
        if (inPrologue) return;
        // Let the theme continue at its recorded tempo across day transitions.
        if (bgmSource.clip && bgmSource.clip.name == Theme) return;
        if (bgmTracks != null && bgmTracks.Length > 1)
        {
            trackIndex = WrapTrackIndex((int)phase, bgmTracks.Length);
            PlayCurrentTrack();
        }
        if (bgmSource.clip && bgmSource.clip.name == Theme) return;
        bgmSource.pitch = phase == DayPhase.Malam ? 0.96f : (phase == DayPhase.Pagi ? 1.02f : 1.0f);
    }

    public void NextTrack()
    {
        if (inPrologue) return;
        if (bgmTracks == null || bgmTracks.Length == 0) return;
        trackIndex = WrapTrackIndex(trackIndex + 1, bgmTracks.Length);
        isPlaying = true;
        PlayCurrentTrack();
    }

    public void PrevTrack()
    {
        if (inPrologue) return;
        if (bgmTracks == null || bgmTracks.Length == 0) return;
        trackIndex = WrapTrackIndex(trackIndex - 1, bgmTracks.Length);
        isPlaying = true;
        PlayCurrentTrack();
    }

    public void TogglePlayPause()
    {
        isPlaying = !isPlaying;
        if (bgmSource == null) return;
        if (isPlaying) bgmSource.Play();
        else bgmSource.Pause();
    }

    readonly Dictionary<SfxId, float> nextCue = new Dictionary<SfxId, float>();

    public static void Cue(SfxId id)
    {
        if (Instance != null) Instance.PlaySfx(id);
    }

    public void PlaySfx(SfxId id)
    {
        float now = Time.unscaledTime;
        if (nextCue.TryGetValue(id, out float next) && now < next) return;
        var clip = GetClip(id);
        if (clip == null) return;

        AudioSource target = null;
        foreach (var s in sfxPool)
        {
            if (!s.isPlaying) { target = s; break; }
        }
        bool ambient = id == SfxId.SpiritArrive || id == SfxId.Purchase;
        if (target == null)
        {
            if (ambient || id == SfxId.UiClick) return;
            target = sfxPool[0];
            target.Stop();
        }
        nextCue[id] = now + (id == SfxId.SpiritArrive ? 12f : ambient ? .45f : .08f);

        // ApplySavedVolumes already sets master and SFX gain on each source.
        target.pitch = id == SfxId.Leaves ? 1f : 1f + .035f * Mathf.Sin(now * 17f);
        target.PlayOneShot(clip, ambient ? .32f : id == SfxId.UiClick ? .48f : .85f);
    }

    AudioClip GetClip(SfxId id)
    {
        switch (id)
        {
            case SfxId.Place: return sfxPlace;
            case SfxId.Sell: return sfxSell;
            case SfxId.Purchase: return sfxPurchase;
            case SfxId.SpiritArrive: return sfxSpiritArrive;
            case SfxId.Upgrade: return sfxUpgrade;
            case SfxId.UiClick: return sfxUiClick;
            case SfxId.Leaves: return Resources.Load<AudioClip>("Audio/SFX/sfx_leaves");
            case SfxId.Quest: return Resources.Load<AudioClip>("Audio/SFX/sfx_quest");
            case SfxId.Loss: return Resources.Load<AudioClip>("Audio/SFX/sfx_loss");
            case SfxId.Win: return Resources.Load<AudioClip>("Audio/SFX/sfx_win");
            case SfxId.Save: return Resources.Load<AudioClip>("Audio/SFX/sfx_save");
            case SfxId.Page: return Resources.Load<AudioClip>("Audio/SFX/sfx_page");
            case SfxId.Warning: return Resources.Load<AudioClip>("Audio/SFX/sfx_warning");
            default: return null;
        }
    }
}
