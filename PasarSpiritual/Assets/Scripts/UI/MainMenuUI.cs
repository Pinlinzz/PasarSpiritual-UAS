using UnityEngine;
using UnityEngine.UI;


public class MainMenuUI : MonoBehaviour
{
    public static string ResolveStartTargetScene()
        => PlayerPrefs.GetInt(TutorialController.TutorialCompletedKey, 0) == 0
            ? GameFlow.TutorialScene
            : GameFlow.GameScene;

    RectTransform menu;
    SaveSlotsUI slots;

    void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !SettingsUI.CloseIfOpen()) slots?.Close();
        if (!menu) return;
        float aspect = (float)Screen.width / Mathf.Max(Screen.height, 1);
        float center = Mathf.Lerp(.5f, .245f, Mathf.InverseLerp(.6f, 1.2f, aspect));
        menu.anchorMin = menu.anchorMax = new Vector2(center, .5f);
        menu.localScale = Vector3.one * Mathf.Min(1f, aspect * center * 2.82f);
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

        var logo = UIKit.Node(menu, "Pasar Spiritual", 650, 325, 25, 24).gameObject.AddComponent<RawImage>();
        logo.texture = Resources.Load<Texture2D>("Menu/Wordmark");
        logo.raycastTarget = false;

        int row = 0;
        void Action(string label, UnityEngine.Events.UnityAction callback)
        {
            bool primary = row == 0;
            var button = UIKit.ClickArea(menu, label, 460, 80, 120, 390 + row++ * 86);
            var text = UIKit.Label(button.transform, label, primary ? 39 : 33,
                Color.white, 0, 0, 390, TextAnchor.MiddleCenter);
            UIKit.Stretch(text.rectTransform);
            text.font = font;
            if (primary)
            {
                var sash = UIKit.Node(button.transform, "Pita", 494, 86, -17, -3).gameObject.AddComponent<RawImage>();
                sash.texture = Resources.Load<Texture2D>("Menu/Sash");
                sash.raycastTarget = false;
                sash.transform.SetAsFirstSibling();
                button.targetGraphic = sash;
                text.color = ivory;
                Diamond(button.transform, 47, 40, 10, gold);
                Diamond(button.transform, 413, 40, 10, gold);
            }
            else button.targetGraphic = text;

            var colors = button.colors;
            colors.normalColor = primary ? Color.white : ivory;
            colors.highlightedColor = colors.selectedColor = primary ? new Color(1.3f, 1.35f, 1.15f) : gold;
            colors.pressedColor = UIKit.Hex("EC9148");
            button.colors = colors;
            button.transition = Selectable.Transition.ColorTint;
            button.onClick.AddListener(callback);
        }

        slots = new SaveSlotsUI(root);
        Action("Permainan Baru", () =>
        {
            SaveManager.PendingLoad = false;
            SaveManager.ActiveSlot = 1;
            GameFlow.Play();
        });
        Action("Muat Permainan", () => slots.Open(false));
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
}
