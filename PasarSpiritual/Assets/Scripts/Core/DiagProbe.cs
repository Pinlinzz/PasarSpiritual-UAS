using UnityEngine;

// Diagnostik editor-only: F1 = dump state ke console. Tidak aktif di build rilis.
public class DiagProbe : MonoBehaviour
{
#if UNITY_EDITOR
    void Update()
    {
        if (Input.anyKeyDown)
            Debug.Log("[Diag] key inputString='" + Input.inputString + "'"
                + " W=" + Input.GetKey(KeyCode.W) + " A=" + Input.GetKey(KeyCode.A)
                + " S=" + Input.GetKey(KeyCode.S) + " D=" + Input.GetKey(KeyCode.D)
                + " Q=" + Input.GetKey(KeyCode.Q) + " E=" + Input.GetKey(KeyCode.E)
                + " Esc=" + Input.GetKey(KeyCode.Escape)
                + " LMB=" + Input.GetMouseButton(0) + " MMB=" + Input.GetMouseButton(2)
                + " ts=" + Time.timeScale + " focused=" + Application.isFocused);

        if (!Input.GetKeyDown(KeyCode.F1)) return;
        var cam = Camera.main;
        Debug.Log("[Diag] ts=" + Time.timeScale
            + " focused=" + Application.isFocused
            + " screen=" + Screen.width + "x" + Screen.height
            + " mouse=" + Input.mousePosition
            + " cam=" + (cam != null ? cam.name : "NULL")
            + " placer=" + (BuildingPlacer.Instance != null ? "ok" : "NULL")
            + " busy=" + (BuildingPlacer.Instance != null && BuildingPlacer.Instance.Busy)
            + " cleaning=" + (BuildingPlacer.Instance != null && BuildingPlacer.Instance.Cleaning)
            + " cursor=" + Cursor.lockState);
    }

    void OnApplicationFocus(bool has)
    {
        Debug.Log("[Diag] focus=" + has + " ts=" + Time.timeScale);
    }
#endif
}
