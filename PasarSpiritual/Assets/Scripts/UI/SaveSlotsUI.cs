using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

// Rebuild from disk on every visit, including after an overwrite.
public sealed class SaveSlotsUI
{
    readonly RectTransform root;
    readonly Func<int, bool> write;
    GameObject overlay;
    public bool Visible => overlay && overlay.activeSelf;

    public SaveSlotsUI(RectTransform root, Func<int, bool> write = null)
    {
        this.root = root;
        this.write = write;
    }

    public void Close()
    {
        if (!overlay) return;
        overlay.SetActive(false);
        UnityEngine.Object.Destroy(overlay);
    }

    public void Open(bool saving, string message = null, int confirm = 0)
    {
        Close();
        var shade = UIKit.Fullscreen(root, "Save slots", UIKit.Ground, .82f);
        shade.raycastTarget = true;
        overlay = shade.gameObject;
        var panel = UIKit.Anchored(shade.transform, "Slots", Vector2.one * .5f,
            Vector2.one * .5f, Vector2.zero, new Vector2(680, 526));
        UIKit.Frame(panel, 680, 526);
        UIKit.Label(panel, saving ? "Simpan Permainan" : "Muat Permainan", 40,
            UIKit.Accent, 40, 27, 600, TextAnchor.UpperLeft, true);
        var status = UIKit.Label(panel, "", 18, UIKit.Muted, 40, 90, 600);
        bool any = false;
        for (int i = 1; i <= SaveManager.MaxSlots; i++)
        {
            int slot = i;
            bool valid = SaveManager.TryLoadSlot(slot, out var data);
            any |= valid;
            bool exists = File.Exists(SaveManager.GetSlotPath(slot));
            bool selected = confirm == slot;
            var row = UIKit.ClickArea(panel, (saving ? "save-slot-" : "load-slot-") + slot,
                600, 86, 40, 136 + 98 * (slot - 1));
            row.interactable = saving || valid;
            UIKit.Rect(row.transform, "bg", 600, 86, 0, 0, selected ? UIKit.Accent : UIKit.Raised, 10);
            var ink = selected ? UIKit.Ground : UIKit.Text;
            UIKit.Label(row.transform, "0" + slot, 32, selected ? ink : UIKit.Accent, 16, 19, 64, TextAnchor.UpperCenter, true);
            string title = valid ? $"Level {data.marketLevel}   ·   {data.energy} energi   ·   {data.buildings.Count} bangunan"
                : exists ? "Data tidak dapat dibaca" : "Slot kosong";
            UIKit.Label(row.transform, title, 18, ink, 94, 16, 390, TextAnchor.UpperLeft, true);
            UIKit.Label(row.transform, valid ? data.savedAt ?? "" : saving ? "Pilih untuk menyimpan" : "Tidak tersedia",
                16, selected ? ink : UIKit.Faint, 94, 48, 390);
            string action = selected ? saving ? "Timpa" : "Muat" : saving ? "Simpan" : valid ? "Muat" : "";
            UIKit.Label(row.transform, action, 18, selected ? ink : UIKit.Accent, 468, 30, 108, TextAnchor.UpperRight, true);
            row.onClick.AddListener(() =>
            {
                if (saving)
                {
                    if (!selected && File.Exists(SaveManager.GetSlotPath(slot)))
                    {
                        Open(true, $"Timpa slot {slot}? Pilih Timpa untuk mengganti simpanan lama.", slot);
                        return;
                    }
                    bool ok = write(slot);
                    Open(true, ok ? $"Permainan tersimpan di slot {slot}." : "Gagal menyimpan. Coba lagi.");
                    return;
                }
                if (write != null && !selected)
                {
                    Open(false, "Progres yang belum disimpan akan hilang. Pilih Muat lagi.", slot);
                    return;
                }
                if (!SaveManager.HasValidSave(slot)) { Open(false, "Simpanan tidak dapat dibaca."); return; }
                SaveManager.ActiveSlot = slot;
                SaveManager.PendingLoad = true;
                GameFlow.Play();
            });
        }
        status.text = message ?? (saving ? "Pilih slot untuk menyimpan pasar ini." : any ? "Pilih pasar yang ingin dilanjutkan." : "Belum ada simpanan. Mulai permainan baru dari menu utama.");
        var close = UIKit.ClickArea(panel, "slots-close", 180, 52, 250, 447);
        UIKit.Rect(close.transform, "bg", 180, 52, 0, 0, UIKit.Accent, 8);
        UIKit.Label(close.transform, confirm > 0 ? "Batal" : "Kembali", 20, UIKit.Ground, 0, 12, 180, TextAnchor.UpperCenter, true);
        close.onClick.AddListener(Close);
    }
}
