using UnityEngine;

/// <summary>
/// Samples walkable ground height (terrain &amp; bridges) via downward raycast,
/// falling back cleanly when no ground collider exists (e.g. EditMode tests).
/// </summary>
public static class GroundSampler
{
    private static readonly RaycastHit[] Hits = new RaycastHit[16];

    public static float SampleY(float x, float z, float fallbackY = 0f)
    {
        int count = Physics.RaycastNonAlloc(
            new Vector3(x, 120f, z),
            Vector3.down,
            Hits,
            250f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore);

        float bestY = float.NegativeInfinity;
        for (int i = 0; i < count; i++)
        {
            var col = Hits[i].collider;
            if (col == null) continue;
            if (col.GetComponentInParent<Visitor>() != null) continue;
            if (col.GetComponentInParent<LockedAreaFog>() != null) continue;

            var b = col.GetComponentInParent<Building>();
            if (b != null && !BuildingPlacer.IsWalkablePathLabel(b.buildingId)) continue;

            if (Hits[i].point.y > bestY)
                bestY = Hits[i].point.y;
        }

        return float.IsNegativeInfinity(bestY) ? fallbackY : bestY;
    }
}
