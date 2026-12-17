using UnityEngine;
using UnityEngine.UI;


public class MainMenuUI : MonoBehaviour
{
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
            var button = UIKit.ClickArea(menu, label, 390, 82, 155, 418 + row++ * 94);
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

        if (SaveManager.HasValidSave()) Action("Lanjutkan", GameFlow.Play);
        Action("Mulai", GameFlow.Play);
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
