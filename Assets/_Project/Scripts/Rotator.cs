using UnityEngine;

public class Rotator : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Speed of the rotation in degrees per second.")]
    public float rotationSpeed = 50f;

    [Tooltip("Check to rotate clockwise. Uncheck for counter-clockwise.")]
    public bool isClockwise = true;

    void Update()
    {
        // Determine the direction multiplier (-1 for clockwise, 1 for counter-clockwise)
        float direction = isClockwise ? -1f : 1f;

        // Apply rotation on the Z axis (perfect for 2D UI and Sprites)
        transform.Rotate(0f, 0f, rotationSpeed * direction * Time.deltaTime);
    }
}