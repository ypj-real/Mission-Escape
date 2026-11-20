using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// DOTween #3 - Progress / health bar that smoothly tweens to its new value.
// The fill is resized by moving its right anchor (0..1), so no sprite/fillAmount is needed.
public class AnimatedBar : MonoBehaviour
{
    public RectTransform fill;
    public Image fillImage;
    public bool colorByValue = false;      // green -> orange -> red as the value drops
    public float duration = 0.4f;

    float current = 1f;

    public void SetValue(float value01, bool animate = true)
    {
        value01 = Mathf.Clamp01(value01);
        DOTween.Kill(this);
        if (!animate || !gameObject.activeInHierarchy) { current = value01; Apply(current); return; }

        DOTween.To(() => current, x => { current = x; Apply(x); }, value01, duration)
               .SetEase(Ease.OutCubic).SetId(this).SetUpdate(true);
    }

    void Apply(float v)
    {
        fill.anchorMax = new Vector2(v, 1f);
        if (colorByValue && fillImage != null) fillImage.color = Evaluate(v);
    }

    static Color Evaluate(float v)
    {
        return v > 0.5f
            ? Color.Lerp(UITheme.Warning, UITheme.Success, (v - 0.5f) / 0.5f)
            : Color.Lerp(UITheme.Danger, UITheme.Warning, v / 0.5f);
    }
}
