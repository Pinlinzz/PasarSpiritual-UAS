using UnityEngine;
using UnityEngine.UI;

// Shadow theatre in the right half of the prologue. Coordinates follow the
// 800 x 900 puppet drawing, measured down from its top left corner.
public sealed class WayangPrologue : MonoBehaviour
{
    RectTransform keeper, sleeve, hand, lamp, rod, halo;
    RawImage glow;
    float elapsed;

    void OnEnable()
    {
        if (AudioManager.Instance) AudioManager.Instance.SetPrologueMusic(true);
    }

    void OnDisable()
    {
        if (AudioManager.Instance) AudioManager.Instance.SetPrologueMusic(false);
    }

    public static void Create(RectTransform root)
    {
        var stage = UIKit.Anchored(root, "Wayang", new Vector2(.75f,.5f),
            Vector2.one * .5f, Vector2.zero, new Vector2(800,900));
        stage.gameObject.AddComponent<WayangPrologue>().Build(stage);
    }

    static RectTransform Piece(RectTransform parent, string art, float w, float h,
        float pivotY, float x, float y)
    {
        var rect = UIKit.Anchored(parent, art, Vector2.up, new Vector2(.5f,1-pivotY/h),
            new Vector2(x,-y), new Vector2(w,h));
        var image = rect.gameObject.AddComponent<RawImage>();
        image.texture = Resources.Load<Texture2D>("Wayang/" + art);
        image.raycastTarget = false;
        return rect;
    }

    void Build(RectTransform stage)
    {
        Piece(stage,"Light",1410,1410,705,395,427);
        halo = Piece(stage,"Light",450,450,225,200,500);
        glow = halo.GetComponent<RawImage>();
        keeper = Piece(stage,"Keeper",800,900,859,400,859);
        var spine = UIKit.Anchored(keeper,"Body rod",Vector2.up,new Vector2(.5f,1),
            new Vector2(461,-818),new Vector2(8,1200));
        var shaft = spine.gameObject.AddComponent<Image>();
        shaft.color = new Color32(32,19,34,255);
        shaft.raycastTarget = false;
        sleeve = Piece(keeper,"Sleeve",64,212,24,423,358);
        hand = Piece(sleeve,"Hand",96,256,24,32,182);
        lamp = Piece(hand,"Lantern",128,240,0,48,200);
        rod = UIKit.Anchored(hand,"Control rod",Vector2.up,new Vector2(.5f,1),
            new Vector2(48,-161),new Vector2(4,1050));
        var ink = rod.gameObject.AddComponent<Image>();
        ink.color = new Color32(32,19,34,215);
        ink.raycastTarget = false;
        Pose();
    }

    void Update()
    {
        elapsed += Time.unscaledDeltaTime;
        Pose();
    }

    void Pose()
    {
        // Bow, offer the light, hold, then lower it. Keep the lamp hanging
        // independently of the wrist, with a delayed swing on each lift.
        float t = elapsed % 10;
        float lift = Mathf.SmoothStep(0,1,(t-1)/2) - Mathf.SmoothStep(0,1,(t-6)/2);
        float bow = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t/2));
        float sway = Mathf.Sin(elapsed * Mathf.PI * .6f);
        float body = 5 * bow + sway;
        float upper = -26 - 26 * lift + sway * 2;
        float lower = -115 - 23 * lift + sway * 3;
        keeper.localRotation = Quaternion.Euler(0,0,body);
        sleeve.localRotation = Quaternion.Euler(0,0,upper-body);
        hand.localRotation = Quaternion.Euler(0,0,lower-upper);
        rod.localRotation = Quaternion.Euler(0,0,-15-lower);
        lamp.localRotation = Quaternion.Euler(0,0,7 * Mathf.Sin(elapsed * Mathf.PI)-lower);
        halo.position = lamp.TransformPoint(0,-103,0);
        glow.color = new Color(1,1,1,.55f + .34f * lift + .05f * Mathf.Sin(elapsed*11));
    }
}

