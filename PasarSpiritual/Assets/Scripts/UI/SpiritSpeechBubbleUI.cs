using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum BubblePriority
{
    Ambient = 0,
    NpcChatter = 1,
    Click = 2,
    QuestOrEvent = 3
}

[Serializable]
public class NpcChatterPair
{
    public string speakerA;
    public string speakerB;
}

[Serializable]
public class DialoguePoolData
{
    public string[] ambient = new string[0];
    public NpcChatterPair[] npcChatter = new NpcChatterPair[0];
    public string[] questEvent = new string[0];
}

// Pool gelembung dialog (maks 4 serentak) dengan prioritas Quest/Event > Klik > NPC↔NPC (<2.2m) > Ambient
public class SpiritSpeechBubbleUI : MonoBehaviour
{
    public static SpiritSpeechBubbleUI Instance { get; private set; }

    public const int MaxPoolSize = 4;
    public const float RewardCooldown = 10f;
    public const float NpcChatterDistance = 2.2f;

    static readonly string[] LeluhurLines =
    {
        "Aroma sesaji ini mengingatkanku pada rumah...",
        "Tenang sekali melihat pasar malam yang hangat ini.",
        "Aku kira aku tersesat, tapi tempat ini terasa ramah."
    };

    static readonly string[] PedagangLines =
    {
        "Kain batik di pasar ini halus sekali tenunannya.",
        "Lentera-lentera ini membuat perjalanan jauh terasa ringan.",
        "Semoga pasar ini terus ramai dan sejahtera."
    };

    public class BubbleSlot
    {
        public RectTransform root;
        public Text label;
        public Transform target;
        public float hideAt;
        public float createdAt;
        public BubblePriority priority;
        public bool Active => root != null && root.gameObject.activeSelf;
    }

    readonly List<BubbleSlot> pool = new List<BubbleSlot>(MaxPoolSize);
    readonly Dictionary<Transform, float> npcChatterCooldowns = new Dictionary<Transform, float>();
    DialoguePoolData poolData;
    float lastRewardTime = -10f;
    float chatterScanTimer = 6f;

    public int ActiveBubbleCount
    {
        get
        {
            int c = 0;
            for (int i = 0; i < pool.Count; i++)
                if (pool[i].Active) c++;
            return c;
        }
    }

    void Awake()
    {
        Instance = this;
        LoadDialoguePool();
    }

    void LoadDialoguePool()
    {
        var asset = Resources.Load<TextAsset>("Data/dialogue_pool");
        if (asset != null && !string.IsNullOrEmpty(asset.text))
            poolData = JsonUtility.FromJson<DialoguePoolData>(asset.text);
        if (poolData == null)
            poolData = new DialoguePoolData();
    }

    public bool TryGrantClickReward(CurrencyManager cm, float now)
    {
        if (cm == null || now - lastRewardTime < RewardCooldown) return false;
        lastRewardTime = now;
        cm.Earn(2);
        return true;
    }

    public static string RandomLine(bool isLeluhur)
    {
        var arr = isLeluhur ? LeluhurLines : PedagangLines;
        return arr[UnityEngine.Random.Range(0, arr.Length)];
    }

    public static float ComputeZoomScale(float distance)
    {
        const float referenceDistance = 34f;
        return Mathf.Clamp(referenceDistance / Mathf.Max(8f, distance), 0.55f, 1.45f);
    }

    public bool Show(Transform spirit, string line, float duration = 3.5f, BubblePriority priority = BubblePriority.Click)
    {
        if (spirit == null || string.IsNullOrEmpty(line)) return false;
        EnsurePool();
        if (pool.Count == 0) return false;

        float now = Time.unscaledTime;
        // Refresh existing slot for same target if priority allows
        for (int i = 0; i < pool.Count; i++)
        {
            if (pool[i].Active && pool[i].target == spirit)
            {
                if (priority < pool[i].priority) return false;
                AssignSlot(pool[i], spirit, line, duration, priority, now);
                return true;
            }
        }

        // Find inactive slot
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].Active)
            {
                AssignSlot(pool[i], spirit, line, duration, priority, now);
                return true;
            }
        }

        // Pool full (4/4): evict lowest priority (tie-break oldest) if incoming priority >= lowest
        BubbleSlot victim = null;
        for (int i = 0; i < pool.Count; i++)
        {
            var s = pool[i];
            if (victim == null || s.priority < victim.priority || (s.priority == victim.priority && s.createdAt < victim.createdAt))
                victim = s;
        }
        if (victim == null || priority < victim.priority) return false;
        AssignSlot(victim, spirit, line, duration, priority, now);
        return true;
    }

    static void AssignSlot(BubbleSlot slot, Transform spirit, string line, float duration, BubblePriority priority, float now)
    {
        slot.target = spirit;
        slot.priority = priority;
        slot.createdAt = now;
        slot.hideAt = now + duration;
        slot.label.text = line;
        slot.root.gameObject.SetActive(true);
        TweenJuice.PlayUiPop(slot.root, 0.16f);
    }

    void Update()
    {
        float now = Time.unscaledTime;
        for (int i = 0; i < pool.Count; i++)
        {
            var slot = pool[i];
            if (!slot.Active) continue;
            if (slot.target == null || now >= slot.hideAt || Camera.main == null)
            {
                slot.root.gameObject.SetActive(false);
                slot.target = null;
                continue;
            }
            Vector3 worldAnchor = slot.target.position + Vector3.up * 2.1f;
            Vector3 sp = Camera.main.WorldToScreenPoint(worldAnchor);
            slot.root.position = new Vector3(
                Mathf.Clamp(sp.x, 140f, Screen.width - 140f),
                Mathf.Clamp(sp.y, 60f, Screen.height - 60f),
                0f);
            if (now - slot.createdAt >= 0.17f)
            {
                float dist = Vector3.Distance(Camera.main.transform.position, worldAnchor);
                slot.root.localScale = Vector3.one * ComputeZoomScale(dist);
            }
        }

        if (GameSession.Instance != null && !GameSession.Instance.Started) return;
        if (HudUI.Paused) return;
        chatterScanTimer -= Time.deltaTime;
        if (chatterScanTimer <= 0f)
        {
            chatterScanTimer = 7f;
            TryTriggerNpcChatter();
        }
    }

    void TryTriggerNpcChatter()
    {
        if (poolData == null) return;
        var visitors = FindObjectsByType<Visitor>(FindObjectsSortMode.None);
        float now = Time.unscaledTime;

        if (visitors.Length >= 2 && poolData.npcChatter != null && poolData.npcChatter.Length > 0)
        {
            for (int i = 0; i < visitors.Length; i++)
            {
                var a = visitors[i];
                if (a == null || IsOnChatterCooldown(a.transform, now)) continue;
                for (int j = i + 1; j < visitors.Length; j++)
                {
                    var b = visitors[j];
                    if (b == null || IsOnChatterCooldown(b.transform, now)) continue;
                    if (Vector3.Distance(a.transform.position, b.transform.position) < NpcChatterDistance)
                    {
                        var pair = poolData.npcChatter[UnityEngine.Random.Range(0, poolData.npcChatter.Length)];
                        Show(a.transform, pair.speakerA, 3.2f, BubblePriority.NpcChatter);
                        Show(b.transform, pair.speakerB, 3.4f, BubblePriority.NpcChatter);
                        npcChatterCooldowns[a.transform] = now + 18f;
                        npcChatterCooldowns[b.transform] = now + 18f;
                        return;
                    }
                }
            }
        }

        // Fallback ambient line on a random visitor if pool has room
        if (visitors.Length > 0 && ActiveBubbleCount < 2 && poolData.ambient != null && poolData.ambient.Length > 0)
        {
            var v = visitors[UnityEngine.Random.Range(0, visitors.Length)];
            if (v != null && !IsOnChatterCooldown(v.transform, now))
            {
                string line = poolData.ambient[UnityEngine.Random.Range(0, poolData.ambient.Length)];
                Show(v.transform, line, 3.0f, BubblePriority.Ambient);
                npcChatterCooldowns[v.transform] = now + 15f;
            }
        }
    }

    bool IsOnChatterCooldown(Transform tr, float now)
        => tr != null && npcChatterCooldowns.TryGetValue(tr, out float until) && now < until;

    void EnsurePool()
    {
        if (pool.Count >= MaxPoolSize) return;
        var hudGo = GameObject.Find("HUD Canvas");
        var canvas = hudGo != null ? hudGo.GetComponent<Canvas>() : FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        while (pool.Count < MaxPoolSize)
        {
            int idx = pool.Count;
            var rt = UIKit.Anchored((RectTransform)canvas.transform, "spirit-bubble-" + idx,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(260f, 54f));
            UIKit.Plate(rt, "plate", 260, 54, 0, 0, 0.85f).transform.SetAsFirstSibling();
            var lbl = UIKit.Label(rt, "", 12, UIKit.Text, 10, 8, 240, TextAnchor.MiddleCenter);
            lbl.horizontalOverflow = HorizontalWrapMode.Wrap;
            lbl.rectTransform.sizeDelta = new Vector2(240f, 38f);
            rt.gameObject.SetActive(false);
            pool.Add(new BubbleSlot { root = rt, label = lbl });
        }
    }
}
