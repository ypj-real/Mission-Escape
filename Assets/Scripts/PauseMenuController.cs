using UnityEngine;

// Pause menu: Esc toggles it. Time.timeScale = 0 freezes gameplay; all UI tweens use unscaled time.
public class PauseMenuController : MonoBehaviour
{
    public UIPanel pausePanel;
    public UIPanel optionsPanel;
    public TutorialController tutorial;

    public bool IsPaused { get; private set; }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (GameManager.Instance != null && GameManager.Instance.IsEnded) return;

        // Esc closes the top-most overlay first.
        if (tutorial != null && tutorial.IsOpen) { tutorial.Skip(); return; }
        if (optionsPanel != null && optionsPanel.IsOpen) { optionsPanel.Hide(); return; }

        if (IsPaused) Resume(); else Pause();
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        pausePanel.Show();
    }

    public void Resume()
    {
        IsPaused = false;
        pausePanel.Hide(() =>
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        });
    }

    public void Restart() { ScreenTransition.Load("GameScene"); }
    public void OpenOptions() { optionsPanel.Show(); }
    public void OpenTutorial() { tutorial.Open(); }
    public void ReturnToMainMenu() { ScreenTransition.Load("MainMenu"); }
}
