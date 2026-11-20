using UnityEngine;

// Interactive objective. Stand near it and press E to activate.
public class Terminal : MonoBehaviour
{
    public string terminalName = "Terminal";
    public Renderer indicator;
    public Color inactiveColor = new Color(0.9f, 0.1f, 0.1f);
    public Color activeColor = new Color(0.1f, 1f, 0.3f);
    public KeyCode interactKey = KeyCode.E;

    bool activated;
    bool playerInRange;

    void Start()
    {
        SetColor(inactiveColor);
    }

    void Update()
    {
        if (activated || !playerInRange) return;
        if (Input.GetKeyDown(interactKey)) Activate();
    }

    void Activate()
    {
        activated = true;
        SetColor(activeColor);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetPrompt("");
            GameManager.Instance.ActivateTerminal();
        }
    }

    void SetColor(Color c)
    {
        if (indicator != null) indicator.material.color = c;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = true;
        if (!activated && GameManager.Instance != null)
            GameManager.Instance.SetPrompt("Press E to activate " + terminalName);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = false;
        if (GameManager.Instance != null) GameManager.Instance.SetPrompt("");
    }
}
