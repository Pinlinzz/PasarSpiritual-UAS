using UnityEngine;
using UnityEngine.UI;

// Main menu sesuai Figma "02 Main menu"
public class MainMenuUI : MonoBehaviour
{
    void Start()
    {
        UIKit.EnsureEventSystem();

        var go = new GameObject("Menu Canvas");
        go.transform.SetParent(transform, false);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = true;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(UIKit.ReferenceW, UIKit.ReferenceH);
        scaler.matchWidthOrHeight = 1f;
        go.AddComponent<GraphicRaycaster>();
        var root = (RectTransform)go.transform;

        // scrim kiri supaya teks kebaca di atas scene 3D
        UIKit.Fullscreen(root, "scrim", Color.black, 0.78f);

        UIKit.Label(root, "Pasar", 84, UIKit.Text, 120, 268, 720, TextAnchor.UpperLeft, true);
        UIKit.Label(root, "Spiritual", 84, UIKit.Text, 120, 360, 720, TextAnchor.UpperLeft, true);
        UIKit.Rect(root, "mark", 112, 3, 120, 476, UIKit.Accent);
        UIKit.Label(root, "Bangun pasar tempat roh berdagang di tanah Jawa.", 19, UIKit.Muted, 120, 506, 620);

        SettingsUI.Apply();

        bool hasSave = SaveManager.HasValidSave();
        string[] items = { "Mulai", "Lanjutkan", "Pengaturan", "Keluar" };
        for (int i = 0; i < items.Length; i++)
        {
            float y = 576 + i * 54;
            bool active = i == 0 || (i == 1 && hasSave);
            var btn = UIKit.ClickArea(root, "menu-" + items[i], 420, 50, 120, y - 4);
            UIKit.Label(btn.transform, items[i], 24, active ? UIKit.Text : UIKit.Faint, 0, 4, 420);
            var line = UIKit.Rect(btn.transform, "active", 88, 1, 0, 42, UIKit.Accent);
            line.enabled = i == 0;

            int idx = i;
            btn.onClick.AddListener(() =>
            {
                if (idx == 0) GameFlow.Play();
                else if (idx == 1) { if (hasSave) GameFlow.Play(); }
                else if (idx == 3) GameFlow.Quit();
                else SettingsUI.Open();
            });
        }

        UIKit.Label(root, "Tugas Game Development", 12, UIKit.Dim, 120, 1014, 400);

        // fakta sesi, kanan bawah
        string[,] facts = { { "Bangunan tersedia", "9" }, { "Roh Nusantara", "2 jenis" }, { "Durasi sesi", "10–15 menit" } };
        for (int i = 0; i < facts.GetLength(0); i++)
        {
            float y = 700 + i * 46;
            UIKit.Label(root, facts[i, 0], 15, UIKit.Faint, 1260, y, 300);
            UIKit.Label(root, facts[i, 1], 15, UIKit.Text, 1620, y, 180, TextAnchor.UpperRight);
            UIKit.Rect(root, "fact-rule", 540, 1, 1260, y + 30, UIKit.Rule);
        }

        UIKit.Label(root, "Energi awal", 13, UIKit.Faint, 1260, 876, 300);
        UIKit.Label(root, "40", 40, UIKit.Text, 1260, 902, 80, TextAnchor.UpperLeft, true);
        UIKit.Label(root, "→", 20, UIKit.Dim, 1330, 918, 36);
        UIKit.Label(root, "100", 40, UIKit.Accent, 1372, 902, 120, TextAnchor.UpperLeft, true);
        UIKit.Label(root, "target pasar berdiri", 13, UIKit.Muted, 1372, 952, 220);

        // dibangun terakhir supaya panelnya menutupi tombol menu di belakangnya
        SettingsUI.Build(root);
    }
}
