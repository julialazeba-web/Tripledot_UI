using UnityEngine;

public class PulseEffect : MonoBehaviour
{
    [Header("Pulse Settings")]
    [Tooltip("The speed of the pulse animation.")]
    public float pulseSpeed = 2f;

    [Tooltip("How much the object scales up and down.")]
    public float pulseAmount = 0.1f;

    private Vector3 initialScale;

    void Start()
    {
        // Store the original scale of the star at the beginning
        initialScale = transform.localScale;
    }

    void Update()
    {
        // Calculate the pulsing factor using Sine wave
        // Time.time * pulseSpeed makes it move over time
        // Mathf.Sin returns a value between -1 and 1
        float pulse = Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;

        // Apply the new scale based on the initial scale
        transform.localScale = initialScale + new Vector3(pulse, pulse, pulse);
    }
}