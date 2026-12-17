using UnityEngine;
using UnityEngine.UI;


public class MainMenuUI : MonoBehaviour
{
    public static string ResolveStartTargetScene()
        => PlayerPrefs.GetInt(TutorialController.TutorialCompletedKey, 0) == 0
            ? GameFlow.TutorialScene
            : GameFlow.GameScene;

    RectTransform menu;

    void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) SettingsUI.CloseIfOpen();
        if (!menu) return;
        float aspect = (float)Screen.width / Mathf.Max(Screen.height, 1);
        float center = Mathf.Lerp(.5f, .245f, Mathf.InverseLerp(.6f, 1.2f, aspect));
        menu.anchorMin = menu.anchorMax = new Vector2(center, .5f);
        menu.localScale = Vector3.one * Mathf.Min(1f, aspect * center * 3.1f);
    }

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

        SettingsUI.Apply();
        var art = UIKit.Node(root, "Pasar malam", 0, 0, 0, 0);
        UIKit.Stretch(art);
        art.pivot = new Vector2(.25f, .5f);
        var image = art.gameObject.AddComponent<RawImage>();
        image.texture = Resources.Load<Texture2D>("Menu/Pasar");
        image.raycastTarget = false;
        var fit = art.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fit.aspectRatio = (float)image.texture.width / image.texture.height;

        menu = UIKit.Anchored(root, "Menu", new Vector2(.245f,.5f),
            Vector2.one * .5f, Vector2.zero, new Vector2(700, 800));
        var font = Resources.Load<Font>("Menu/Berkshire");
        var gold = UIKit.Hex("FFC563");
        var ivory = UIKit.Hex("FFF0C9");

        void Title(string word, int size, float y, Color ink)
        {
            var line = UIKit.Label(menu, word, size, ink, 0, y, 700, TextAnchor.MiddleCenter);
            line.font = font;
            var shadow = line.gameObject.AddComponent<Shadow>();
            shadow.effectColor = UIKit.Hex("572C20");
            shadow.effectDistance = new Vector2(2,-5);
        }

        Title("Pasar", 142, 0, ivory);
        Title("Spiritual", 148, 126, gold);
        for (int side = -1; side <= 1; side += 2)
        {
            UIKit.Rect(menu, "Rule", 174, 2, side < 0 ? 144 : 382, 359, gold);
            Diamond(menu, 350 + 21 * side, 360, 6, gold);
        }
        Diamond(menu, 350, 360, 15, gold);

        int row = 0;
        void Action(string label, UnityEngine.Events.UnityAction callback)
        {
            bool primary = row == 0;
            var button = UIKit.ClickArea(menu, label, 390, 82, 155, 397 + row++ * 86);
            var text = UIKit.Label(button.transform, label, primary ? 43 : 37,
                Color.white, 0, 0, 390, TextAnchor.MiddleCenter);
            UIKit.Stretch(text.rectTransform);
            text.font = font;
            if (primary)
            {
                button.image.color = Color.white;
                button.image.sprite = UIKit.Rounded;
                button.image.type = Image.Type.Sliced;
                text.color = UIKit.Hex("301D13");
                Diamond(button.transform, 32, 41, 10, text.color);
                Diamond(button.transform, 358, 41, 10, text.color);
            }
            else button.targetGraphic = text;

            var colors = button.colors;
            colors.normalColor = primary ? gold : ivory;
            colors.highlightedColor = colors.selectedColor = primary ? ivory : gold;
            colors.pressedColor = UIKit.Hex("EC9148");
            button.colors = colors;
            button.transition = Selectable.Transition.ColorTint;
            button.onClick.AddListener(callback);
        }

        var slots = BuildLoadSlotModal(root, gold);
        if (SaveManager.HasAnyValidSave()) Action("Lanjutkan", () =>
        {
            slots.alpha = 1;
            slots.blocksRaycasts = slots.interactable = true;
        });
        Action("Mulai", () =>
        {
            SaveManager.ActiveSlot = 1;
            SaveManager.PendingLoad = false;
            if (ResolveStartTargetScene() == GameFlow.TutorialScene) GameFlow.PlayTutorial();
            else GameFlow.Play();
        });
        Action("Latihan", () => { SaveManager.PendingLoad = false; GameFlow.PlayTutorial(); });
        Action("Pengaturan", SettingsUI.Open);
        Action("Keluar", GameFlow.Quit);
        SettingsUI.Build(root);
    }

    static void Diamond(Transform parent, float x, float y, float size, Color color)
    {
        var mark = UIKit.Rect(parent, "Diamond", size, size, x, y, color).rectTransform;
        mark.pivot = Vector2.one * .5f;
        mark.localRotation = Quaternion.Euler(0, 0, 45);
    }
    CanvasGroup BuildLoadSlotModal(RectTransform root, Color gold)
    {
        var overlay = UIKit.Fullscreen(root, "Slot overlay", UIKit.Ground, .72f);
        overlay.raycastTarget = true;
        var modal = UIKit.Anchored(overlay.transform, "load-slot-modal", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(560f, 300f));
        UIKit.Plate(modal, "plate", 560, 300, 0, 0, 0.95f);
        UIKit.Label(modal, "Pilih Simpanan", 26, gold, 24, 20, 400, TextAnchor.UpperLeft, true);

        var cg = overlay.gameObject.AddComponent<CanvasGroup>();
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
