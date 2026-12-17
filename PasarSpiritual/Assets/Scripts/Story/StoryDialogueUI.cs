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
    RectTransform frame, copy;
    Image rule;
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
        frame.gameObject.SetActive(showKitsune);
        if (showKitsune) speakerText.text = "Kitsune";
        copy.anchoredPosition = new Vector2(showKitsune ? 230 : 24, -14);
        float width = showKitsune ? 610 : 816;
        bodyText.rectTransform.sizeDelta = new Vector2(width, 96);
        rule.rectTransform.sizeDelta = new Vector2(width, 2);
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
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 32f), new Vector2(864, 224));
        UIKit.Rect(modalRt, "Shadow", 864, 224, 0, 6, Color.black, 16, .32f);
        UIKit.Rect(modalRt, "Brass", 864, 224, 0, 0, UIKit.Hex("C8934C"), 16);
        UIKit.Rect(modalRt, "Ink", 860, 220, 2, 2, UIKit.Hex("09292C"), 14);
        frame = UIKit.Node(modalRt, "Portrait", 204, 204, 10, 10);
        UIKit.Rect(frame, "Trim", 204, 204, 0, 0, UIKit.Hex("A87643"));
        UIKit.Rect(frame, "Inset", 200, 200, 2, 2, UIKit.Hex("291B17"));
        kitsunePortrait = UIKit.Node(frame, "Kitsune", 196, 196, 4, 4).gameObject.AddComponent<RawImage>();
        kitsunePortrait.raycastTarget = false;
        UIKit.Label(frame, "PENJAGA LENTERA", 15, UIKit.Muted, 360, 18, 360, TextAnchor.UpperLeft, true);

        copy = UIKit.Node(modalRt, "Dialogue", 598, 156, 236, 14);
        speakerText = UIKit.Label(copy, "", 32, UIKit.Accent, 0, 0, 598, TextAnchor.UpperLeft, true);
        rule = UIKit.Rect(copy, "Rule", 598, 2, 0, 47, UIKit.Accent, 0, .32f);
        bodyText = UIKit.Label(copy, "", 20, UIKit.Text, 0, 58, 598);
        bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
        bodyText.verticalOverflow = VerticalWrapMode.Truncate;
        bodyText.resizeTextForBestFit = true;
        bodyText.resizeTextMinSize = 13;
        bodyText.resizeTextMaxSize = 20;

        var okBtn = UIKit.ClickArea(modalRt, "btn-story-ok", 158, 40, 682, 168);
        UIKit.Rect(okBtn.transform, "Brass", 158, 40, 0, 0, UIKit.Hex("976632"), 5);
        UIKit.Rect(okBtn.transform, "Inset", 154, 36, 2, 2, UIKit.Hex("153B39"), 5);
        btnText = UIKit.Label(okBtn.transform, "Mengerti", 17, UIKit.Accent, 0, 8, 158, TextAnchor.UpperCenter, true);
        okBtn.onClick.AddListener(AdvanceOrClose);

        modalRt.gameObject.SetActive(false);
    }
}
