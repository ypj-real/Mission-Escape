using System;
using DG.Tweening;
using UnityEngine;

// DOTween #2 - Panel open/close: slides a card into place while fading the whole panel.
[RequireComponent(typeof(CanvasGroup))]
public class UIPanel : MonoBehaviour
{
    public enum SlideFrom { None, Left, Right, Top, Bottom }

    public SlideFrom slideFrom = SlideFrom.Bottom;
    public float slideDistance = 150f;
    public float duration = 0.35f;
    [Tooltip("The part that slides. Leave empty to slide this object itself.")]
    public RectTransform slideTarget;

    public bool IsOpen { get; private set; }

    CanvasGroup group;
    RectTransform target;
    Vector2 shownPosition;
    bool initialised;

    // Lazy init: panels start inactive, so Awake has not run yet when Show() is first called.
    void Init()
    {
        if (initialised) return;
        initialised = true;
        group = GetComponent<CanvasGroup>();
        target = slideTarget != null ? slideTarget : (RectTransform)transform;
        shownPosition = target.anchoredPosition;     // the position saved in the scene = "shown" position
    }

    Vector2 HiddenOffset()
    {
        switch (slideFrom)
        {
            case SlideFrom.Left:   return new Vector2(-slideDistance, 0f);
            case SlideFrom.Right:  return new Vector2(slideDistance, 0f);
            case SlideFrom.Top:    return new Vector2(0f, slideDistance);
            case SlideFrom.Bottom: return new Vector2(0f, -slideDistance);
            default:               return Vector2.zero;
        }
    }

    public void Show(Action onComplete = null)
    {
        Init();
        DOTween.Kill(this);
        IsOpen = true;

        if (!gameObject.activeSelf)                  // opening from fully hidden: start off-screen & transparent
        {
            group.alpha = 0f;
            target.anchoredPosition = shownPosition + HiddenOffset();
            gameObject.SetActive(true);
        }
        group.interactable = true;
        group.blocksRaycasts = true;

        Sequence s = DOTween.Sequence().SetId(this).SetUpdate(true);
        s.Append(target.DOAnchorPos(shownPosition, duration).SetEase(Ease.OutBack));
        s.Join(group.DOFade(1f, duration * 0.8f));
        if (onComplete != null) s.OnComplete(() => onComplete());
    }

    public void Hide(Action onComplete = null)
    {
        Init();
        IsOpen = false;
        if (!gameObject.activeSelf) { if (onComplete != null) onComplete(); return; }

        DOTween.Kill(this);
        group.interactable = false;

        Sequence s = DOTween.Sequence().SetId(this).SetUpdate(true);
        s.Append(target.DOAnchorPos(shownPosition + HiddenOffset(), duration * 0.8f).SetEase(Ease.InCubic));
        s.Join(group.DOFade(0f, duration * 0.8f));
        s.OnComplete(() =>
        {
            gameObject.SetActive(false);
            if (onComplete != null) onComplete();
        });
    }

    // Parameterless versions so they can be wired to Button.onClick in the editor.
    public void Open() { Show(); }
    public void Close() { Hide(); }
}
