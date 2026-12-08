using UnityEngine;

/// <summary>
/// Gentle bounded swimming behavior for Koi fish inside a host Kolam Air or Water Canal.
/// Despawns cleanly if the host water building is removed/sold.
/// </summary>
public class KoiSwimBehavior : MonoBehaviour
{
    public Building hostWater;
    public Vector3 centerPos;
    public float swimRadius = 0.68f;
    public float swimSpeed = 0.45f;
    public float waterSurfaceY = 0.03f;

    float angle;
    float angularSign = 1f;
    float phaseOffset;
    Transform visualRoot;
    Animator anim;

    public void BindToWater(Building waterBuilding, float radius, float surfaceY)
    {
        hostWater = waterBuilding;
        centerPos = waterBuilding != null ? waterBuilding.transform.position : transform.position;
        swimRadius = Mathf.Max(0.25f, radius);
        waterSurfaceY = surfaceY;
        angle = Random.Range(0f, Mathf.PI * 2f);
        angularSign = Random.value < 0.5f ? 1f : -1f;
        phaseOffset = Random.Range(0f, 6.28f);
        UpdatePosition(0f);
    }

    void Awake()
    {
        if (transform.childCount > 0) visualRoot = transform.GetChild(0);
        anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.applyRootMotion = false;
    }

    void Update()
    {
        if (hostWater == null)
        {
            Destroy(gameObject);
            return;
        }
        centerPos = hostWater.transform.position;
        UpdatePosition(Time.deltaTime);
    }

    public Vector3 ComputeOrbitalPosition(float tAngle)
    {
        float r = swimRadius * (0.65f + 0.28f * Mathf.Sin(tAngle * 2f + phaseOffset));
        float x = centerPos.x + Mathf.Cos(tAngle) * r;
        float z = centerPos.z + Mathf.Sin(tAngle) * r;
        return new Vector3(x, centerPos.y + waterSurfaceY, z);
    }

    void UpdatePosition(float dt)
    {
        float angularSpeed = (swimSpeed / Mathf.Max(0.3f, swimRadius)) * angularSign;
        angle += angularSpeed * dt;

        Vector3 prev = transform.position;
        Vector3 next = ComputeOrbitalPosition(angle);
        transform.position = next;

        Vector3 dir = next - prev;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.000001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir.normalized), 8f * Mathf.Max(dt, 0.02f));

        if (visualRoot != null)
        {
            float t = Time.time * 9f + phaseOffset;
            float wiggle = Mathf.Sin(t) * 10f;
            float roll = Mathf.Cos(t * 0.5f) * 4f;
            visualRoot.localPosition = new Vector3(0f, Mathf.Sin(t * 0.6f) * 0.010f, 0f);
            visualRoot.localRotation = Quaternion.Euler(0f, wiggle, roll);
        }
    }
}
