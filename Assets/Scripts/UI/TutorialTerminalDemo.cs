using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// ---- Interactive demo for tutorial step 3: the player tries the terminal mechanic. ----
public class TutorialTerminalDemo : MonoBehaviour
{
    public Image screen;
    public TMP_Text hint;
    bool activated;

    void OnEnable() { ResetDemo(); }
    void OnDisable() { DOTween.Kill(this); }

    void Update()
    {
        if (!activated && Input.GetKeyDown(KeyCode.E)) Activate();
    }

    public void Activate()                       // E key or clicking the mock terminal
    {
        if (activated) return;
        activated = true;
        DOTween.Kill(this);
        screen.DOColor(UITheme.Success, 0.3f).SetId(this).SetUpdate(true);
        transform.DOPunchScale(Vector3.one * 0.25f, 0.45f, 6).SetId(this).SetUpdate(true);
        hint.text = "Terminal activated!  Objectives +1";
        hint.color = UITheme.Success;
    }

    void ResetDemo()
    {
        activated = false;
        transform.localScale = Vector3.one;
        screen.color = UITheme.Danger;
        hint.text = "Press  E  (or click the terminal) to try it";
        hint.color = UITheme.TextDim;
    }
}
