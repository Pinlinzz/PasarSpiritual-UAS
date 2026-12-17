using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MemoryFragmentEntry
{
    public string id;
    public string title;
    public string hint;
    public string loreText;
    public bool discovered;
}

/// <summary>
/// Optional collectible lore fragments ("Fragmen Kenangan") for Task 5J.
/// Unlocked passively by gameplay/story milestones without blocking core progression.
/// </summary>
public class MemoryFragmentManager : MonoBehaviour
{
    public static MemoryFragmentManager Instance { get; private set; }

    readonly List<MemoryFragmentEntry> fragments = new List<MemoryFragmentEntry>();
    readonly HashSet<string> discoveredIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    bool subscribed;

    public event Action<string> OnMemoryDiscovered;

    public int DiscoveredCount => discoveredIds.Count;
    public int TotalCount => fragments.Count;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        EnsureInitialized();
    }

    void OnEnable() => Subscribe();
    void OnDisable() => Unsubscribe();

    public void EnsureInitialized()
    {
        if (fragments.Count > 0) return;
        fragments.Add(new MemoryFragmentEntry
        {
            id = "mem_01_first_lantern",
            title = "Cahaya Lentera Pertama",
            hint = "Bangun Stand Sesaji pertama di pasar.",
            loreText = "Di bawah lentera pertama inilah dua sahabat—seorang perajin manusia dan seekor Kitsune—mengikat janji agar lembah ini selalu punya tempat berteduh."
        });
        fragments.Add(new MemoryFragmentEntry
        {
            id = "mem_02_kitsune_vow",
            title = "Bisikan Penjaga Lentera",
            hint = "Sapa Kitsune atau Kodama yang melintas di pasar.",
            loreText = "Kitsune menyimpan abu lentera lama di dalam selendang emasnya selama ratusan tahun, menunggu seseorang yang masih mau mendengar cerita para roh."
        });
        fragments.Add(new MemoryFragmentEntry
        {
            id = "mem_03_incense_road",
            title = "Jejak Aroma Dupa",
            hint = "Dirikan Warung Dupa untuk para Roh Pedagang.",
            loreText = "Asap dupa Nusantara dipercaya menjadi penanda arah bagi roh pengelana yang tersesat di kabut perbatasan."
        });
        fragments.Add(new MemoryFragmentEntry
        {
            id = "mem_04_pond_reflection",
            title = "Pantulan Kolam Suci",
            hint = "Bangun Kolam Air di Pasarmu.",
            loreText = "Konon, ikan Koi Emas hanya muncul di kolam yang airnya tenang—pertanda bahwa manusia dan spirit di sekitarnya hidup rukun."
        });
        fragments.Add(new MemoryFragmentEntry
        {
            id = "mem_05_eternal_market",
            title = "Jembatan Dua Dunia",
            hint = "Capai target Energi Spiritual pertama.",
            loreText = "Ketika lentera kembali terang, Pasar Spiritual tidak lagi sekadar pasar malam—ia menjadi rumah bersama bagi kenangan yang tak pernah padam."
        });
        Subscribe();
    }

    void Subscribe()
    {
        if (subscribed) return;
        subscribed = true;
        GameplayEvents.OnBuildingPlaced += HandleBuildingPlaced;
        GameplayEvents.OnSpiritInteracted += HandleSpiritInteracted;
        GameplayEvents.OnEnergyMilestoneReached += HandleEnergyMilestone;
    }

    void Unsubscribe()
    {
        if (!subscribed) return;
        subscribed = false;
        GameplayEvents.OnBuildingPlaced -= HandleBuildingPlaced;
        GameplayEvents.OnSpiritInteracted -= HandleSpiritInteracted;
        GameplayEvents.OnEnergyMilestoneReached -= HandleEnergyMilestone;
    }

    void HandleBuildingPlaced(string id, string kind, bool isProd, string item)
    {
        if (string.Equals(id, "Stand Sesaji", StringComparison.OrdinalIgnoreCase)) Discover("mem_01_first_lantern");
        else if (string.Equals(id, "Warung Dupa", StringComparison.OrdinalIgnoreCase)) Discover("mem_03_incense_road");
        else if (string.Equals(id, "Kolam Air", StringComparison.OrdinalIgnoreCase)) Discover("mem_04_pond_reflection");
    }

    void HandleSpiritInteracted(string spiritKind)
    {
        if (string.Equals(spiritKind, "Kitsune", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(spiritKind, "Kodama", StringComparison.OrdinalIgnoreCase))
            Discover("mem_02_kitsune_vow");
    }

    void HandleEnergyMilestone(int milestone, int cur, int target) => Discover("mem_05_eternal_market");

    public bool Discover(string id)
    {
        EnsureInitialized();
        if (string.IsNullOrEmpty(id) || discoveredIds.Contains(id)) return false;
        foreach (var f in fragments)
        {
            if (f.id == id)
            {
                f.discovered = true;
                discoveredIds.Add(id);
                OnMemoryDiscovered?.Invoke(id);
                return true;
            }
        }
        return false;
    }

    public bool IsDiscovered(string id) => !string.IsNullOrEmpty(id) && discoveredIds.Contains(id);
    public List<MemoryFragmentEntry> GetAll() { EnsureInitialized(); return fragments; }

    public List<string> ExportDiscoveredIds() => new List<string>(discoveredIds);

    public void ImportDiscoveredIds(List<string> ids)
    {
        EnsureInitialized();
        discoveredIds.Clear();
        foreach (var f in fragments) f.discovered = false;
        if (ids == null) return;
        foreach (var id in ids) Discover(id);
    }
}
