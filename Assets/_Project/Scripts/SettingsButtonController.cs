using UnityEngine;
using System.Collections;

public class SettingsButtonController : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Drag the Button object itself here")]
    public RectTransform buttonTransform;

    [Header("Animation Settings")]
    public float clickScaleDown = 0.85f;  // Target scale (85% of original size)
    public float animationSpeed = 20f;    // Speed of shrinking/expanding

    private Vector3 _originalScale;
    private bool _isAnimating = false;

    void Start()
    {
        // If you didn't drag the object, the script will try to find it on itself
        if (buttonTransform == null) buttonTransform = GetComponent<RectTransform>();

        _originalScale = buttonTransform.localScale;
    }

    // THIS METHOD MUST BE PUBLIC TO APPEAR IN THE INSPECTOR LIST
    public void PlayClickAnimation()
    {
        // Prevent multiple animations overlapping
        if (_isAnimating) return;

        StartCoroutine(ScaleSequence());
    }

    private IEnumerator ScaleSequence()
    {
        _isAnimating = true;

        // 1. Shrink down
        float t = 0;
        Vector3 targetScale = _originalScale * clickScaleDown;

        while (t < 1)
        {
            t += Time.deltaTime * animationSpeed;
            buttonTransform.localScale = Vector3.Lerp(_originalScale, targetScale, t);
            yield return null;
        }

        // 2. Return to original size
        t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * animationSpeed;
            buttonTransform.localScale = Vector3.Lerp(targetScale, _originalScale, t);
            yield return null;
        }

        // Final safety reset
        buttonTransform.localScale = _originalScale;
        _isAnimating = false;
    }
}