using UnityEngine;
using UnityEngine.UI;
using DG.Tweening; // Required for DOTween

public class SettingsPopupController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image overlayDimmer;
    [SerializeField] private RectTransform popupFrame;

    [Header("Window Animation (Popup Frame)")]
    // Time for the frame to scale up/down
    [SerializeField] private float windowDuration = 0.3f;
    // Easing for appearing (e.g., OutBack gives that nice bounce)
    [SerializeField] private Ease openEase = Ease.OutBack;
    // Easing for disappearing
    [SerializeField] private Ease closeEase = Ease.InBack;

    [Header("Background Animation (Dimmer)")]
    // Time for the black background to fade in/out
    [SerializeField] private float dimmerDuration = 0.15f;
    // Target transparency (0 to 1)
    [SerializeField] private float maxAlpha = 0.7f;

    private void Awake()
    {
        // Initial setup to make sure nothing blocks the UI at start
        if (overlayDimmer != null)
        {
            overlayDimmer.gameObject.SetActive(false);
            Color c = overlayDimmer.color;
            c.a = 0;
            overlayDimmer.color = c;
        }

        if (popupFrame != null)
        {
            popupFrame.gameObject.SetActive(false);
            popupFrame.localScale = Vector3.zero;
        }
    }

    public void OpenSettings()
    {
        overlayDimmer.gameObject.SetActive(true);
        popupFrame.gameObject.SetActive(true);

        overlayDimmer.DOKill();
        popupFrame.DOKill();

        // Background fades quickly
        overlayDimmer.DOFade(maxAlpha, dimmerDuration).SetUpdate(true);

        // Window scales with its own duration and bounce effect
        popupFrame.DOScale(Vector3.one, windowDuration)
            .SetEase(openEase)
            .SetUpdate(true);
    }

    public void CloseSettings()
    {
        overlayDimmer.DOKill();
        popupFrame.DOKill();

        // Fade out dimmer
        overlayDimmer.DOFade(0f, dimmerDuration).SetUpdate(true);

        // Scale down frame and disable objects when done
        popupFrame.DOScale(Vector3.zero, windowDuration)
            .SetEase(closeEase)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                overlayDimmer.gameObject.SetActive(false);
                popupFrame.gameObject.SetActive(false);
            });
    }
}