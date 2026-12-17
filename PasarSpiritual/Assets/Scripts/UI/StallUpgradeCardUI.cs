using UnityEngine;
using UnityEngine.UI;

// Kartu inspector ala Oboro no Ichi untuk melihat stok & upgrade stan (Lv 1..3)
public class StallUpgradeCardUI : MonoBehaviour
{
    public static StallUpgradeCardUI Instance { get; private set; }

    public bool IsVisible { get; private set; }
    ProductionBuilding target;
    RectTransform mountParent;
    RectTransform cardRt;
    Text titleText, infoText, btnText, repairText;
    Button upgradeBtn, repairBtn;
    LineRenderer wireframe;

    void Awake()
    {
        Instance = this;
    }

    public void Mount(RectTransform parent)
    {
        mountParent = parent;
        if (cardRt != null && parent != null && cardRt.parent != parent)
            cardRt.SetParent(parent, false);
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
        if (Input.GetKeyDown(KeyCode.M) && BuildingPlacer.Instance != null)
        {
            var stallToMove = target;
            Hide();
            BuildingPlacer.Instance.BeginMove(stallToMove);
        }
    }

    public void OnBuildingRemoved(Building b)
    {
        if (b != null && b == target) Hide();
    }

    void EnsureUI()
    {
        if (cardRt != null) return;
        var parent = mountParent;
        if (parent == null)
        {
            var hudGo = GameObject.Find("HUD Canvas");
            if (hudGo != null) parent = hudGo.GetComponent<RectTransform>();
        }
        if (parent == null)
        {
            var canvas = FindFirstObjectByType<Canvas>();
            if (canvas != null) parent = (RectTransform)canvas.transform;
        }
        if (parent == null) return;
        cardRt = UIKit.Anchored(parent, "stall-upgrade-card",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(360f, 146f));
        UIKit.Plate(cardRt, "plate", 360, 146, 0, 0, 0.85f).transform.SetAsFirstSibling();
        titleText = UIKit.Label(cardRt, "Stan", 16, UIKit.Text, 14, 12, 332, TextAnchor.UpperLeft, true);
        infoText = UIKit.Label(cardRt, "Stok 0/2", 13, UIKit.Muted, 14, 38, 332);

        upgradeBtn = UIKit.ClickArea(cardRt, "btn-upgrade", 164, 34, 14, 92);
        UIKit.Rect(upgradeBtn.transform, "bg", 164, 34, 0, 0, UIKit.Accent, 16f);
        btnText = UIKit.Label(upgradeBtn.transform, "Upgrade", 11, UIKit.Ground, 0, 9, 164, TextAnchor.UpperCenter, true);
        upgradeBtn.onClick.AddListener(() =>
        {
            if (target == null) { Hide(); return; }
            if (target.TryUpgrade(CurrencyManager.Instance)) RefreshText();
        });

        repairBtn = UIKit.ClickArea(cardRt, "btn-repair", 92, 34, 184, 92);
        UIKit.Rect(repairBtn.transform, "bg", 92, 34, 0, 0, UIKit.Raised, 16f);
        repairText = UIKit.Label(repairBtn.transform, "Perbaiki", 11, UIKit.Accent, 0, 9, 92, TextAnchor.UpperCenter, true);
        repairBtn.onClick.AddListener(() =>
        {
            if (target == null) { Hide(); return; }
            if (target.TryRepair(CurrencyManager.Instance)) RefreshText();
        });

        var moveBtn = UIKit.ClickArea(cardRt, "btn-move", 66, 34, 282, 92);
        UIKit.Rect(moveBtn.transform, "bg", 66, 34, 0, 0, UIKit.Raised, 16f);
        UIKit.Label(moveBtn.transform, "Pindah", 11, UIKit.Text, 0, 9, 66, TextAnchor.UpperCenter, true);
        moveBtn.onClick.AddListener(() =>
        {
            if (target == null || BuildingPlacer.Instance == null) { Hide(); return; }
            var stallToMove = target;
            Hide();
            BuildingPlacer.Instance.BeginMove(stallToMove);
        });
    }

    void RefreshText()
    {
        if (target == null || titleText == null) return;
        titleText.text = $"{target.itemName} (Lv {target.level}) · HP {target.hp}/{Building.MaxHp}";
        infoText.text = $"Stok: {target.Stock}/{target.maxStack} · Bonus: ×{target.RewardMultiplier:0.00}";
        btnText.text = target.CanUpgrade ? $"Upgrade Lv {target.level + 1} ({target.UpgradeCost}E)" : "Level Maks";
        if (upgradeBtn != null) upgradeBtn.interactable = target.CanUpgrade;
        if (repairBtn != null)
        {
            repairBtn.gameObject.SetActive(target.IsDamaged);
            if (target.IsDamaged)
            {
                target.GetRepairCost(out int w, out int s);
                repairText.text = $"Baiki {w}K·{s}B";
            }
        }
    }
}
