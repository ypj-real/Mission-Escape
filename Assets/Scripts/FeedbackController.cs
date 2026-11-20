using DG.Tweening;
using TMPro;
using UnityEngine;

// Feedback scene: shows the win/lose result from GameData with an animated reveal.
public class FeedbackController : MonoBehaviour
{
    public TMP_Text titleText;
    public RectTransform titleRect;
    public TMP_Text reasonText;
    public TMP_Text scoreText;
    public TMP_Text timeText;
    public TMP_Text objectivesText;
    public CanvasGroup[] lines;            // reason, score, time, objectives (revealed in order)
    public CanvasGroup[] buttons;          // Play Again, Main Menu

    int shownScore;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (GameData.Won)
        {
            titleText.text = "Mission Complete!";
            titleText.color = UITheme.Success;
            reasonText.gameObject.SetActive(false);
            int t = Mathf.RoundToInt(GameData.CompletionTime);
            timeText.text = string.Format("Completion Time: {0:00}:{1:00}", t / 60, t % 60);
            objectivesText.text = "Objectives Completed: " + GameData.ObjectivesCompleted + "/" + GameData.ObjectivesTotal;
        }
        else
        {
            titleText.text = "Mission Failed!";
            titleText.color = UITheme.Danger;
            reasonText.text = "Reason: " + GameData.FailureReason;
            timeText.gameObject.SetActive(false);
            objectivesText.gameObject.SetActive(false);
        }
        scoreText.text = "Final Score: 0";

        // --- animated reveal ---
        titleRect.localScale = Vector3.zero;
        foreach (CanvasGroup g in lines) g.alpha = 0f;
        foreach (CanvasGroup g in buttons) g.alpha = 0f;

        Sequence s = DOTween.Sequence().SetUpdate(true);
        s.Insert(0.6f, titleRect.DOScale(1f, 0.6f).SetEase(Ease.OutBack));
        float at = 1.1f;
        foreach (CanvasGroup g in lines)
        {
            if (!g.gameObject.activeSelf) continue;
            s.Insert(at, g.DOFade(1f, 0.35f));
            at += 0.2f;
        }
        s.Insert(1.3f, DOTween.To(() => shownScore, v => { shownScore = v; scoreText.text = "Final Score: " + v; },
                                  GameData.Score, 1.0f).SetEase(Ease.OutCubic));     // score counts up
        foreach (CanvasGroup g in buttons) { s.Insert(at + 0.2f, g.DOFade(1f, 0.4f)); }
    }

    public void PlayAgain() { ScreenTransition.Load("GameScene"); }
    public void GoToMainMenu() { ScreenTransition.Load("MainMenu"); }
}
