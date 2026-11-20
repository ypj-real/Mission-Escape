using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// ---- Demo for the hazard step: a health bar that drains and refills in a loop. ----
public class TutorialHealthDemo : MonoBehaviour
{
    public AnimatedBar bar;
    Sequence loop;

    void OnEnable()
    {
        bar.SetValue(1f, false);
        loop = DOTween.Sequence().SetUpdate(true);
        loop.AppendInterval(0.9f);
        loop.AppendCallback(() => bar.SetValue(0.45f));
        loop.AppendInterval(1.5f);
        loop.AppendCallback(() => bar.SetValue(1f));
        loop.AppendInterval(0.9f);
        loop.SetLoops(-1);
    }

    void OnDisable()
    {
        if (loop != null) loop.Kill();
        DOTween.Kill(bar);
    }
}
