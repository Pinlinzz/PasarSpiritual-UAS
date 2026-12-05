using UnityEngine;

public enum BuildingCategory
{
    Esensial,
    Dekorasi,
    JalanLampu
}

public class Building : MonoBehaviour
{
    public string buildingId;
    public BuildingCategory category = BuildingCategory.Esensial;
    public int sizeX = 1;
    public int sizeY = 1;
    public int cost = 10;
    public bool placed;   // dibangun player → boleh dipindah / dijual

    [Header("Oboro Appeal & Path")]
    public int appealBonus;
    public int appealRadius = 3;
    public bool isWalkablePath;
    public bool allowOnPath;
}
