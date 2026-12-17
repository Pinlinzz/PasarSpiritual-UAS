using UnityEngine;
using UnityEngine.UI;

// Kartu inspector ala Oboro no Ichi untuk melihat stok & upgrade stan (Lv 1..3)
public class StallUpgradeCardUI : MonoBehaviour
{
    public static StallUpgradeCardUI Instance { get; private set; }

    public bool IsVisible { get; private set; }
    ProductionBuilding target;
    RectTransform cardRt;
    Text titleText, infoText, btnText;
    Button upgradeBtn;
    LineRenderer wireframe;

    void Awake()
    {
        Instance = this;
    }

    public void Show(ProductionBuilding stall)
    {
        if (stall == null) { Hide(); return; }
        target = stall;
        IsVisible = true;
        EnsureUI();
        if (cardRt != null) cardRt.gameObject.SetActive(true);
        UpdateWireframe(true);
        RefreshText();
    }

    public void Hide()
    {
        IsVisible = false;
        target = null;
        if (cardRt != null) cardRt.gameObject.SetActive(false);
        UpdateWireframe(false);
    }

    void UpdateWireframe(bool show)
    {
        if (!show || target == null)
        {
            if (wireframe != null) wireframe.enabled = false;
            return;
        }
        if (wireframe == null)
        {
            var wfGo = new GameObject("SelectionWireframe");
            wfGo.transform.SetParent(transform, false);
            wireframe = wfGo.AddComponent<LineRenderer>();
            wireframe.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            wireframe.useWorldSpace = true;
            wireframe.loop = true;
            wireframe.positionCount = 4;
            wireframe.startWidth = wireframe.endWidth = 0.06f;
            wireframe.startColor = wireframe.endColor = new Color(1f, 0.82f, 0.25f, 0.95f);
        }
        var c = target.transform.position;
        float r = Mathf.Max(1f, target.sizeX) * 1.05f;
        wireframe.enabled = true;
        wireframe.SetPosition(0, c + new Vector3(-r, 0.08f, -r));
        wireframe.SetPosition(1, c + new Vector3(r, 0.08f, -r));
        wireframe.SetPosition(2, c + new Vector3(r, 0.08f, r));
        wireframe.SetPosition(3, c + new Vector3(-r, 0.08f, r));
    }

    void Update()
    {
        if (!IsVisible) return;
        if (target == null) { Hide(); return; }
        UpdateWireframe(true);
    }

    public void OnBuildingRemoved(Building b)
    {
        if (b != null && b == target) Hide();
    }

    void EnsureUI()
    {
        if (cardRt != null || Camera.main == null) return;
        var canvas = transform.Find("HUD Canvas")?.GetComponent<Canvas>();
        if (canvas == null) return;
        cardRt = UIKit.Anchored((RectTransform)canvas.transform, "stall-upgrade-card",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(380f, 156f));
        UIKit.Plate(cardRt, "plate", 380, 156, 0, 0, 0.85f).transform.SetAsFirstSibling();
        titleText = UIKit.Label(cardRt, "Stan", 23, UIKit.Accent, 14, 12, 352, TextAnchor.UpperLeft, true);
        infoText = UIKit.Label(cardRt, "Stok 0/2", 18, UIKit.Muted, 14, 51, 352);

        upgradeBtn = UIKit.ClickArea(cardRt, "btn-upgrade", 352, 44, 14, 94);
        UIKit.Rect(upgradeBtn.transform, "bg", 352, 44, 0, 0, UIKit.Accent, 16f);
        btnText = UIKit.Label(upgradeBtn.transform, "Upgrade", 18, UIKit.Ground, 0, 8, 352, TextAnchor.UpperCenter, true);
        upgradeBtn.onClick.AddListener(() =>
        {
            if (target == null) { Hide(); return; }
            if (target.TryUpgrade(CurrencyManager.Instance)) RefreshText();
        });
    }

    void RefreshText()
    {
        if (target == null || titleText == null) return;
        titleText.text = $"{target.itemName} (Lv {target.level})";
        infoText.text = $"Stok: {target.Stock}/{target.maxStack} · Bonus: ×{target.RewardMultiplier:0.00}";
        btnText.text = target.CanUpgrade ? $"Upgrade Lv {target.level + 1} ({target.UpgradeCost} Energi)" : "Level Maksimal";
        if (upgradeBtn != null) upgradeBtn.interactable = target.CanUpgrade;
    }
}
