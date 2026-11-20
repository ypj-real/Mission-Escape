using UnityEngine;

// Locked until all terminals are active. Reaching the trigger after unlocking wins the game.
public class ExitDoor : MonoBehaviour
{
    public GameObject doorBlock;
    public Renderer doorRenderer;
    public Color lockedColor = new Color(0.9f, 0.1f, 0.1f);
    public Color unlockedColor = new Color(0.1f, 1f, 0.3f);

    public bool IsUnlocked { get; private set; }

    void Start()
    {
        SetColor(lockedColor);
    }

    public void Unlock()
    {
        IsUnlocked = true;
        if (doorBlock != null) doorBlock.SetActive(false);
        SetColor(unlockedColor);
    }

    void SetColor(Color c)
    {
        if (doorRenderer != null) doorRenderer.material.color = c;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || GameManager.Instance == null) return;
        GameManager.Instance.TryExit();
    }
}
