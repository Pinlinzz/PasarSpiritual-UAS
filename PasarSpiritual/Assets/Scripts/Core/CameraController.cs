using UnityEngine;

// Orbit kamera ala Oboro no Ichi. Input dibaca mentah (tanpa named axis)
// supaya tidak bergantung konfigurasi Input Manager.
public class CameraController : MonoBehaviour
{
    [Header("Pose awal")]
    public float startYaw = 45f;
    public float startPitch = 35f;
    public float startDistance = 34f;

    [Header("Batas")]
    public float minDistance = 10f;
    public float maxDistance = 60f;
    public float minPitch = 15f;
    public float maxPitch = 75f;
    public float panLimit = 22f;

    [Header("Kecepatan")]
    public float orbitSpeed = 90f;
    public float pitchSpeed = 45f;
    public float zoomSpeed = 14f;
    public float panSpeed = 18f;
    public float smoothing = 12f;

    float yaw, pitch, dist;
    float targetYaw, targetPitch, targetDist;
    Vector3 focus, targetFocus;
    Vector3 lastMouse;

    void Start()
    {
        yaw = targetYaw = startYaw;
        pitch = targetPitch = startPitch;
        dist = targetDist = startDistance;
        focus = targetFocus = Vector3.zero;
        lastMouse = Input.mousePosition;
        Apply();
    }

    void Update()
    {
        // sengaja TIDAK gate Time.timeScale: kamera harus tetap bisa diputar saat jeda
        float s = SettingsUI.Sens;

        // zoom (scroll wheel mentah) — jangan zoom kamera saat katalog Bangun terbuka
        float scroll = Input.mouseScrollDelta.y;
        if (!HudUI.CatalogOpen && Mathf.Abs(scroll) > 0.01f)
            targetDist = Mathf.Clamp(targetDist - scroll * zoomSpeed * 0.1f * s, minDistance, maxDistance);

        // orbit: tahan tombol tengah + gerak mouse (atau Q/E)
        if (Input.GetMouseButton(2))
        {
            var delta = Input.mousePosition - lastMouse;
            targetYaw += delta.x * 0.35f;
            targetPitch = Mathf.Clamp(targetPitch - delta.y * 0.25f, minPitch, maxPitch);
        }
        lastMouse = Input.mousePosition;

        if (Input.GetKey(KeyCode.Q)) targetYaw -= orbitSpeed * Time.deltaTime * s;
        if (Input.GetKey(KeyCode.E)) targetYaw += orbitSpeed * Time.deltaTime * s;
        if (Input.GetKey(KeyCode.R)) targetPitch = Mathf.Clamp(targetPitch - pitchSpeed * Time.deltaTime * s, minPitch, maxPitch);
        if (Input.GetKey(KeyCode.F)) targetPitch = Mathf.Clamp(targetPitch + pitchSpeed * Time.deltaTime * s, minPitch, maxPitch);

        // geser fokus: WASD / panah, atau tahan tombol tengah
        float h = 0f, v = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) h -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) h += 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v -= 1f;

        if (h != 0f || v != 0f)
        {
            var flat = Quaternion.Euler(0f, targetYaw, 0f);
            targetFocus += (flat * Vector3.right * h + flat * Vector3.forward * v) * panSpeed * Time.deltaTime * s;
        }
        targetFocus.x = Mathf.Clamp(targetFocus.x, -panLimit, panLimit);
        targetFocus.z = Mathf.Clamp(targetFocus.z, -panLimit, panLimit);

        if (Input.GetKeyDown(KeyCode.Home))
        {
            targetYaw = startYaw; targetPitch = startPitch; targetDist = startDistance; targetFocus = Vector3.zero;
        }

        float k = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
        yaw = Mathf.Lerp(yaw, targetYaw, k);
        pitch = Mathf.Lerp(pitch, targetPitch, k);
        dist = Mathf.Lerp(dist, targetDist, k);
        focus = Vector3.Lerp(focus, targetFocus, k);
        Apply();
    }

    void Apply()
    {
        var rot = Quaternion.Euler(pitch, yaw, 0f);
        transform.rotation = rot;
        transform.position = focus - rot * Vector3.forward * dist;
    }
}
