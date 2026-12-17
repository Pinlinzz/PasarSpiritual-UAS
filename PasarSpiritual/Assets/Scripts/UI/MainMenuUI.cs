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

        // Latar deep forest-night ala Oboro no Ichi
        var oboroBg = new Color(0.055f, 0.082f, 0.063f, 0.92f);
        var oboroGold = new Color(0.85f, 0.72f, 0.45f, 1f);
        var oboroCream = new Color(0.88f, 0.85f, 0.76f, 1f);

        UIKit.Fullscreen(root, "scrim", oboroBg, 0.92f);

        var center = UIKit.Anchored(root, "menu-center", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(1200f, 700f));

        UIKit.Label(center, "P A S A R   S P I R I T U A L", 56, oboroGold, 0, 40, 1200, TextAnchor.UpperCenter, true);
        UIKit.Label(center, "-  Pasar Nusantara  -", 22, oboroGold, 200, 120, 800, TextAnchor.UpperCenter);

        SettingsUI.Apply();

        bool hasSave = SaveManager.HasValidSave();
        string[] items = { "Mulai", "Lanjutkan", "Latihan (Tutorial)", "Pengaturan", "Keluar" };
        for (int i = 0; i < items.Length; i++)
        {
            float y = 220 + i * 68;
            bool active = i != 1 || hasSave;
            var btn = UIKit.ClickArea(center, "menu-" + items[i], 400, 50, 400, y);
            UIKit.Label(btn.transform, items[i], 26, i == 0 ? oboroGold : (active ? oboroCream : UIKit.Faint), 0, 8, 400, TextAnchor.UpperCenter);

            int idx = i;
            btn.onClick.AddListener(() =>
            {
                if (idx == 0)
                {
                    SaveManager.PendingLoad = false;
                    if (PlayerPrefs.GetInt("pasar.tutorial_completed", 0) == 0) GameFlow.PlayTutorial();
                    else GameFlow.Play();
                }
                else if (idx == 1) { if (hasSave) { SaveManager.PendingLoad = true; GameFlow.Play(); } }
                else if (idx == 2) { SaveManager.PendingLoad = false; GameFlow.PlayTutorial(); }
                else if (idx == 4) GameFlow.Quit();
                else SettingsUI.Open();
            });
        }

        UIKit.Label(root, "Tugas Game Development", 12, UIKit.Dim, 120, 1014, 400);

        // fakta sesi, kanan bawah
        string[,] facts = { { "Bangunan tersedia", "29" }, { "Roh & Fauna", "6 jenis" }, { "Durasi sesi", "10–15 menit" } };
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
