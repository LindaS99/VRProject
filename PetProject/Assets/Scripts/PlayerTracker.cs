using UnityEngine;

public class PlayerTracker : MonoBehaviour
{
    [Header("Referenzen (im Inspector zuweisen)")]
    public Transform playerHead;
    public HandColliderSensor leftHand;
    public HandColliderSensor rightHand;

    [Header("Schwellenwerte")]
    public float crouchHeightThreshold = 1.0f;
    public float maxAllowedHandSpeed = 1.2f;
    public float speedSmoothing = 10f;

    [Header("Messwerte (Debug)")]
    public float currentHeadHeight;
    public float leftHandSpeed;
    public float rightHandSpeed;
    public float maxHandSpeed; // Höherer Wert von beiden Händen

    [Header("Schnittstelle für Person B (Bool-Flags)")]
    public bool IsCrouching;
    public bool IsTooFast;
    public bool IsTouchingPet;
    public bool IsPetting;

    private Vector3 lastLeftPos;
    private Vector3 lastRightPos;

    void Start()
    {
        if (leftHand != null) lastLeftPos = leftHand.transform.position;
        if (rightHand != null) lastRightPos = rightHand.transform.position;
    }

    void Update()
    {
        // 1. Kopfhöhe
        if (playerHead != null)
        {
            currentHeadHeight = playerHead.position.y;
            IsCrouching = currentHeadHeight <= crouchHeightThreshold;
        }

        // 2. Geschwindigkeit beider Hände berechnen
        if (Time.deltaTime > 0f)
        {
            if (leftHand != null)
            {
                float rawLeft = Vector3.Distance(leftHand.transform.position, lastLeftPos) / Time.deltaTime;
                leftHandSpeed = Mathf.Lerp(leftHandSpeed, rawLeft, Time.deltaTime * speedSmoothing);
                lastLeftPos = leftHand.transform.position;
            }

            if (rightHand != null)
            {
                float rawRight = Vector3.Distance(rightHand.transform.position, lastRightPos) / Time.deltaTime;
                rightHandSpeed = Mathf.Lerp(rightHandSpeed, rawRight, Time.deltaTime * speedSmoothing);
                lastRightPos = rightHand.transform.position;
            }

            maxHandSpeed = Mathf.Max(leftHandSpeed, rightHandSpeed);
            IsTooFast = maxHandSpeed > maxAllowedHandSpeed;
        }

        // 3. Streichel-Erkennung (reicht, wenn EINE Hand berührt)
        bool leftTouch = leftHand != null && leftHand.IsTouchingPet;
        bool rightTouch = rightHand != null && rightHand.IsTouchingPet;
        IsTouchingPet = leftTouch || rightTouch;

        IsPetting = IsTouchingPet && !IsTooFast && IsCrouching;
    }
}