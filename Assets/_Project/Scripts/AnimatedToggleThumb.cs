using UnityEngine;
using UnityEngine.UI;
using DG.Tweening; // Required for DOTween

// Add this to ensure the script is always on the object with Toggle component
[RequireComponent(typeof(Toggle))]
public class AnimatedToggleThumb : MonoBehaviour
{
    [Header("UI References")]
    // Drag your "Knob" object here
    [SerializeField] private RectTransform knobThumb;

    [Header("Positions (X axis)")]
    // X position of Knob when toggle is OFF (left)
    [SerializeField] private float offPositionX = -25f;
    // X position of Knob when toggle is ON (right)
    [SerializeField] private float onPositionX = 25f;

    [Header("Animation Settings")]
    [SerializeField] private float slideDuration = 0.2f;
    // Ease.InOutSine gives a clean, professional slide.
    [SerializeField] private Ease slideEase = Ease.InOutSine;

    // Internal reference to the parent Toggle component
    private Toggle parentToggle;

    private void Awake()
    {
        parentToggle = GetComponent<Toggle>();
    }

    private void Start()
    {
        // 1. Force the knob to the correct initial position immediately (no animation)
        SetKnobPosition(parentToggle.isOn, false);

        // 2. IMPORTANT: Listen to Unity's native event to sync with the Toggle component
        // This is much better than hooking into the OnClick button event
        parentToggle.onValueChanged.AddListener(OnToggleValueChanged);
    }

    private void OnDestroy()
    {
        // Clean up listener to prevent memory leaks (good practice)
        if (parentToggle != null)
            parentToggle.onValueChanged.RemoveListener(OnToggleValueChanged);
    }

    // This method is automatically called when Unity change Toggle's state
    private void OnToggleValueChanged(bool isCurrentlyOn)
    {
        SetKnobPosition(isCurrentlyOn, true); // True = animate
    }

    // Main animation logic
    private void SetKnobPosition(bool toOnState, bool animate)
    {
        // Calculate target X position based on the state
        float targetX = toOnState ? onPositionX : offPositionX;

        // Kill any existing knob animation to prevent bugs
        knobThumb.DOKill();

        if (animate)
        {
            // Perform the smooth slide
            knobThumb.DOAnchorPosX(targetX, slideDuration)
                .SetEase(slideEase)
                .SetUpdate(true); // Works even if game is paused
        }
        else
        {
            // Snap to position without animation (for start)
            knobThumb.anchoredPosition = new Vector2(targetX, knobThumb.anchoredPosition.y);
        }
    }
}