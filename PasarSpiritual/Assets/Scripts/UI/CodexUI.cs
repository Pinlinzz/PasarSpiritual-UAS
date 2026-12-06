using UnityEngine;
using UnityEngine.UI;

// Modal Codex Panduan Pasar sesuai desain Figma "06 Codex Panduan Pasar"
public static class CodexUI
{
    static GameObject modalRoot;
    static Text bodyText;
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

        var scrim = UIKit.Fullscreen(modalRoot.transform, "codex-scrim", Color.black, 0.78f);
        scrim.raycastTarget = true;
        var bgBtn = scrim.gameObject.AddComponent<Button>();
        bgBtn.onClick.AddListener(() => modalRoot.SetActive(false));

        var panel = UIKit.Anchored(modalRoot.transform, "panel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(880f, 540f));
        UIKit.Rect(panel, "bg", 880, 540, 0, 0, UIKit.Surface, 20f).raycastTarget = true;
        UIKit.Label(panel, "Codex — Panduan Pasar Spiritual", 24, UIKit.Text, 36, 28, 600, TextAnchor.UpperLeft, true);

        var close = UIKit.ClickArea(panel, "btn-close", 96, 36, 748, 28);
        UIKit.Rect(close.transform, "bg", 96, 36, 0, 0, UIKit.Raised, 10f);
        UIKit.Label(close.transform, "Tutup", 13, UIKit.Text, 0, 9, 96, TextAnchor.UpperCenter, true);
        close.onClick.AddListener(() => modalRoot.SetActive(false));

        for (int i = 0; i < Tabs.Length; i++)
        {
            int idx = i;
            var tab = UIKit.ClickArea(panel, "ctab-" + i, 160, 36, 36 + i * 172, 88);
            UIKit.Rect(tab.transform, "bg", 160, 36, 0, 0, UIKit.Raised, 10f);
            UIKit.Label(tab.transform, Tabs[i], 13, UIKit.Accent, 0, 9, 160, TextAnchor.UpperCenter, true);
            tab.onClick.AddListener(() => { activeTab = idx; Refresh(); });
        }

        bodyText = UIKit.Label(panel, Bodies[0], 15, UIKit.Text, 36, 152, 808);
        modalRoot.SetActive(false);
    }

    static void Refresh()
    {
        if (bodyText != null) bodyText.text = Bodies[Mathf.Clamp(activeTab, 0, Bodies.Length - 1)];
    }
}
