using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// In-game UI. Listens to GameManager events and animates each element with DOTween.
// Elements: Health bar, Timer, Score counter, Objective checklist, Interaction prompt, Notification toast, Damage flash.
public class GameHUD : MonoBehaviour
{
    [Header("Objectives")]
    public TMP_Text objectiveHeader;
    public Image[] objectiveBoxes;

    [Header("Timer & Score")]
    public TMP_Text timerText;
    public RectTransform timerCard;
    public TMP_Text scoreText;

    [Header("Health")]
    public AnimatedBar healthBar;
    public TMP_Text healthText;
    public RectTransform healthCard;
    public Image damageFlash;

    [Header("Prompt & Toast")]
    public CanvasGroup promptGroup;
    public TMP_Text promptText;
    public CanvasGroup toastGroup;
    public RectTransform toastRect;
    public TMP_Text toastText;

    GameManager gm;
    int lastHealth = -1;
    int lastObjectives = -1;
    int lastSecond = -1;
    bool lowTimePulse;
    bool scoreInitialised;
    float shownHealth;
    int shownScore;
    Vector2 toastRestPosition;
    Vector2 healthRestPosition;

    void Start()
    {
        gm = GameManager.Instance;
        if (gm == null) return;

        toastRestPosition = toastRect.anchoredPosition;
        healthRestPosition = healthCard.anchoredPosition;
        toastGroup.alpha = 0f;
        promptGroup.alpha = 0f;
        damageFlash.color = new Color(1f, 0.2f, 0.1f, 0f);

        gm.HealthChanged += OnHealth;
        gm.ObjectivesChanged += OnObjectives;
        gm.TimeChanged += OnTime;
        gm.ScoreChanged += OnScore;
        gm.MessageRaised += OnMessage;
        gm.PromptChanged += OnPrompt;
        gm.GameEnded += OnEnded;
    }

    void OnDestroy()
    {
        if (gm == null) return;
        gm.HealthChanged -= OnHealth;
        gm.ObjectivesChanged -= OnObjectives;
        gm.TimeChanged -= OnTime;
        gm.ScoreChanged -= OnScore;
        gm.MessageRaised -= OnMessage;
        gm.PromptChanged -= OnPrompt;
        gm.GameEnded -= OnEnded;
    }

    void OnHealth(int current, int max)
    {
        healthBar.SetValue((float)current / max);

        DOTween.Kill(healthText);
        if (lastHealth < 0)
        {
            shownHealth = current;
            healthText.text = current + " / " + max;
        }
        else
        {
            DOTween.To(() => shownHealth, v => { shownHealth = v; healthText.text = Mathf.RoundToInt(v) + " / " + max; },
                       (float)current, 0.4f).SetEase(Ease.OutQuad).SetId(healthText).SetUpdate(true);
        }

        if (lastHealth >= 0 && current < lastHealth)       // took damage: red flash + shake the card
        {
            DOTween.Kill(damageFlash);
            damageFlash.color = new Color(1f, 0.2f, 0.1f, 0.4f);
            damageFlash.DOFade(0f, 0.6f).SetId(damageFlash).SetUpdate(true);

            DOTween.Kill(healthCard);
            healthCard.anchoredPosition = healthRestPosition;
            healthCard.DOShakeAnchorPos(0.35f, 14f, 25).SetId(healthCard).SetUpdate(true)
                      .OnComplete(() => healthCard.anchoredPosition = healthRestPosition);
        }
        lastHealth = current;
    }

    void OnObjectives(int done, int total)
    {
        objectiveHeader.text = "OBJECTIVES  " + done + "/" + total;
        for (int i = 0; i < objectiveBoxes.Length; i++)
        {
            Image box = objectiveBoxes[i];
            bool complete = i < done;
            bool justCompleted = complete && i >= lastObjectives && lastObjectives >= 0;

            if (justCompleted)
            {
                box.DOColor(UITheme.Success, 0.3f).SetUpdate(true);
                box.transform.DOPunchScale(Vector3.one * 0.5f, 0.5f, 6).SetUpdate(true);
            }
            else
            {
                box.color = complete ? UITheme.Success : UITheme.Danger;
            }
        }
        lastObjectives = done;
    }

    void OnTime(float remaining)
    {
        int sec = Mathf.CeilToInt(remaining);
        if (sec == lastSecond) return;                     // only touch the text once per second
        lastSecond = sec;
        timerText.text = string.Format("{0:00}:{1:00}", sec / 60, sec % 60);

        if (remaining <= 15f && !lowTimePulse)             // urgency: turn red and pulse
        {
            lowTimePulse = true;
            timerText.color = UITheme.Danger;
            timerCard.DOScale(1.1f, 0.5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine)
                     .SetId(timerCard).SetUpdate(true);
        }
    }

    void OnScore(int score)
    {
        DOTween.Kill(scoreText);
        if (!scoreInitialised)
        {
            scoreInitialised = true;
            shownScore = score;
            scoreText.text = "SCORE  " + score;
            return;
        }
        DOTween.To(() => shownScore, v => { shownScore = v; scoreText.text = "SCORE  " + v; }, score, 0.5f)
               .SetId(scoreText).SetUpdate(true);
    }

    void OnMessage(string text, float duration)
    {
        if (string.IsNullOrEmpty(text)) return;
        DOTween.Kill(toastGroup);
        toastText.text = text;
        toastGroup.alpha = 0f;
        toastRect.anchoredPosition = toastRestPosition + new Vector2(0f, 60f);   // start above, drop down

        Sequence s = DOTween.Sequence().SetId(toastGroup).SetUpdate(true);
        s.Append(toastRect.DOAnchorPos(toastRestPosition, 0.35f).SetEase(Ease.OutBack));
        s.Join(toastGroup.DOFade(1f, 0.25f));
        s.AppendInterval(duration);
        s.Append(toastGroup.DOFade(0f, 0.35f));
    }

    void OnPrompt(string text)
    {
        DOTween.Kill(promptGroup);
        if (string.IsNullOrEmpty(text))
        {
            promptGroup.DOFade(0f, 0.15f).SetId(promptGroup).SetUpdate(true);
        }
        else
        {
            promptText.text = text;
            promptGroup.DOFade(1f, 0.2f).SetId(promptGroup).SetUpdate(true);
        }
    }

    void OnEnded(bool won)
    {
        DOTween.Kill(timerCard);
        timerCard.localScale = Vector3.one;
    }
}
