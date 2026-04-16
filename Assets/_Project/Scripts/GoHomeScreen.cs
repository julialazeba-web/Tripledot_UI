using UnityEngine;
using UnityEngine.UI;
using DG.Tweening; // Essential for UI animations and delayed calls

public class GoHomeScreen : MonoBehaviour
{
    [Header("Screens to manage (Canvas Groups)")]
    [SerializeField] private CanvasGroup levelCompletedGroup;
    [SerializeField] private CanvasGroup homeGroup;

    [Header("General Animation Settings")]
    [SerializeField] private float fadeDuration = 0.25f;

    [Header("Particle Systems")]
    // Looping background particles
    [SerializeField] private ParticleSystem ambientParticles;
    // One-shot "WOW" effect particles
    [SerializeField] private ParticleSystem burstParticles;

    [Header("Burst Settings")]
    // Delay before the burst starts (e.g., 0.15s)
    [SerializeField] private float burstDelay = 0.15f;

    private void Start()
    {
        // Initialize UI state on game launch
        SetupInitialState();
    }

    // --- Public Methods for Buttons ---

    public void SwitchToHome()
    {
        FadeOut(levelCompletedGroup);
        FadeIn(homeGroup);

        // Stop ambient effect when screen is hidden
        if (ambientParticles != null)
        {
            ambientParticles.Stop();
        }

        Time.timeScale = 1f;
    }

    public void OpenLevelCompleted()
    {
        FadeOut(homeGroup);
        FadeIn(levelCompletedGroup);

        // 1. Start ambient looping particles immediately
        if (ambientParticles != null)
        {
            ambientParticles.Play();
        }

        // 2. Trigger the burst effect with a delay for better visual impact
        if (burstParticles != null)
        {
            // Using DOTween virtual delayed call to sync with UI opening
            DOVirtual.DelayedCall(burstDelay, () =>
            {
                burstParticles.Play();
            }).SetUpdate(true); // Ensures it works even if timeScale is 0
        }

        Time.timeScale = 1f;
    }

    // --- Internal Logic ---

    private void FadeIn(CanvasGroup group)
    {
        if (group == null) return;

        group.gameObject.SetActive(true);
        group.DOKill();
        group.alpha = 0f;
        group.DOFade(1f, fadeDuration).SetUpdate(true);

        group.interactable = true;
        group.blocksRaycasts = true;
    }

    private void FadeOut(CanvasGroup group)
    {
        if (group == null) return;

        group.DOKill();
        group.interactable = false;
        group.blocksRaycasts = false;

        group.DOFade(0f, fadeDuration)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                group.gameObject.SetActive(false);
            });
    }

    private void SetupInitialState()
    {
        // Ensure Home is visible and LevelCompleted is hidden on start
        if (homeGroup != null)
        {
            homeGroup.alpha = 1f;
            homeGroup.gameObject.SetActive(true);
            homeGroup.interactable = true;
            homeGroup.blocksRaycasts = true;
        }

        if (levelCompletedGroup != null)
        {
            levelCompletedGroup.alpha = 0f;
            levelCompletedGroup.gameObject.SetActive(false);
            levelCompletedGroup.interactable = false;
            levelCompletedGroup.blocksRaycasts = false;
        }
    }
}