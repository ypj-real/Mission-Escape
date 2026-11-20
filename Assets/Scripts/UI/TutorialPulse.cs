using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// ---- Pulses a row of UI items one after another (key caps / objective icons). ----
public class TutorialPulse : MonoBehaviour
{
    public RectTransform[] items;
    public float interval = 0.5f;
    Sequence loop;

    void OnEnable()
    {
        loop = DOTween.Sequence().SetUpdate(true);
        foreach (RectTransform item in items)
        {
            RectTransform r = item;
            loop.Append(r.DOScale(1.25f, interval * 0.5f).SetEase(Ease.OutQuad));
            loop.Append(r.DOScale(1f, interval * 0.5f));
        }
        loop.AppendInterval(0.6f);
        loop.SetLoops(-1);
    }

    void OnDisable()
    {
        if (loop != null) loop.Kill();
        foreach (RectTransform item in items) item.localScale = Vector3.one;
    }
}
