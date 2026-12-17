using UnityEngine;
using UnityEngine.UI;

// Panel pengaturan main menu. Tiga settingan yang benar-benar mengubah sesuatu:
// sensitivitas kamera, kualitas grafis, mode layar. Disimpan di PlayerPrefs.
public static class SettingsUI
{
    const string KSens = "set.sens";
    const string KQual = "set.quality";
    const string KFull = "set.full";

    static readonly string[] QualityNames = { "Rendah", "Sedang", "Tinggi" };

    public static float Sens
    {
        get { return Mathf.Clamp(PlayerPrefs.GetFloat(KSens, 1f), 0.4f, 2f); }
        set
        {
            PlayerPrefs.SetFloat(KSens, Mathf.Clamp(Mathf.Round(value * 10f) / 10f, 0.4f, 2f));
            PlayerPrefs.Save();
        }
    }

    public static int Quality
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt(KQual, 2), 0, 2); }
        set
        {
            PlayerPrefs.SetInt(KQual, Mathf.Clamp(value, 0, 2));
            PlayerPrefs.Save();
        }
    }

    public static bool Fullscreen
    {
        get { return PlayerPrefs.GetInt(KFull, 0) == 1; }
        set
        {
            PlayerPrefs.SetInt(KFull, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    // dipanggil di main menu sebelum UI dibangun
    public static void Apply()
    {
        int n = QualitySettings.names.Length;
        int level = Quality == 0 ? 0 : Quality == 1 ? Mathf.Max(0, n / 2) : n - 1;
        QualitySettings.SetQualityLevel(level, true);

        var mode = Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        if (Screen.fullScreenMode != mode) Screen.fullScreenMode = mode;
    }

    public static void Build(Transform root)
    {
        var go = new GameObject("pengaturan", typeof(RectTransform));
        go.transform.SetParent(root, false);
        UIKit.Stretch((RectTransform)go.transform);
        var cg = go.AddComponent<CanvasGroup>();

        // klik di luar panel = tutup. Fullscreen() default-nya raycastTarget=false,
        // jadi harus dinyalakan biar bisa jadi tombol sekaligus penahan klik menu di belakang.
        var scrim = UIKit.Fullscreen(go.transform, "set-scrim", UIKit.Ground, .7f);
        scrim.raycastTarget = true;
        var close = scrim.gameObject.AddComponent<Button>();
        close.transition = Selectable.Transition.None;
        close.onClick.AddListener(() => SetOpen(go, false));

        var panel = UIKit.Anchored(go.transform, "panel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(640f, 640f));
        // bg harus nangkap raycast, kalau tidak klik di area kosong panel
        // tembus ke scrim di belakangnya dan panel ketutup sendiri
        UIKit.Frame(panel, 640, 640);
        UIKit.Label(panel, "Pengaturan", 40, UIKit.Accent, 40, 34, 400, TextAnchor.UpperLeft, true);
        UIKit.Label(panel, "Perubahan tersimpan otomatis.", 18, UIKit.Dim, 40, 94, 520);

        Row(panel, "Sensitivitas kamera", 140,
            () => Sens.ToString("0.0") + "×",
            d => Sens = Sens + d * 0.2f);

        Row(panel, "Kualitas grafis", 214,
            () => QualityNames[Quality],
            d => { Quality = (Quality + d + 3) % 3; Apply(); });

        Row(panel, "Mode layar", 288,
            () => Fullscreen ? "Layar penuh" : "Jendela",
            d => { Fullscreen = !Fullscreen; Apply(); });

        Row(panel, "Volume Musik (BGM)", 362,
            () => Mathf.RoundToInt(PlayerPrefs.GetFloat(AudioManager.KBgm, 0.7f) * 100f) + "%",
            d =>
            {
                float v = Mathf.Clamp01(PlayerPrefs.GetFloat(AudioManager.KBgm, 0.7f) + d * 0.1f);
                PlayerPrefs.SetFloat(AudioManager.KBgm, v);
                PlayerPrefs.Save();
                if (AudioManager.Instance != null) AudioManager.Instance.SetVolume(AudioManager.KBgm, v);
            });

        Row(panel, "Volume Efek (SFX)", 436,
            () => Mathf.RoundToInt(PlayerPrefs.GetFloat(AudioManager.KSfx, 0.85f) * 100f) + "%",
            d =>
            {
                float v = Mathf.Clamp01(PlayerPrefs.GetFloat(AudioManager.KSfx, 0.85f) + d * 0.1f);
                PlayerPrefs.SetFloat(AudioManager.KSfx, v);
                PlayerPrefs.Save();
                if (AudioManager.Instance != null) AudioManager.Instance.SetVolume(AudioManager.KSfx, v);
            });

        var done = UIKit.ClickArea(panel, "btn-tutup", 150, 42, 450, 556);
        UIKit.Rect(done.transform, "bg", 150, 42, 0, 0, UIKit.Accent, 10f);
        UIKit.Label(done.transform, "Tutup", 18, UIKit.Ground, 0, 11, 150, TextAnchor.UpperCenter, true);
        done.onClick.AddListener(() => SetOpen(go, false));

        UIKit.Label(panel, "Klik di luar panel juga menutup.", 16, UIKit.Dim, 40, 568, 380);

        panelRoot = go;
        SetOpen(go, false);
    }

    static void Row(Transform panel, string name, float y, System.Func<string> read, System.Action<int> step)
    {
        UIKit.Label(panel, name, 20, UIKit.Muted, 40, y + 6, 340);

        var val = UIKit.Label(panel, read(), 20, UIKit.Text, 410, y + 6, 140, TextAnchor.UpperCenter, true);

        var minus = UIKit.ClickArea(panel, "min-" + name, 40, 40, 360, y - 2);
        UIKit.Rect(minus.transform, "key", 40, 40, 0, 0, UIKit.Raised, 8);
        UIKit.Label(minus.transform, "–", 24, UIKit.Accent, 0, 4, 40, TextAnchor.UpperCenter);
        minus.onClick.AddListener(() => { step(-1); val.text = read(); });

        var plus = UIKit.ClickArea(panel, "plus-" + name, 40, 40, 560, y - 2);
        UIKit.Rect(plus.transform, "key", 40, 40, 0, 0, UIKit.Raised, 8);
        UIKit.Label(plus.transform, "+", 24, UIKit.Text, 0, 4, 40, TextAnchor.UpperCenter);
        plus.onClick.AddListener(() => { step(1); val.text = read(); });

        UIKit.Rect(panel, "rule-" + name, 560, 1, 40, y + 46, UIKit.Rule);
    }

    static GameObject panelRoot;

    public static void Open()
    {
        if (panelRoot == null) return;
        panelRoot.transform.SetAsLastSibling();
        SetOpen(panelRoot, true);
        TweenJuice.PlayUiPop(panelRoot.transform.Find("panel") as RectTransform, .24f);
    }

    static void SetOpen(GameObject go, bool on)
    {
        var cg = go.GetComponent<CanvasGroup>();
        cg.alpha = on ? 1f : 0f;
        cg.blocksRaycasts = on;
        cg.interactable = on;
    }

    public static bool CloseIfOpen()
    {
        if (!(panelRoot && panelRoot.GetComponent<CanvasGroup>().interactable)) return false;
        SetOpen(panelRoot, false);
        return true;
    }
}
