using UnityEngine;
using UnityEngine.UI;

// Modal Codex Panduan Pasar sesuai desain Figma "06 Codex Panduan Pasar"
public static class CodexUI
{
    static GameObject modalRoot;
    static readonly Text[] entries = new Text[4];
    static readonly Image[] tabs = new Image[3];
    static readonly Text[] labels = new Text[3];
    static int activeTab;

    static readonly string[] Tabs = { "Bangunan", "Roh Nusantara", "Tips" };
    static readonly string[] Bodies =
    {
        "• Stand Sesaji & Warung Dupa: Menghasilkan item spiritual untuk dijual.\n" +
        "• Pendopo, Gazebo, & Menara Kentongan: Menambah Appeal & bonus energi di sekitarnya.\n" +
        "• Path Batu: Mempercepat langkah roh sebesar +35%.\n" +
        "• Rumah Joglo & Kolam Air: Tempat singgah nyaman bagi roh yang berkunjung.",

        "• Roh Leluhur: Menyukai Sesaji Bunga & Dupa. Memberi energi spiritual stabil.\n" +
        "• Roh Pedagang: Menyukai Kain Batik & Dupa. Membayar lebih tinggi di stan level 2–3.\n" +
        "• Klik roh yang sedang berjalan untuk melihat dialog & mendapat +2 Energi bonus!",

        "• Gunakan tombol 'Pasar Tutup' jika ingin menata ulang stan tanpa penalti reputasi.\n" +
        "• Klik stan yang sudah terpasang untuk membuka Kartu Upgrade (Lv 1 → Lv 3).\n" +
        "• Lampu Jalan & Lampion bisa dipasang langsung di atas Path Batu.\n" +
        "• Klik 'Perluas (40)' untuk mendorong kabut pembatas dan membuka lahan baru."
    };

    public static void Toggle(RectTransform canvasRt)
    {
        if (modalRoot == null) Build(canvasRt);
        modalRoot.SetActive(!modalRoot.activeSelf);
    }

    static void Build(RectTransform root)
    {
        modalRoot = new GameObject("codex-modal", typeof(RectTransform));
        modalRoot.transform.SetParent(root, false);
        UIKit.Stretch((RectTransform)modalRoot.transform);

        var scrim = UIKit.Fullscreen(modalRoot.transform, "codex-scrim", UIKit.Ground, 0.78f);
        scrim.raycastTarget = true;
        var bgBtn = scrim.gameObject.AddComponent<Button>();
        bgBtn.onClick.AddListener(() => modalRoot.SetActive(false));

        var panel = UIKit.Anchored(modalRoot.transform, "panel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(880f, 540f));
        UIKit.Frame(panel, 880, 540);
        UIKit.Label(panel, "Panduan Pasar", 38, UIKit.Accent, 36, 28, 600, TextAnchor.UpperLeft, true);

        var close = UIKit.ClickArea(panel, "btn-close", 96, 36, 748, 28);
        UIKit.Rect(close.transform, "bg", 96, 36, 0, 0, UIKit.Raised, 10f);
        UIKit.Label(close.transform, "Tutup", 13, UIKit.Text, 0, 9, 96, TextAnchor.UpperCenter, true);
        close.onClick.AddListener(() => modalRoot.SetActive(false));

        for (int i = 0; i < Tabs.Length; i++)
        {
            int idx = i;
            var tab = UIKit.ClickArea(panel, "ctab-" + i, 160, 36, 36 + i * 172, 98);
            tabs[i] = UIKit.Rect(tab.transform, "bg", 160, 36, 0, 0, UIKit.Raised, 10f);
            labels[i] = UIKit.Label(tab.transform, Tabs[i], 16, UIKit.Accent, 0, 9, 160, TextAnchor.UpperCenter, true);
            tab.onClick.AddListener(() => { activeTab = idx; Refresh(); });
        }

        for (int i = 0; i < entries.Length; i++)
        {
            var row = UIKit.Node(panel, "Entry", 808, 84, 36, 164 + i * 88);
            UIKit.Label(row, (i + 1).ToString("00"), 26, UIKit.Accent, 0, 0, 54, TextAnchor.UpperLeft, true);
            var line = entries[i] = UIKit.Label(row, "", 19, UIKit.Text, 64, 6, 730);
            line.horizontalOverflow = HorizontalWrapMode.Wrap;
            line.rectTransform.sizeDelta = new Vector2(730, 66);
            UIKit.Rect(row, "Rule", 808, 1, 0, 73, UIKit.Rule);
        }
        Refresh();
        modalRoot.SetActive(false);
    }

    static void Refresh()
    {
        var lines = Bodies[activeTab].Split('\n');
        for (int i = 0; i < entries.Length; i++)
        {
            entries[i].transform.parent.gameObject.SetActive(i < lines.Length);
            if (i < lines.Length) entries[i].text = lines[i].TrimStart('•', ' ');
        }
        for (int i = 0; i < tabs.Length; i++)
        {
            tabs[i].color = i == activeTab ? UIKit.Accent : UIKit.Raised;
            labels[i].color = i == activeTab ? UIKit.Ground : UIKit.Text;
        }
    }

    public static bool CloseIfOpen()
    {
        if (!(modalRoot && modalRoot.activeSelf)) return false;
        modalRoot.SetActive(false);
        return true;
    }
}
