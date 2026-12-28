using UnityEngine;
using UnityEngine.SceneManagement;

public class HandColliderSensor : MonoBehaviour
{
    [Header("Tags")]
    public string petTag = "Pet";
    public string resetTag = "ResetButton";

    [Header("Einstellungen")]
    [Tooltip("Haken NUR an der rechten Hand setzen, damit die linke Hand den eigenen Knopf nicht auslöst")]
    public bool canTriggerReset = false;

    public bool IsTouchingPet { get; private set; }

    private void OnTriggerEnter(Collider other)
    {
        if (canTriggerReset && other.CompareTag(resetTag))
        {
            Debug.Log("Reset-Knopf gedrückt – Szene wird neu geladen.");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(petTag))
        {
            IsTouchingPet = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(petTag))
        {
            IsTouchingPet = false;
        }
    }
}