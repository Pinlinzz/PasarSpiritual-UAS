using UnityEngine;
using UnityEngine.UI;

// Layar menang (milestone) & kalah (reputasi habis / koin habis)
public class EndScreenUI : MonoBehaviour
{
    CanvasGroup group;
    RectTransform col;
    Text eyebrow, title, sentence, actionLabel, nextTarget;
    Image mark;
    RectTransform[] rows = new RectTransform[4];
    Text[] rowValues = new Text[4];
    bool shown, isWin, isCampaignWin;

    void Start()
    {
        var go = new GameObject("End Screen");
        go.transform.SetParent(transform, false);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        canvas.pixelPerfect = true;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(UIKit.ReferenceW, UIKit.ReferenceH);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        go.AddComponent<GraphicRaycaster>();
        var root = (RectTransform)go.transform;
        group = go.AddComponent<CanvasGroup>();

        UIKit.Panorama(root);
        UIKit.Fullscreen(root, "scrim", UIKit.Ground, .45f);

        col = UIKit.Node(root, "col", 760, 640, 120, 200);
        UIKit.Frame(UIKit.Node(col, "Summary", 856, 694, -48, -42), 856, 694);
        eyebrow = UIKit.Label(col, "Pencapaian pertama", 14, UIKit.Faint, 0, 0, 760);
        title = UIKit.Label(col, "Pasar berdiri.", 64, UIKit.Text, 0, 40, 760, TextAnchor.UpperLeft, true);
        sentence = UIKit.Label(col, "", 20, UIKit.Muted, 0, 150, 620);
        mark = UIKit.Rect(col, "mark", 120, 3, 0, 214, UIKit.Accent);

        string[] labels = { "Koin", "Reputasi", "Bangunan", "Roh dilayani" };
        for (int i = 0; i < 4; i++)
        {
            var row = UIKit.Node(col, "row-" + i, 760, 56, 0, 254 + i * 56);
            UIKit.Label(row, labels[i], 20, UIKit.Muted, 0, 0, 300);
            rowValues[i] = UIKit.Label(row, "0", 20, UIKit.Text, 420, 0, 340, TextAnchor.UpperRight);
            UIKit.Rect(row, "rule", 760, 1, 0, 38, UIKit.Rule);
            rows[i] = row;
        }

        var primary = UIKit.ClickArea(col, "btn-primary", 200, 44, 0, 500);
        UIKit.Rect(primary.transform, "bg", 200, 44, 0, 0, UIKit.Accent, 10f);
        actionLabel = UIKit.Label(primary.transform, "Lanjut", 20, UIKit.Ground, 0, 12, 200, TextAnchor.UpperCenter, true);
        primary.onClick.AddListener(OnPrimary);

        var secondary = UIKit.ClickArea(col, "btn-menu", 220, 44, 240, 500);
        UIKit.Label(secondary.transform, "Ke menu utama", 20, UIKit.Muted, 0, 12, 220);
        secondary.onClick.AddListener(GameFlow.ToMenu);

        nextTarget = UIKit.Label(col, "Target berikutnya 200", 14, UIKit.Accent, 0, 572, 400);

        Hide();
    }

    void Hide()
    {
        group.alpha = 0f;
        group.blocksRaycasts = false;
        shown = false;
    }

    void Update()
    {
        var cm = CurrencyManager.Instance;
        if (cm == null) return;
        bool anyWin = cm.CampaignWon || cm.Won;
        if (!anyWin && !cm.Lost) { if (shown) Hide(); return; }
        if (shown && isWin == anyWin && isCampaignWin == cm.CampaignWon) return;
        Show(anyWin, cm.CampaignWon);
    }

    void Show(bool win, bool campaignWin)
    {
        AudioManager.Cue(win ? SfxId.Win : SfxId.Loss);
        if (!win) Time.timeScale = 0f;
        isWin = win;
        isCampaignWin = campaignWin;
        shown = true;
        TweenJuice.PlayUiPop(col, .32f);
        group.alpha = 1f;
        group.blocksRaycasts = true;

        var cm = CurrencyManager.Instance;
        mark.color = win ? UIKit.Accent : UIKit.Negative;
        actionLabel.text = campaignWin ? "Main Terus" : (win ? "Lanjut" : "Coba lagi");
        nextTarget.gameObject.SetActive(win && !campaignWin);

        if (campaignWin)
        {
            eyebrow.text = "Kisah Selesai · Lembah Suci Terbebas";
            title.text = "Lentera Abadi.";
            sentence.text = "Kabut kelupaan telah sirna di seluruh 20×20 lahan. Manusia dan roh kembali hidup berdampingan.";
        }
        else if (win)
        {
            eyebrow.text = cm.milestone <= 1 ? "Pencapaian pertama" :  "Pencapaian " + cm.milestone;
            title.text = "Pasar berdiri.";
            sentence.text = "Koin mencapai " + cm.winEnergy + ". Pasar ini kini punya nama.";
            nextTarget.text = "Target berikutnya " + cm.NextTarget();
        }
        else
        {
            eyebrow.text = "GAME OVER";
            title.text = cm.Energy <= 0 ? "Pasar padam." : "Pasar sepi.";
            sentence.text = cm.Reputation <= 0
                ? "Reputasi habis. Roh berhenti datang ke pasar."
                : "Energi Spiritual habis. Bangun Telaga Roh sebelum cadangan habis.";
        }

        rowValues[0].text = cm.Coins.ToString();
        rowValues[1].text = cm.Reputation.ToString();
        rowValues[2].text = System.Array.FindAll(FindObjectsOfType<Building>(), b => b.placed).Length.ToString();
        rowValues[3].text = cm.Served.ToString();
    }

    void OnPrimary()
    {
        var cm = CurrencyManager.Instance;
        if (cm != null && cm.CampaignWon)
        {
            Hide();
            return;
        }
        if (cm != null && cm.Won)
        {
            cm.NextMilestone();
            Hide();
            return;
        }
        GameFlow.Restart();
    }
}
