using UnityEngine;
using UnityEngine.UI;

// Modal Codex Panduan Pasar sesuai desain Figma "06 Codex Panduan Pasar"
public static class CodexUI
{
    static GameObject modalRoot;
    static Text bodyText;
    static int activeTab;

    public class CodexEntry
    {
        public string id;
        public string title;
        public string category;
        public string description;
        public bool discovered = true;
    }

    public static readonly CodexEntry[] LivingWorldEntries =
    {
        new CodexEntry { id = "kitsune", title = "Kitsune", category = "Spirit NPC", description = "Roh rubah penjaga lentera yang gemar berjalan di sekitar pasar. Klik untuk mendengar bisikannya (+2 Energi)." },
        new CodexEntry { id = "kodama", title = "Kodama", category = "Spirit NPC", description = "Roh penjaga pepohonan & rumpun bambu. Hadir membawa keteduhan alami (+2 Energi saat disapa)." },
        new CodexEntry { id = "koi_orange_white", title = "Koi Merah-Putih", category = "Fauna Air", description = "Ikan koi pembawa harmoni yang berenang tenang di Kolam Air atau Kanal." },
        new CodexEntry { id = "koi_golden", title = "Koi Emas", category = "Fauna Air", description = "Ikan koi keemasan langka yang muncul menghiasi Kolam Air di pasarmu." },
        new CodexEntry { id = "frog", title = "Katak Roh", category = "Fauna Tepi Air", description = "Katak kecil yang melompat riang di sekitar kolam dan semak lembap." },
        new CodexEntry { id = "tanuki", title = "Tanuki", category = "Fauna Darat", description = "Makhluk rakun bertopi daun yang berkeliling mengamati keramaian pasar." }
    };

    public static readonly string[] Tabs = { "Bangunan", "Roh Nusantara", "Tips", "Latar Cerita" };
    static readonly string[] Bodies =
    {
        "• Stand Sesaji & Warung Dupa: Menghasilkan item spiritual untuk dijual.\n" +
        "• Pendopo, Gazebo, & Menara Kentongan: Menambah Appeal & bonus energi di sekitarnya.\n" +
        "• Path Batu & Jembatan: Mempercepat langkah roh sebesar +35%.\n" +
        "• Tab Nature (Bambu, Pohon, Semak): Menghadirkan suasana Lembah Suci di pasar.",

        "• Roh Leluhur & Pedagang: Pengunjung utama pasar (klik untuk +2 Energi).\n" +
        "• Kitsune: Roh rubah penjaga lentera (+2 Energi saat disapa).\n" +
        "• Kodama: Roh penjaga pepohonan & bambu (+2 Energi saat disapa).\n" +
        "• Koi Merah-Putih & Koi Emas: Berenang di Kolam Air & Water Canal.\n" +
        "• Katak Roh & Tanuki: Fauna ambient penghuni tepi air dan daratan pasar.",

        "• Gunakan tombol 'Pasar Tutup' jika ingin menata ulang stan tanpa penalti reputasi.\n" +
        "• Klik stan yang sudah terpasang untuk membuka Kartu Upgrade (Lv 1 → Lv 3).\n" +
        "• Bangun Kolam Air untuk memunculkan ikan Koi & Katak Roh di pasarmu.\n" +
        "• Klik 'Perluas (40)' untuk mendorong kabut pembatas dan membuka lahan baru.",

        "PASAR SPIRITUAL — THE LAST LANTERN\n\n" +
        "• Lembah Suci:\n  Dahulu Pasar Spiritual berdiri di persimpangan alam fana dan alam baka,\n  menjadi persinggahan hangat bagi roh leluhur, pedagang, dan makhluk penjaga.\n\n" +
        "• Kabut Kelupaan:\n  Ketika manusia mulai melupakan tradisi sesaji dan doa,\n  pasar perlahan meredup dan diselimuti kabut tebal.\n\n" +
        "• Lentera Terakhir:\n  Hanya satu lentera yang tersisa bersama Kitsune dan para Kodama.\n  Tugasmu: bangun kembali pasar, tarik pengunjung roh, dan nyalakan Lentera Abadi."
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
        bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
        bodyText.verticalOverflow = VerticalWrapMode.Overflow;
        bodyText.rectTransform.sizeDelta = new Vector2(808f, 350f);
        modalRoot.SetActive(false);
    }

    static void Refresh()
    {
        if (bodyText != null) bodyText.text = Bodies[Mathf.Clamp(activeTab, 0, Bodies.Length - 1)];
    }
}
