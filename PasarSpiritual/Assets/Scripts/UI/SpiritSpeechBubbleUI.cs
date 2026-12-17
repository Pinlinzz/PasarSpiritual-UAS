using UnityEngine;
using UnityEngine.UI;

// Gelembung dialog singkat ala Oboro no Ichi saat roh diklik
public class SpiritSpeechBubbleUI : MonoBehaviour
{
    public static SpiritSpeechBubbleUI Instance { get; private set; }

    static readonly string[] LeluhurLines =
    {
        "Aroma sesaji ini mengingatkanku pada rumah...",
        "Tenang sekali melihat pasar malam yang hangat ini.",
        "Aku kira aku tersesat, tapi tempat ini terasa ramah."
    };

    static readonly string[] PedagangLines =
    {
        "Kain batik di pasar ini halus sekali tenunannya.",
        "Lentera-lentera ini membuat perjalanan jauh terasa ringan.",
        "Semoga pasar ini terus ramai dan sejahtera."
    };

    Transform target;
    float hideAt;
    float lastRewardTime = -10f;
    RectTransform bubbleRt;
    Text label;

    public const float RewardCooldown = 10f;

    void Awake() => Instance = this;

    public bool TryGrantClickReward(CurrencyManager cm, float now)
    {
        if (cm == null || now - lastRewardTime < RewardCooldown) return false;
        lastRewardTime = now;
        cm.Earn(2);
        return true;
    }

    public static string RandomLine(bool isLeluhur)
    {
        var arr = isLeluhur ? LeluhurLines : PedagangLines;
        return arr[Random.Range(0, arr.Length)];
    }

    public void Show(Transform spirit, string line, float duration = 3.5f)
    {
        if (spirit == null) return;
        target = spirit;
        hideAt = Time.unscaledTime + duration;
        EnsureUI();
        if (bubbleRt != null)
        {
            bubbleRt.gameObject.SetActive(true);
            label.text = line;
        }
    }

    void Update()
    {
        if (bubbleRt == null || !bubbleRt.gameObject.activeSelf) return;
        if (target == null || Time.unscaledTime >= hideAt || Camera.main == null)
        {
            bubbleRt.gameObject.SetActive(false);
            return;
        }
        Vector3 sp = Camera.main.WorldToScreenPoint(target.position + Vector3.up * 2.1f);
        bubbleRt.position = new Vector3(
            Mathf.Clamp(sp.x, 200f * label.canvas.scaleFactor, Screen.width - 200f * label.canvas.scaleFactor),
            Mathf.Clamp(sp.y, 60f, Screen.height - 60f),
            0f);
    }

    void EnsureUI()
    {
        if (bubbleRt != null) return;
        var canvas = transform.Find("HUD Canvas")?.GetComponent<Canvas>();
        if (canvas == null) return;
        bubbleRt = UIKit.Anchored((RectTransform)canvas.transform, "spirit-bubble",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(380f, 84f));
        UIKit.Plate(bubbleRt, "plate", 380, 84, 0, 0, 0.85f).transform.SetAsFirstSibling();
        label = UIKit.Label(bubbleRt, "", 18, UIKit.Text, 16, 6, 348, TextAnchor.MiddleCenter);
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.rectTransform.sizeDelta = new Vector2(348, 72);
    }
}
