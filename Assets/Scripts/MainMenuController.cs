using DG.Tweening;
using UnityEngine;

// Main Menu: animated entrance (title drops in, underline grows, buttons pop in one by one)
// and navigation to Options / Credits / Tutorial / Game.
public class MainMenuController : MonoBehaviour
{
    [Header("Entrance animation")]
    public CanvasGroup titleGroup;
    public RectTransform titleRect;
    public RectTransform underline;
    public CanvasGroup subtitleGroup;
    public CanvasGroup[] buttonGroups;

    [Header("Panels")]
    public UIPanel optionsPanel;
    public UIPanel creditsPanel;
    public TutorialController tutorial;

    public float underlineWidth = 720f;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GameSettings.Apply();
        PlayEntrance();
    }

    void PlayEntrance()
    {
        Vector2 titleRest = titleRect.anchoredPosition;
        titleGroup.alpha = 0f;
        titleRect.anchoredPosition = titleRest + new Vector2(0f, 120f);
        subtitleGroup.alpha = 0f;
        underline.sizeDelta = new Vector2(0f, underline.sizeDelta.y);
        foreach (CanvasGroup g in buttonGroups) { g.alpha = 0f; g.transform.localScale = Vector3.one * 0.85f; }

        float t = 0.5f;                                           // wait for the iris-open transition
        Sequence s = DOTween.Sequence().SetUpdate(true);
        s.Insert(t, titleRect.DOAnchorPos(titleRest, 0.7f).SetEase(Ease.OutBack));
        s.Insert(t, titleGroup.DOFade(1f, 0.5f));
        s.Insert(t + 0.35f, underline.DOSizeDelta(new Vector2(underlineWidth, underline.sizeDelta.y), 0.6f).SetEase(Ease.OutCubic));
        s.Insert(t + 0.5f, subtitleGroup.DOFade(1f, 0.5f));
        for (int i = 0; i < buttonGroups.Length; i++)
        {
            float at = t + 0.7f + i * 0.1f;                       // stagger
            s.Insert(at, buttonGroups[i].DOFade(1f, 0.3f));
            s.Insert(at, buttonGroups[i].transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
        }
    }

    public void OnPlay()
    {
        if (!TutorialController.FtueDone) tutorial.Open(StartGame);   // first-time players see the FTUE first
        else StartGame();
    }

    void StartGame() { ScreenTransition.Load("GameScene"); }
    public void OnHowToPlay() { tutorial.Open(); }
    public void OnOptions() { optionsPanel.Show(); }
    public void OnCredits() { creditsPanel.Show(); }

    public void OnQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
