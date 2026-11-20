using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

// MASKED TRANSITION (iris wipe).
// "IrisMask" is a circle sprite with a UI Mask component. Its child "Curtain" (dark panel + logo) is only
// visible INSIDE the circle. Growing the circle covers the screen; shrinking it reveals the scene.
// We tween sizeDelta (not scale) so the curtain/logo inside keeps its size while the mask opens and closes.
public class ScreenTransition : MonoBehaviour
{
    public static ScreenTransition Instance { get; private set; }

    public RectTransform maskRect;
    public float duration = 0.7f;
    public float coverSize = 4200f;        // circle diameter that fully covers a 1920x1080 canvas

    bool busy;

    void Awake()
    {
        Instance = this;
        maskRect.gameObject.SetActive(true);
        maskRect.sizeDelta = Vector2.one * coverSize;      // start fully covered, then open
    }

    void Start() { Open(); }

    void Open()
    {
        maskRect.DOSizeDelta(Vector2.zero, duration).SetEase(Ease.InOutCubic).SetUpdate(true)
                .OnComplete(() => maskRect.gameObject.SetActive(false));
    }

    // Close the iris, then load the scene. Safe to call even if no transition exists in the scene.
    public static void Load(string sceneName)
    {
        if (Instance == null) { Time.timeScale = 1f; SceneManager.LoadScene(sceneName); return; }
        Instance.CloseThenLoad(sceneName);
    }

    void CloseThenLoad(string sceneName)
    {
        if (busy) return;
        busy = true;
        maskRect.gameObject.SetActive(true);
        maskRect.sizeDelta = Vector2.zero;
        maskRect.DOSizeDelta(Vector2.one * coverSize, duration).SetEase(Ease.InOutCubic).SetUpdate(true)
                .OnComplete(() =>
                {
                    DOTween.KillAll();            // no tween may survive into the next scene
                    Time.timeScale = 1f;
                    SceneManager.LoadScene(sceneName);
                });
    }
}
