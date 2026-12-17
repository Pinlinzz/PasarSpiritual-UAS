using UnityEngine;

// Keep the flame facing the camera as the player rotates the pond.
public sealed class SpiritSpring : MonoBehaviour
{
    static Sprite flame;
    Transform marker;
    Vector3 origin;

    void Start()
    {
        if (!flame)
        {
            var texture = Resources.Load<Texture2D>("SpiritFlame");
            if (!texture) { enabled = false; return; }
            flame = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                Vector2.one * .5f, texture.width, 0, SpriteMeshType.FullRect);
        }
        var bounds = new Bounds(transform.position, Vector3.zero);
        foreach (var part in GetComponentsInChildren<Renderer>()) bounds.Encapsulate(part.bounds);
        origin = transform.InverseTransformPoint(bounds.center + Vector3.up * (bounds.extents.y + .48f));
        marker = new GameObject("Api Roh").transform;
        marker.SetParent(transform, false);
        marker.localScale = Vector3.one * .85f;
        marker.gameObject.AddComponent<SpriteRenderer>().sprite = flame;
    }

    void LateUpdate()
    {
        marker.localPosition = origin + Vector3.up * (.09f * Mathf.Sin(Time.time * 2.5f));
        var cam = Camera.main;
        if (cam) marker.rotation = cam.transform.rotation;
    }
}
