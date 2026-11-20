using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// First-Time User Experience (FTUE). Multi-step tutorial with:
//   step indicator (label + animated progress bar + dots), Next / Back / Skip, animated step transitions.
// Can be opened from the Main Menu (first Play, or "How to Play") and from the Pause Menu.
public class TutorialController : MonoBehaviour
{
    const string FtueKey = "FTUE_Done";

    public UIPanel panel;
    public CanvasGroup[] steps;
    public TMP_Text stepLabel;
    public TMP_Text nextLabel;
    public AnimatedBar progressBar;
    public Image[] dots;
    public Button backButton;
    public CanvasGroup backGroup;
    public float stepTime = 0.35f;

    public static bool FtueDone { get { return PlayerPrefs.GetInt(FtueKey, 0) == 1; } }
    public bool IsOpen { get { return panel.IsOpen; } }

    int index = -1;
    bool transitioning;
    Action onClosed;

    public void Open(Action closedCallback = null)
    {
        onClosed = closedCallback;
        DOTween.Kill(this);
        transitioning = false;
        index = -1;
        foreach (CanvasGroup s in steps) s.gameObject.SetActive(false);

        progressBar.SetValue(1f / steps.Length, false);   // start the bar at step 1, not full
        panel.Show();
        GoTo(0, 1);
    }

    public void OnNext()
    {
        if (transitioning) return;
        if (index >= steps.Length - 1) Finish(); else GoTo(index + 1, 1);
    }

    public void OnBack()
    {
        if (transitioning) return;
        if (index > 0) GoTo(index - 1, -1);
    }

    public void Skip() { Finish(); }

    void Finish()
    {
        PlayerPrefs.SetInt(FtueKey, 1);       // finished OR skipped = don't force it again
        PlayerPrefs.Save();
        Action callback = onClosed;
        onClosed = null;
        panel.Hide(() => { if (callback != null) callback(); });
    }

    // dir = +1 slides the new step in from the right, -1 from the left.
    void GoTo(int newIndex, int dir)
    {
        if (transitioning || newIndex < 0 || newIndex >= steps.Length) return;
        transitioning = true;

        CanvasGroup incoming = steps[newIndex];
        CanvasGroup outgoing = index >= 0 ? steps[index] : null;
        float distance = 450f * dir;

        RectTransform inRect = (RectTransform)incoming.transform;
        incoming.gameObject.SetActive(true);
        incoming.alpha = 0f;
        inRect.anchoredPosition = new Vector2(distance, 0f);

        Sequence s = DOTween.Sequence().SetId(this).SetUpdate(true);
        s.Join(inRect.DOAnchorPosX(0f, stepTime).SetEase(Ease.OutCubic));
        s.Join(incoming.DOFade(1f, stepTime));
        if (outgoing != null)
        {
            RectTransform outRect = (RectTransform)outgoing.transform;
            s.Join(outRect.DOAnchorPosX(-distance, stepTime).SetEase(Ease.OutCubic));
            s.Join(outgoing.DOFade(0f, stepTime));
        }
        s.OnComplete(() =>
        {
            if (outgoing != null) outgoing.gameObject.SetActive(false);
            transitioning = false;
        });

        index = newIndex;
        UpdateIndicators();
    }

    void UpdateIndicators()
    {
        stepLabel.text = "Step " + (index + 1) + " / " + steps.Length;
        progressBar.SetValue((index + 1f) / steps.Length);

        for (int i = 0; i < dots.Length; i++)
        {
            Color c = i == index ? UITheme.Accent : (i < index ? UITheme.ButtonHover : UITheme.PanelLight);
            dots[i].DOColor(c, 0.25f).SetUpdate(true);
            dots[i].transform.DOScale(i == index ? 1.5f : 1f, 0.25f).SetEase(Ease.OutBack).SetUpdate(true);
        }

        backButton.interactable = index > 0;
        backGroup.alpha = index > 0 ? 1f : 0.35f;
        nextLabel.text = index == steps.Length - 1 ? "Let's Go!" : "Next";
    }
}
