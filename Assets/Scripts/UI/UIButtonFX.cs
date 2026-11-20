using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// DOTween #1 - Button feedback: scale + colour tween on hover / press / keyboard-select.
// Uses unscaled time (SetUpdate(true)) so it still works while the game is paused.
[RequireComponent(typeof(Image))]
public class UIButtonFX : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler,
    ISelectHandler, IDeselectHandler
{
    public float hoverScale = 1.06f;
    public float pressScale = 0.94f;
    public float duration = 0.15f;

    Image image;
    Button button;
    bool hovered, pressed, selected;

    void Awake()
    {
        image = GetComponent<Image>();
        button = GetComponent<Button>();
    }

    bool Active { get { return button == null || button.interactable; } }

    void OnEnable()
    {
        hovered = pressed = selected = false;
        transform.localScale = Vector3.one;
        if (image == null) image = GetComponent<Image>();
        image.color = UITheme.ButtonNormal;
    }

    void OnDisable() { DOTween.Kill(this); }

    void Refresh()
    {
        if (!Active) return;
        Vector3 scale = Vector3.one;
        Color color = UITheme.ButtonNormal;

        if (pressed) { scale = Vector3.one * pressScale; color = UITheme.ButtonPressed; }
        else if (hovered || selected) { scale = Vector3.one * hoverScale; color = UITheme.ButtonHover; }

        DOTween.Kill(this);                                   // stop the previous hover/press tween
        transform.DOScale(scale, duration).SetEase(Ease.OutBack).SetId(this).SetUpdate(true);
        image.DOColor(color, duration).SetId(this).SetUpdate(true);
    }

    public void OnPointerEnter(PointerEventData e) { hovered = true; Refresh(); }
    public void OnPointerExit(PointerEventData e) { hovered = false; pressed = false; Refresh(); }
    public void OnPointerDown(PointerEventData e) { pressed = true; Refresh(); }
    public void OnPointerUp(PointerEventData e) { pressed = false; Refresh(); }
    public void OnSelect(BaseEventData e) { selected = true; Refresh(); }
    public void OnDeselect(BaseEventData e) { selected = false; Refresh(); }
}
