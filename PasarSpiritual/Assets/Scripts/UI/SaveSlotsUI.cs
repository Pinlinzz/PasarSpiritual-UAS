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
        bool entering = !Visible;
        Close();
        var shade = UIKit.Fullscreen(root, "Save slots", UIKit.Ground, .82f);
        shade.raycastTarget = true;
        overlay = shade.gameObject;
        var panel = UIKit.Anchored(shade.transform, "Slots", Vector2.one * .5f,
            Vector2.one * .5f, Vector2.zero, new Vector2(680, 526));
        float scale = Mathf.Min(1f, root.rect.width / 730f);
        if (entering) TweenJuice.PlayUiPop(panel, .24f, scale);
        else panel.localScale = Vector3.one * scale;
        var inkBrown = UIKit.Hex("40291D");
        var rust = UIKit.Hex("903820");
        UIKit.Rect(panel, "Shadow", 692, 534, -6, 2, UIKit.Ground, 8, .55f);
        var paper = UIKit.Node(panel, "Buku", 680, 526, 0, 0).gameObject.AddComponent<RawImage>();
        paper.texture = Resources.Load<Texture2D>("Menu/Register");
        paper.raycastTarget = true;
        UIKit.Label(panel, saving ? "Simpan Permainan" : "Muat Permainan", 40,
            rust, 48, 26, 600, TextAnchor.UpperLeft, true);
        var status = UIKit.Label(panel, "", 18, inkBrown, 48, 86, 600);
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
            if (selected) UIKit.Rect(row.transform, "Selection", 600, 86, 0, 0, rust, 4);
            UIKit.Rect(row.transform, "Rule", 600, 2, 0, -6, rust, 0, .45f);
            var ink = selected ? UIKit.Text : inkBrown;
            UIKit.Label(row.transform, "0" + slot, 32, selected ? ink : rust, 16, 19, 64, TextAnchor.UpperCenter, true);
            string title = valid ? $"Level {data.marketLevel}   ·   {data.energy} koin   ·   {data.buildings.Count} bangunan"
                : exists ? "Data tidak dapat dibaca" : "Slot kosong";
            UIKit.Label(row.transform, title, 18, ink, 94, 16, 390, TextAnchor.UpperLeft, true);
            UIKit.Label(row.transform, valid ? $"{data.savedAt}   ·   Energi Spiritual {(data.hasPowerGrid ? Mathf.CeilToInt(data.reserve) : 100)}%" : saving ? "Pilih untuk menyimpan" : "Tidak tersedia",
                16, selected ? ink : UIKit.Hex("704E32"), 94, 48, 390);
            string action = selected ? saving ? "Timpa" : "Muat" : saving ? "Simpan" : valid ? "Muat" : "";
            if (action.Length > 0)
            {
                var stamp = UIKit.Node(row.transform, "Stamp", 110, 44, 476, 21);
                stamp.localRotation = Quaternion.Euler(0, 0, -3);
                var stampInk = selected ? ink : rust;
                UIKit.Rect(stamp, "Top", 110, 2, 0, 0, stampInk);
                UIKit.Rect(stamp, "Bottom", 110, 2, 0, 42, stampInk);
                UIKit.Rect(stamp, "Left", 2, 44, 0, 0, stampInk);
                UIKit.Rect(stamp, "Right", 2, 44, 108, 0, stampInk);
                UIKit.Label(stamp, action.ToUpperInvariant(), 17, stampInk, 0, 10, 110, TextAnchor.UpperCenter, true);
            }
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
                    AudioManager.Cue(ok ? SfxId.Save : SfxId.Warning);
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
        var ribbon = UIKit.Node(close.transform, "Pita", 250, 48, -35, 2).gameObject.AddComponent<RawImage>();
        ribbon.texture = Resources.Load<Texture2D>("Menu/Sash");
        ribbon.raycastTarget = false;
        UIKit.Label(close.transform, confirm > 0 ? "Batal" : "Kembali", 23, UIKit.Text, 0, 10, 180, TextAnchor.MiddleCenter, true);
        close.onClick.AddListener(Close);
    }
}
