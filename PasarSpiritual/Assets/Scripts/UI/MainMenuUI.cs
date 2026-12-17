using UnityEngine;
using UnityEngine.UI;

// Main menu sesuai Figma "02 Main menu"
public class MainMenuUI : MonoBehaviour
{
    public static string ResolveStartTargetScene()
        => PlayerPrefs.GetInt(TutorialController.TutorialCompletedKey, 0) == 0
            ? GameFlow.TutorialScene
            : GameFlow.GameScene;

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

        bool hasSave = SaveManager.HasAnyValidSave();
        CanvasGroup loadSlotModal = null;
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
                    SaveManager.ActiveSlot = 1;
                    SaveManager.PendingLoad = false;
                    if (ResolveStartTargetScene() == GameFlow.TutorialScene) GameFlow.PlayTutorial();
                    else GameFlow.Play();
                }
                else if (idx == 1)
                {
                    if (hasSave && loadSlotModal != null)
                    {
                        loadSlotModal.alpha = 1f;
                        loadSlotModal.blocksRaycasts = true;
                        loadSlotModal.interactable = true;
                    }
                }
                else if (idx == 2) { SaveManager.PendingLoad = false; GameFlow.PlayTutorial(); }
                else if (idx == 4) GameFlow.Quit();
                else SettingsUI.Open();
            });
        }

        loadSlotModal = BuildLoadSlotModal(root, oboroGold);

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

    CanvasGroup BuildLoadSlotModal(RectTransform root, Color gold)
    {
        var modal = UIKit.Anchored(root, "load-slot-modal", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(560f, 300f));
        UIKit.Plate(modal, "plate", 560, 300, 0, 0, 0.95f);
        UIKit.Label(modal, "PILIH PROGRESS SIMPAN", 18, gold, 24, 20, 400, TextAnchor.UpperLeft, true);

        var cg = modal.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.blocksRaycasts = false;
        cg.interactable = false;

        var closeBtn = UIKit.ClickArea(modal, "btn-close-load-slots", 80, 30, 456, 16);
        UIKit.Rect(closeBtn.transform, "bg", 80, 30, 0, 0, UIKit.Raised, 8f);
        UIKit.Label(closeBtn.transform, "Batal", 13, UIKit.Muted, 0, 6, 80, TextAnchor.UpperCenter);
        closeBtn.onClick.AddListener(() =>
        {
            cg.alpha = 0f;
            cg.blocksRaycasts = false;
            cg.interactable = false;
        });

        for (int i = 0; i < SaveManager.MaxSlots; i++)
        {
            int slot = i + 1;
            bool valid = SaveManager.HasValidSave(slot);
            var row = UIKit.ClickArea(modal, "load-slot-" + slot, 512, 56, 24, 72 + i * 68);
            UIKit.Rect(row.transform, "bg", 512, 56, 0, 0, UIKit.Raised, 10f);
            UIKit.Label(row.transform, SaveManager.FormatSlotSummary(slot), 15, valid ? UIKit.Text : UIKit.Dim, 16, 18, 480, TextAnchor.UpperLeft);
            row.onClick.AddListener(() =>
            {
                if (!valid) return;
                SaveManager.ActiveSlot = slot;
                SaveManager.PendingLoad = true;
                GameFlow.Play();
            });
        }

        return cg;
    }
}
