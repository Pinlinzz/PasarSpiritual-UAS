using System.Collections.Generic;
using UnityEngine;

// Roh pengunjung: datang lewat gerbang, keliling 2–3 titik, beli, lalu pulang.
public class Visitor : MonoBehaviour
{
    public float speed = 1.5f;
    public float purchaseWait = 2.5f;
    public string desiredItem = "Kain Batik";

    enum Phase { Idle, Walk, Dwell, Buying, Leaving }

    Phase phase = Phase.Idle;
    Phase afterWalk = Phase.Idle;
    List<Vector3> path;
    int pathIndex;
    float timer;
    int stopsLeft, buys;
    ProductionBuilding target;
    Animator anim;
    int lastInteractFrame = -1;

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        if (GetComponentInChildren<Collider>() == null)
        {
            var col = gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.35f, 0f);
            col.size = new Vector3(0.6f, 0.75f, 0.6f);
            col.isTrigger = true;
        }
    }

    void Start()
    {
        var p = transform.position;
        p.y = GroundSampler.SampleY(p.x, p.z, p.y);
        transform.position = p;
        stopsLeft = Random.Range(2, 4);
        buys = Random.value < 0.3f ? 0 : 2; // 30% cuma jalan-jalan
        timer = Random.Range(0.2f, 1f);
    }

    void Update()
    {
        switch (phase)
        {
            case Phase.Idle:
                timer -= Time.deltaTime;
                if (timer <= 0f) Decide();
                break;

            case Phase.Walk:
                FollowPath();
                break;

            case Phase.Dwell:
                timer -= Time.deltaTime;
                if (timer <= 0f) { phase = Phase.Idle; timer = Random.Range(0.3f, 0.9f); }
                break;

            case Phase.Buying:
                timer -= Time.deltaTime;
                if (timer <= 0f) FinishPurchase();
                break;

            case Phase.Leaving:
                FollowPath();
                break;
        }

        if (anim != null) anim.SetBool("Moving", phase == Phase.Walk || phase == Phase.Leaving);
    }

    void Decide()
    {
        if (buys > 0 && HasStock())
        {
            GoBuy();
            return;
        }
        if (stopsLeft > 0)
        {
            stopsLeft--;
            GoWander();
            return;
        }
        GoLeave();
    }

    ProductionBuilding FindStall()
    {
        ProductionBuilding best = null;
        float bestD = float.MaxValue;
        foreach (var pb in FindObjectsOfType<ProductionBuilding>())
        {
            if (!pb.HasStock || pb.itemName != desiredItem) continue;
            float d = (pb.transform.position - transform.position).sqrMagnitude;
            if (d < bestD) { bestD = d; best = pb; }
        }
        return best;
    }

    bool HasStock() { return FindStall() != null; }

    void GoBuy()
    {
        target = FindStall();
        if (target == null)
        {
            MissedSale();
            return;
        }
        WalkTo(target.transform.position, Phase.Buying);
    }

    void GoWander()
    {
        var points = new List<Vector3>();
        foreach (var b in FindObjectsOfType<Building>()) points.Add(b.transform.position);
        foreach (var g in Gate.All) points.Add(g.transform.position);

        if (points.Count == 0) { GoLeave(); return; }

        var p = points[Random.Range(0, points.Count)];
        var offset = new Vector3(Random.Range(-1.2f, 1.2f), 0f, Random.Range(-1.2f, 1.2f));
        WalkTo(p + offset, Phase.Dwell);
        timer = 0f;
    }

    void GoLeave()
    {
        var gate = Gate.Nearest(transform.position);
        if (gate == null) { if (Application.isPlaying) Destroy(gameObject); return; }
        WalkTo(gate.transform.position, Phase.Leaving);
    }

    void WalkTo(Vector3 destination, Phase after)
    {
        afterWalk = after;
        path = GridPath.Find(transform.position, destination);
        pathIndex = 0;
        phase = Phase.Walk;
    }

    void FollowPath()
    {
        if (path == null || pathIndex >= path.Count)
        {
            Arrive();
            return;
        }

        var to = path[pathIndex] - transform.position;
        to.y = 0f;
        if (to.magnitude < 0.25f)
        {
            pathIndex++;
            return;
        }

        float rainMult = MarketEventManager.Instance != null && MarketEventManager.Instance.IsRainActive ? 0.85f : 1f;
        float moveSpeed = speed * BuildingEffects.GetVisitorSpeedMultiplier() * rainMult;
        if (GridManager.Instance != null)
        {
            var curCell = GridManager.Instance.ClosestCell(transform.position);
            if (GridManager.Instance.IsPath(curCell.x, curCell.y)) moveSpeed *= 1.35f;
        }
        transform.position += to.normalized * moveSpeed * Time.deltaTime;
        var pos = transform.position;
        pos.y = GroundSampler.SampleY(pos.x, pos.z, pos.y);
        transform.position = pos;
        var look = Quaternion.LookRotation(to.normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, 8f * Time.deltaTime);
    }

    void OnMouseDown() => Interact();

    public void Interact()
    {
        if (lastInteractFrame == Time.frameCount) return;
        lastInteractFrame = Time.frameCount;
        if (HudUI.Paused || HudUI.CatalogOpen || PasarBookUI.IsOpen) return;
        if (BuildingPlacer.Instance != null && (BuildingPlacer.Instance.Busy || BuildingPlacer.Instance.Cleaning)) return;
        if (SpiritSpeechBubbleUI.Instance == null) return;
        bool isLeluhur = desiredItem == "Sesaji Bunga";
        SpiritSpeechBubbleUI.Instance.Show(transform, SpiritSpeechBubbleUI.RandomLine(isLeluhur));
        if (SpiritSpeechBubbleUI.Instance.TryGrantClickReward(CurrencyManager.Instance, Time.unscaledTime))
            FloatingText.Show(transform.position + Vector3.up * 2.0f, "+2");
        GameplayEvents.EmitSpiritInteracted(isLeluhur ? "RohLeluhur" : "RohPedagang");
    }

    void Arrive()
    {
        path = null;
        if (afterWalk == Phase.Buying) { timer = purchaseWait; phase = Phase.Buying; }
        else if (afterWalk == Phase.Dwell) { timer = Random.Range(1f, 3f); phase = Phase.Dwell; }
        else if (afterWalk == Phase.Leaving) { Destroy(gameObject); }
        else { phase = Phase.Idle; timer = 0.2f; }
    }

    void FinishPurchase()
    {
        if (target != null && target.TryTakeItem())
        {
            int baseReward = Random.Range(target.rewardMin, target.rewardMax + 1);
            float upgradeMult = target.RewardMultiplier;
            float appealMult = 1f;
            if (MarketState.Instance != null && GridManager.Instance != null)
            {
                var cell = GridManager.Instance.CellOf(target);
                if (cell.x >= 0) appealMult = MarketState.Instance.RewardMultiplierForCell(cell);
            }
            float todReward = TimeOfDayController.Instance != null ? TimeOfDayController.Instance.GetRewardModifier() : 1f;
            float festReward = MarketEventManager.Instance != null && MarketEventManager.Instance.IsFestivalActive ? 1.25f : 1f;
            int reward = Mathf.Max(1, Mathf.RoundToInt(baseReward * upgradeMult * appealMult * todReward * festReward));
            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.Earn(reward);
                CurrencyManager.Instance.Served++;
            }
            GameplayEvents.EmitVisitorServed(target.itemName, target.itemType, reward, CurrencyManager.Instance != null ? CurrencyManager.Instance.Served : 1);
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(SfxId.Purchase);
            FloatingText.Show(target.transform.position + Vector3.up * 1.6f, "+" + reward);
            buys--;
        }
        else
        {
            MissedSale();
            return;
        }

        target = null;
        phase = Phase.Idle;
        timer = 0.3f;
    }

    public void MissedSale()
    {
        bool applyPenalty = MarketState.Instance == null || MarketState.Instance.ShouldApplyMissedSalePenalty();
        if (applyPenalty && CurrencyManager.Instance != null)
            CurrencyManager.Instance.AddReputation(-5);
        GoLeave();
    }
}
