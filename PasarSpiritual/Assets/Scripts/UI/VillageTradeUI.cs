using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Panel Dagang Desa Luar (terbuka di MarketLevel >= 4) untuk membeli/menjual Kayu & Batu
/// agar pemain bebas dari soft-lock saat TerrainProp liar habis (Task A4).
/// </summary>
public class VillageTradeUI : MonoBehaviour
{
    public static VillageTradeUI Instance { get; private set; }
    public static bool IsOpen { get; private set; }

    public const int UnlockMarketLevel = 4;

    CanvasGroup panelGroup;
    Text statusLabel;
    Text feedbackLabel;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
        IsOpen = false;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            IsOpen = false;
        }
    }

    public void Mount(RectTransform canvasRt)
    {
        if (canvasRt == null || panelGroup != null) return;

        var root = UIKit.Anchored(canvasRt, "dagang-desa", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        UIKit.Stretch(root);
        panelGroup = root.gameObject.AddComponent<CanvasGroup>();

        var scrim = UIKit.ClickArea(root, "scrim", 0, 0, 0, 0);
        UIKit.Stretch((RectTransform)scrim.transform);
        scrim.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f);
        scrim.onClick.AddListener(() => SetOpen(false));

        var panel = UIKit.Anchored(root, "panel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560f, 380f));
        UIKit.Rect(panel, "bg", 560, 380, 0, 0, new Color(0.067f, 0.098f, 0.075f, 0.96f), 14f).raycastTarget = true;

        UIKit.Label(panel, "Dagang Desa Luar", 20, UIKit.Accent, 24, 18, 360, TextAnchor.UpperLeft, true);
        var closeBtn = UIKit.ClickArea(panel, "btn-tutup", 86, 28, 450, 18);
        UIKit.Rect(closeBtn.transform, "bg", 86, 28, 0, 0, UIKit.Raised, 6f);
        UIKit.Label(closeBtn.transform, "Tutup [Esc]", 11, UIKit.Text, 0, 6, 86, TextAnchor.UpperCenter, true);
        closeBtn.onClick.AddListener(() => SetOpen(false));

        statusLabel = UIKit.Label(panel, "", 13, UIKit.Muted, 24, 48, 512);
        UIKit.Rect(panel, "rule", 512, 1, 24, 74, UIKit.Rule);

        // Desa Alasjati (Kayu)
        UIKit.Label(panel, "Desa Alasjati · Pemasok Kayu", 14, UIKit.Text, 24, 88, 512, TextAnchor.UpperLeft, true);
        AddTradeButton(panel, "Beli 15 Kayu · 10 Energi", 24, 118, 164, () => HandleTradeResult(TryBuyWood(10, 15), "+15 Kayu dari Desa Alasjati"));
        AddTradeButton(panel, "Beli 35 Kayu · 20 Energi", 198, 118, 164, () => HandleTradeResult(TryBuyWood(20, 35), "+35 Kayu dari Desa Alasjati"));
        AddTradeButton(panel, "Jual 20 Kayu · +8 Energi", 372, 118, 164, () => HandleTradeResult(TrySellWood(20, 8), "+8 Energi dari jual Kayu"));

        // Desa Watuagung (Batu)
        UIKit.Label(panel, "Desa Watuagung · Pemasok Batu", 14, UIKit.Text, 24, 184, 512, TextAnchor.UpperLeft, true);
        AddTradeButton(panel, "Beli 12 Batu · 10 Energi", 24, 214, 164, () => HandleTradeResult(TryBuyStone(10, 12), "+12 Batu dari Desa Watuagung"));
        AddTradeButton(panel, "Beli 28 Batu · 20 Energi", 198, 214, 164, () => HandleTradeResult(TryBuyStone(20, 28), "+28 Batu dari Desa Watuagung"));
        AddTradeButton(panel, "Jual 20 Batu · +8 Energi", 372, 214, 164, () => HandleTradeResult(TrySellStone(20, 8), "+8 Energi dari jual Batu"));

        feedbackLabel = UIKit.Label(panel, "Stok dagang mengikuti kapasitas gudang pasar.", 12, UIKit.Faint, 24, 336, 512);

        SetOpen(false);
    }

    void AddTradeButton(RectTransform parent, string text, float x, float y, float w, UnityEngine.Events.UnityAction onClick)
    {
        var btn = UIKit.ClickArea(parent, "trade-" + text, w, 40, x, y);
        UIKit.Rect(btn.transform, "bg", w, 40, 0, 0, UIKit.Raised, 8f);
        UIKit.Label(btn.transform, text, 11, UIKit.Text, 6, 12, w - 12, TextAnchor.UpperCenter, true);
        btn.onClick.AddListener(onClick);
    }

    void HandleTradeResult(bool ok, string successMsg)
    {
        RefreshStatus();
        if (feedbackLabel == null) return;
        feedbackLabel.text = ok ? successMsg : "Gagal: Energi/bahan kurang atau gudang penuh.";
        feedbackLabel.color = ok ? UIKit.Accent : UIKit.Negative;
    }

    static bool CanTrade(CurrencyManager cm)
    {
        if (cm == null) return false;
        if (cm.MarketLevel >= UnlockMarketLevel) return true;
        return TutorialOverrideProfile.Active != null && TutorialOverrideProfile.Active.AllowTradePreview;
    }

    public void Toggle() => SetOpen(!IsOpen);

    public void SetOpen(bool open)
    {
        if (open && !CanTrade(CurrencyManager.Instance)) return;
        IsOpen = open;
        if (panelGroup == null) return;
        panelGroup.alpha = open ? 1f : 0f;
        panelGroup.blocksRaycasts = open;
        if (open) RefreshStatus();
    }

    public void RefreshStatus()
    {
        var cm = CurrencyManager.Instance;
        if (statusLabel == null || cm == null) return;
        string baseText = $"Energi: {cm.Energy}   ·   Kayu: {cm.Wood}/{cm.WoodCapacity}   ·   Batu: {cm.Stone}/{cm.StoneCapacity}";
        if (TutorialOverrideProfile.Active != null && TutorialOverrideProfile.Active.AllowTradePreview && cm.MarketLevel < UnlockMarketLevel)
            baseText += "   [Pratinjau Tutorial · Kampanye: Lv 4]";
        statusLabel.text = baseText;
    }

    public static bool TryBuyWood(int energyCost, int woodAmount)
    {
        var cm = CurrencyManager.Instance;
        if (!CanTrade(cm)) return false;
        if (cm.Wood >= cm.WoodCapacity || !cm.Spend(energyCost)) return false;
        int added = cm.AddWood(woodAmount);
        GameplayEvents.EmitVillageTraded("Desa Alasjati", "Kayu", added, -energyCost);
        return added > 0;
    }

    public static bool TryBuyStone(int energyCost, int stoneAmount)
    {
        var cm = CurrencyManager.Instance;
        if (!CanTrade(cm)) return false;
        if (cm.Stone >= cm.StoneCapacity || !cm.Spend(energyCost)) return false;
        int added = cm.AddStone(stoneAmount);
        GameplayEvents.EmitVillageTraded("Desa Watuagung", "Batu", added, -energyCost);
        return added > 0;
    }

    public static bool TrySellWood(int woodCost, int energyGain)
    {
        var cm = CurrencyManager.Instance;
        if (!CanTrade(cm)) return false;
        if (!cm.SpendResources(0, woodCost, 0)) return false;
        cm.Earn(energyGain);
        GameplayEvents.EmitVillageTraded("Desa Alasjati", "Kayu", -woodCost, energyGain);
        return true;
    }

    public static bool TrySellStone(int stoneCost, int energyGain)
    {
        var cm = CurrencyManager.Instance;
        if (!CanTrade(cm)) return false;
        if (!cm.SpendResources(0, 0, stoneCost)) return false;
        cm.Earn(energyGain);
        GameplayEvents.EmitVillageTraded("Desa Watuagung", "Batu", -stoneCost, energyGain);
        return true;
    }
}
