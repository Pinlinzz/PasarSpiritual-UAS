using UnityEngine;

public enum LivingWorldKind
{
    Kitsune,
    Kodama,
    Frog,
    Tanuki
}

/// <summary>
/// Lightweight ambient movement &amp; click-dialogue behavior for land spirits and fauna
/// (Kitsune, Kodama, Frog, Tanuki) without interfering with Visitor or Building systems.
/// </summary>
public class LivingWorldCreature : MonoBehaviour
{
    public LivingWorldKind kind = LivingWorldKind.Kitsune;
    public float moveSpeed = 1.0f;
    public float wanderRadius = 7f;
    public float minIdleTime = 1.5f;
    public float maxIdleTime = 4.0f;
    public bool isHopper;

    Vector3 anchorPos;
    Vector3 targetPos;
    Vector3 hopStartPos;
    bool moving;
    float stateTimer;
    float hopDuration = 0.45f;
    float hopElapsed;
    float bobSeed;
    Transform visualRoot;
    Vector3 baseVisualScale = Vector3.one;
    Animator anim;

    static readonly string[] KitsuneLines =
    {
        "Ekor rubahku ikut menghangatkan malam di pasar ini.",
        "Lentera-lentera ini mengingatkan pada kuil di bukit sana.",
        "Teruslah merawat pasar ini, para roh menyukainya."
    };

    static readonly string[] KodamaLines =
    {
        "Klak-klak... pepohonan dan bambu di sini terasa damai.",
        "Semakin rindang pasarmu, semakin betah kami tinggal.",
        "Aku menjaga tunas kecil di sudut pasar."
    };

    static readonly string[] TanukiLines =
    {
        "Daun di kepalaku siap membawa keberuntungan hari ini!",
        "Hmm, aroma sesaji dan dupa di sini harum sekali."
    };

    static readonly string[] FrogLines =
    {
        "Krok! Air di pasar ini sejuk sekali.",
        "Krok-krok! Senang melompat di dekat kolam."
    };

    public void InitAnchor(Vector3 anchor)
    {
        anchorPos = anchor;
        anchorPos.y = GroundSampler.SampleY(anchorPos.x, anchorPos.z, anchorPos.y);
        transform.position = anchorPos;
    }

    void Awake()
    {
        bobSeed = Random.Range(0f, 6.28f);
        if (transform.childCount > 0)
        {
            visualRoot = transform.GetChild(0);
            baseVisualScale = visualRoot.localScale;
        }
        anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.applyRootMotion = false;
    }

    void Start()
    {
        if (anchorPos == Vector3.zero) anchorPos = transform.position;
        var p = transform.position;
        p.y = GroundSampler.SampleY(p.x, p.z, p.y);
        transform.position = p;
        stateTimer = Random.Range(0.5f, maxIdleTime);
    }

    void Update()
    {
        if (anim != null) anim.SetBool("Moving", moving);
        if (!moving)
        {
            stateTimer -= Time.deltaTime;
            ApplyIdleBob();
            if (stateTimer <= 0f) PickNextTarget();
            return;
        }

        if (isHopper) StepHop();
        else StepWalk();
    }

    void ApplyIdleBob()
    {
        if (visualRoot == null) return;
        float t = Time.time * 2.4f + bobSeed;
        float breath = Mathf.Sin(t);
        visualRoot.localPosition = new Vector3(0f, Mathf.Max(0f, breath) * 0.015f, 0f);
        float lookYaw = Mathf.Sin(Time.time * 1.1f + bobSeed) * 16f;
        visualRoot.localRotation = Quaternion.Euler(0f, lookYaw, 0f);
        float sy = 1f + breath * 0.04f;
        float sxz = 1f - breath * 0.025f;
        visualRoot.localScale = Vector3.Scale(baseVisualScale, new Vector3(sxz, sy, sxz));
    }

    void PickNextTarget()
    {
        var gm = GridManager.Instance;
        for (int attempt = 0; attempt < 10; attempt++)
        {
            Vector2 rnd = Random.insideUnitCircle * wanderRadius;
            Vector3 cand = anchorPos + new Vector3(rnd.x, 0f, rnd.y);

            if (gm != null)
            {
                var b = gm.ActiveWorldBounds();
                cand.x = Mathf.Clamp(cand.x, b.min.x + 0.6f, b.max.x - 0.6f);
                cand.z = Mathf.Clamp(cand.z, b.min.z + 0.6f, b.max.z - 0.6f);
                var cell = gm.ClosestCell(cand);
                if (gm.Blocked(cell.x, cell.y)) continue;
            }

            if (HasBlockingBuilding(cand)) continue;

            cand.y = GroundSampler.SampleY(cand.x, cand.z, transform.position.y);
            targetPos = cand;
            hopStartPos = transform.position;
            hopElapsed = 0f;
            moving = true;
            if (isHopper && anim != null && anim.runtimeAnimatorController != null)
                anim.SetTrigger("Hop");
            return;
        }

        stateTimer = Random.Range(minIdleTime, maxIdleTime);
    }

    void StepWalk()
    {
        Vector3 to = targetPos - transform.position;
        to.y = 0f;
        if (to.magnitude < 0.2f)
        {
            moving = false;
            stateTimer = Random.Range(minIdleTime, maxIdleTime);
            return;
        }

        Vector3 dir = to.normalized;
        Vector3 next = transform.position + dir * moveSpeed * Time.deltaTime;
        next.y = GroundSampler.SampleY(next.x, next.z, next.y);
        transform.position = next;

        Quaternion look = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, 7f * Time.deltaTime);

        if (visualRoot != null)
        {
            float freq = kind == LivingWorldKind.Tanuki ? 11f : 9.5f;
            float t = Time.time * freq + bobSeed;
            float hop = Mathf.Abs(Mathf.Sin(t));
            float sway = Mathf.Sin(t);
            visualRoot.localPosition = new Vector3(0f, hop * 0.070f, 0f);
            visualRoot.localRotation = Quaternion.Euler(8f + hop * 5f, sway * 6f, sway * 11f);
            float sy = 1f + (hop - 0.5f) * 0.14f;
            float sxz = 1f - (hop - 0.5f) * 0.08f;
            visualRoot.localScale = Vector3.Scale(baseVisualScale, new Vector3(sxz, sy, sxz));
        }
    }

    void StepHop()
    {
        hopElapsed += Time.deltaTime;
        float u = Mathf.Clamp01(hopElapsed / hopDuration);

        Vector3 flat = Vector3.Lerp(hopStartPos, targetPos, u);
        float arc = Mathf.Sin(u * Mathf.PI) * 0.24f;
        float groundY = GroundSampler.SampleY(flat.x, flat.z, flat.y);
        transform.position = new Vector3(flat.x, groundY + arc, flat.z);

        Vector3 dir = targetPos - hopStartPos;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir.normalized), 12f * Time.deltaTime);

        if (visualRoot != null)
        {
            float stretch = Mathf.Sin(u * Mathf.PI);
            float sy = Mathf.Lerp(0.82f, 1.24f, stretch);
            float sxz = Mathf.Lerp(1.12f, 0.88f, stretch);
            visualRoot.localScale = Vector3.Scale(baseVisualScale, new Vector3(sxz, sy, sxz));
            visualRoot.localRotation = Quaternion.Euler((0.5f - u) * -28f, 0f, 0f);
        }

        if (u >= 1f)
        {
            transform.position = new Vector3(targetPos.x, GroundSampler.SampleY(targetPos.x, targetPos.z, targetPos.y), targetPos.z);
            if (visualRoot != null)
            {
                visualRoot.localScale = baseVisualScale;
                visualRoot.localRotation = Quaternion.identity;
            }
            moving = false;
            stateTimer = Random.Range(minIdleTime, maxIdleTime);
        }
    }

    static bool HasBlockingBuilding(Vector3 pos)
    {
        var hits = Physics.OverlapSphere(pos + Vector3.up * 0.25f, 0.3f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hits.Length; i++)
        {
            var b = hits[i] != null ? hits[i].GetComponentInParent<Building>() : null;
            if (b != null && !BuildingPlacer.IsWalkablePathLabel(b.buildingId)) return true;
        }
        return false;
    }

    int lastInteractFrame = -1;

    void OnMouseDown() => Interact();

    public void Interact()
    {
        if (lastInteractFrame == Time.frameCount) return;
        lastInteractFrame = Time.frameCount;
        if (HudUI.Paused || HudUI.CatalogOpen || PasarBookUI.IsOpen) return;
        if (BuildingPlacer.Instance != null && (BuildingPlacer.Instance.Busy || BuildingPlacer.Instance.Cleaning)) return;
        if (SpiritSpeechBubbleUI.Instance == null) return;

        string[] lines = kind switch
        {
            LivingWorldKind.Kitsune => KitsuneLines,
            LivingWorldKind.Kodama => KodamaLines,
            LivingWorldKind.Tanuki => TanukiLines,
            _ => FrogLines
        };
        string line = lines[Random.Range(0, lines.Length)];
        SpiritSpeechBubbleUI.Instance.Show(transform, line);
        if (anim != null && anim.runtimeAnimatorController != null)
        {
            if (kind == LivingWorldKind.Kitsune || kind == LivingWorldKind.Kodama) anim.SetTrigger("Greeting");
            else if (kind == LivingWorldKind.Tanuki) anim.SetTrigger("Sniff");
            else anim.SetTrigger("Hop");
        }

        if ((kind == LivingWorldKind.Kitsune || kind == LivingWorldKind.Kodama) &&
            SpiritSpeechBubbleUI.Instance.TryGrantClickReward(CurrencyManager.Instance, Time.unscaledTime))
        {
            FloatingText.Show(transform.position + Vector3.up * 0.9f, "+2");
        }
        GameplayEvents.EmitSpiritInteracted(kind.ToString());
    }
}
