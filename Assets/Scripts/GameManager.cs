using System;
using System.Collections;
using UnityEngine;

// Core game rules. It owns NO UI: it raises events and GameHUD (and others) listen to them.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Rules")]
    public float timeLimit = 90f;
    public int maxHealth = 100;
    public int totalObjectives = 3;

    [Header("Level")]
    public ExitDoor exitDoor;

    // ---- events the UI subscribes to ----
    public event Action<int, int> HealthChanged;        // current, max
    public event Action<int, int> ObjectivesChanged;    // completed, total
    public event Action<float> TimeChanged;             // seconds remaining
    public event Action<int> ScoreChanged;
    public event Action<string, float> MessageRaised;   // text, duration
    public event Action<string> PromptChanged;          // "" hides the prompt
    public event Action<bool> GameEnded;                // true = won

    public bool IsEnded { get; private set; }
    public bool AllObjectivesDone { get { return objectivesCompleted >= totalObjectives; } }
    public int CurrentScore { get { return objectivesCompleted * 100 + health * 2; } }

    int health;
    int objectivesCompleted;
    float timeRemaining;
    float elapsed;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        health = maxHealth;
        timeRemaining = timeLimit;
    }

    // Start as a coroutine: waiting one frame guarantees the HUD has subscribed to our events.
    IEnumerator Start()
    {
        yield return null;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        RefreshAll();
        RaiseMessage("Find and activate all " + totalObjectives + " terminals!", 4f);
    }

    public void RefreshAll()
    {
        if (HealthChanged != null) HealthChanged(health, maxHealth);
        if (ObjectivesChanged != null) ObjectivesChanged(objectivesCompleted, totalObjectives);
        if (TimeChanged != null) TimeChanged(timeRemaining);
        if (ScoreChanged != null) ScoreChanged(CurrentScore);
    }

    void Update()
    {
        if (IsEnded) return;

        elapsed += Time.deltaTime;
        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            if (TimeChanged != null) TimeChanged(0f);
            EndGame(false, "Time ran out!");
            return;
        }
        if (TimeChanged != null) TimeChanged(timeRemaining);
    }

    public void ActivateTerminal()
    {
        if (IsEnded) return;
        objectivesCompleted++;
        if (ObjectivesChanged != null) ObjectivesChanged(objectivesCompleted, totalObjectives);
        if (ScoreChanged != null) ScoreChanged(CurrentScore);

        if (AllObjectivesDone)
        {
            if (exitDoor != null) exitDoor.Unlock();
            RaiseMessage("All terminals activated! The exit is UNLOCKED!", 5f);
        }
        else
        {
            RaiseMessage("Terminal activated (" + objectivesCompleted + "/" + totalObjectives + ")", 3f);
        }
    }

    public void TakeDamage(int amount)
    {
        if (IsEnded) return;
        health = Mathf.Max(0, health - amount);
        if (HealthChanged != null) HealthChanged(health, maxHealth);
        if (ScoreChanged != null) ScoreChanged(CurrentScore);
        if (health <= 0) EndGame(false, "You ran out of health!");
    }

    public void TryExit()
    {
        if (IsEnded) return;
        if (AllObjectivesDone) EndGame(true, "");
        else RaiseMessage("Exit locked! Activate all terminals first (" + objectivesCompleted + "/" + totalObjectives + ")", 3f);
    }

    public void SetPrompt(string text) { if (PromptChanged != null) PromptChanged(text); }
    public void ShowMessage(string text, float duration) { RaiseMessage(text, duration); }
    void RaiseMessage(string text, float duration) { if (MessageRaised != null) MessageRaised(text, duration); }

    void EndGame(bool won, string reason)
    {
        if (IsEnded) return;
        IsEnded = true;

        int score = CurrentScore;
        if (won) score += Mathf.RoundToInt(timeRemaining) * 5;

        GameData.Won = won;
        GameData.FailureReason = reason;
        GameData.Score = score;
        GameData.CompletionTime = elapsed;
        GameData.ObjectivesCompleted = objectivesCompleted;
        GameData.ObjectivesTotal = totalObjectives;

        SetPrompt("");
        RaiseMessage(won ? "MISSION COMPLETE!" : "MISSION FAILED!", 3f);
        if (GameEnded != null) GameEnded(won);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        StartCoroutine(LoadFeedbackScene());
    }

    IEnumerator LoadFeedbackScene()
    {
        yield return new WaitForSeconds(1.5f);
        ScreenTransition.Load("FeedbackScene");
    }
}
