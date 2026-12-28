using UnityEngine;

public class ColorFeedbackTest : MonoBehaviour
{
    [Header("Referenzen")]
    [Tooltip("Ziehe hier das Objekt mit dem PlayerTracker-Skript (z. B. Right Controller) hinein")]
    public PlayerTracker playerTracker;

    [Header("Farben")]
    public Color defaultColor = Color.white;   // Neutral / Stehen
    public Color tooFastColor = Color.red;     // Hand zu schnell
    public Color crouchColor = Color.blue;     // In der Hocke (Augenhöhe)
    public Color pettingColor = Color.green;   // Erfolgreiches Streicheln

    private Renderer cubeRenderer;

    void Start()
    {
        // Holt sich den Renderer des Würfels, auf dem dieses Skript liegt
        cubeRenderer = GetComponent<Renderer>();

        if (playerTracker == null)
        {
            Debug.LogWarning("ColorFeedbackTest: Bitte 'Player Tracker' im Inspector zuweisen!");
        }
    }

    void Update()
    {
        if (playerTracker == null || cubeRenderer == null) return;

        // Priorität: Streicheln -> Zu schnell -> Hocke -> Standard
        if (playerTracker.IsPetting)
        {
            cubeRenderer.material.color = pettingColor;
        }
        else if (playerTracker.IsTooFast)
        {
            cubeRenderer.material.color = tooFastColor;
        }
        else if (playerTracker.IsCrouching)
        {
            cubeRenderer.material.color = crouchColor;
        }
        else
        {
            cubeRenderer.material.color = defaultColor;
        }
    }
}