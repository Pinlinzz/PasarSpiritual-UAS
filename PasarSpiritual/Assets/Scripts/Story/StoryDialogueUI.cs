using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Story &amp; quest dialogue modal for "The Last Lantern" supporting single messages
/// and multi-page backstory sequences (Task 5G / Story Background).
/// </summary>
public class StoryDialogueUI : MonoBehaviour
{
    public static StoryDialogueUI Instance { get; private set; }

    RectTransform modalRt;
    RawImage kitsunePortrait;
    Text speakerText;
    Text bodyText;
    Text btnText;
    readonly List<string> pageQueue = new List<string>();
    int pageIndex;
    bool built;

    public bool IsOpen => modalRt != null && modalRt.gameObject.activeSelf;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public static string FormatSpeaker(string giverId)
    {
        switch (giverId)
        {
            case "kitsune": return "Kitsune — Penjaga Lentera";
            case "kodama": return "Kodama — Penjaga Lembah";
            case "roh_leluhur": return "Roh Leluhur";
            case "roh_pedagang": return "Roh Pedagang";
            default: return "Penjaga Pasar";
        }
    }

    public void Show(string speaker, string message)
    {
        if (string.IsNullOrEmpty(message)) return;
        ShowSequence(speaker, new[] { message });
    }

    public void ShowSequence(string speaker, string[] pages)
    {
        if (pages == null || pages.Length == 0) return;
        EnsureUI();
        if (modalRt == null) return;

        pageQueue.Clear();
        for (int i = 0; i < pages.Length; i++)
            if (!string.IsNullOrEmpty(pages[i])) pageQueue.Add(pages[i]);
        if (pageQueue.Count == 0) return;

        pageIndex = 0;
        speakerText.text = string.IsNullOrEmpty(speaker) ? "Penjaga Pasar" : speaker;
        RenderPage();
        bool showKitsune = speaker == FormatSpeaker("kitsune") ||
            string.Equals(speaker, "Kitsune", System.StringComparison.OrdinalIgnoreCase);
        if (showKitsune && !kitsunePortrait.texture)
            kitsunePortrait.texture = Resources.Load<Texture2D>("KitsunePortrait");
        showKitsune &= kitsunePortrait.texture != null;
        kitsunePortrait.gameObject.SetActive(showKitsune);
        modalRt.anchoredPosition = new Vector2(showKitsune ? 100f : 0f, 118f);
        modalRt.gameObject.SetActive(true);
    }

    void RenderPage()
    {
        bodyText.text = pageQueue[pageIndex];
        bool hasNext = pageIndex < pageQueue.Count - 1;
        if (btnText != null)
            btnText.text = hasNext ? $"Lanjut ({pageIndex + 1}/{pageQueue.Count})" : "Mengerti";
    }

    void AdvanceOrClose()
    {
        if (pageIndex < pageQueue.Count - 1)
        {
            pageIndex++;
            RenderPage();
            return;
        }
        Hide();
    }

    public void Hide()
    {
        pageQueue.Clear();
        if (modalRt != null) modalRt.gameObject.SetActive(false);
    }

    void EnsureUI()
    {
        if (built) return;
        var hudGo = GameObject.Find("HUD Canvas");
        var canvas = hudGo != null ? hudGo.GetComponent<Canvas>() : FindFirstObjectByType<Canvas>();
        if (canvas == null) return;
        built = true;

        modalRt = UIKit.Anchored((RectTransform)canvas.transform, "story-dialogue",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 118f), new Vector2(580f, 156f));
        UIKit.Plate(modalRt, "plate", 580, 156, 0, 0, 0.92f).transform.SetAsFirstSibling();

        kitsunePortrait = UIKit.Node(modalRt, "Kitsune", 224, 224, -212, -68)
            .gameObject.AddComponent<RawImage>();
        kitsunePortrait.raycastTarget = false;

        speakerText = UIKit.Label(modalRt, "Kitsune", 14, UIKit.Accent, 20, 14, 460, TextAnchor.UpperLeft, true);
        bodyText = UIKit.Label(modalRt, "", 13, UIKit.Text, 20, 42, 540);
        bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
        bodyText.verticalOverflow = VerticalWrapMode.Overflow;
        bodyText.rectTransform.sizeDelta = new Vector2(540f, 64f);

        var okBtn = UIKit.ClickArea(modalRt, "btn-story-ok", 124, 30, 436, 114);
        UIKit.Rect(okBtn.transform, "bg", 124, 30, 0, 0, UIKit.Accent, 12f);
        btnText = UIKit.Label(okBtn.transform, "Mengerti", 12, UIKit.Ground, 0, 7, 124, TextAnchor.UpperCenter, true);
        okBtn.onClick.AddListener(AdvanceOrClose);

        modalRt.gameObject.SetActive(false);
    }
}
