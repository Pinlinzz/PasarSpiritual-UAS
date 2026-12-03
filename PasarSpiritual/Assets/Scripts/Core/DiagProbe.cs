using UnityEngine;

// Diagnostik build: F1 = dump state ke Player.log (buat nelusuri input yang mati).
// Aman ditinggal di build rilis: cuma nulis log saat F1 ditekan.
public class DiagProbe : MonoBehaviour
{
    void Update()
    {
        // log tiap tombol ditekan: bukti keyboard nyampe ke Unity atau tidak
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
}
