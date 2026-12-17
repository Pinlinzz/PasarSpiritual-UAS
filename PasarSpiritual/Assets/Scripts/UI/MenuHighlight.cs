using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MenuHighlight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    Image tint;
    bool hovered;

    void Show(bool pressed)
    {
        if (!tint)
        {
            tint = UIKit.Rect(transform, "Highlight", 0, 0, 0, 0, Color.white, 8);
            UIKit.Stretch(tint.rectTransform);
        }
        tint.color = pressed ? new Color(0,0,0,.22f) : new Color(1,.82f,.45f,.18f);
        tint.enabled = hovered && GetComponent<Button>().IsInteractable();
    }

    public void OnPointerEnter(PointerEventData e) { hovered = true; Show(false); }
    public void OnPointerExit(PointerEventData e) { hovered = false; Show(false); }
    public void OnPointerDown(PointerEventData e) => Show(true);
    public void OnPointerUp(PointerEventData e) => Show(false);
    void OnDisable() { hovered = false; if (tint) tint.enabled = false; }
}
