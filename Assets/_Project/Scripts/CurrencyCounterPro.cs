using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class CurrencyControllerPro : MonoBehaviour
{
    [Header("UI Component Links")]
    [Tooltip("Main text display for the currency amount")]
    public TextMeshProUGUI countText;
    [Tooltip("The icon that will pulse during animation")]
    public RectTransform iconTransform;
    [Tooltip("The entire bar/container for the bounce effect")]
    public RectTransform mainContainer;
    [Tooltip("Particle effect triggered on value change")]
    public ParticleSystem clickParticles;
    [Tooltip("The shine/glare effect image")]
    public Image shineImage;

    [Header("Values")]
    [SerializeField] private int _currentValue = 0;

    [Header("Animation Settings")]
    public float countDuration = 1.0f;     // Duration of the counting animation
    public float idleInterval = 5.0f;      // Seconds between idle shine animations
    public float clickScaleDown = 0.9f;    // Scale multiplier for the click bounce
    public float rapidPulseScale = 1.15f;  // Max scale for the icon pulse
    public int particlesPerBeat = 5;       // Number of particles emitted per pulse

    private bool _isAnimating = false;
    private Vector3 _originalMainScale;
    private Vector3 _originalIconScale;
    private Coroutine _idleCoroutine;

    private void OnEnable()
    {
        // Restart the idle shine cycle every time the object is enabled
        if (_idleCoroutine != null) StopCoroutine(_idleCoroutine);
        _idleCoroutine = StartCoroutine(IdleRoutine());
    }

    void Start()
    {
        // Save initial scales for clean resets
        _originalMainScale = mainContainer.localScale;
        _originalIconScale = iconTransform.localScale;

        // Initialize text with formatted value
        UpdateTextDisplay(_currentValue);

        if (shineImage != null) shineImage.gameObject.SetActive(false);
        // Routine is now managed by OnEnable
    }

    // Call this method from other scripts or Buttons to add/set currency
    public void AddCurrency(int targetValue)
    {
        if (_isAnimating || !gameObject.activeInHierarchy) return;

        bool isValueDifferent = (targetValue != _currentValue);
        // We don't use StopAllCoroutines here anymore to avoid killing the IdleManager logic
        StartCoroutine(ClickAnimationSequence(targetValue, isValueDifferent));
    }

    private IEnumerator ClickAnimationSequence(int targetValue, bool playEffects)
    {
        _isAnimating = true;

        // 1. Main Container Bounce Effect
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 20f;
            mainContainer.localScale = Vector3.Lerp(_originalMainScale, _originalMainScale * clickScaleDown, t);
            yield return null;
        }
        t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 20f;
            mainContainer.localScale = Vector3.Lerp(_originalMainScale * clickScaleDown, _originalMainScale, t);
            yield return null;
        }

        // 2. Counting and Visual Feedback
        if (playEffects)
        {
            float elapsed = 0;
            int startVal = _currentValue;
            float lastPulseWave = 0;

            while (elapsed < countDuration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / countDuration;

                // Smoothly update numbers
                _currentValue = (int)Mathf.Lerp(startVal, targetValue, progress);
                UpdateTextDisplay(_currentValue);

                // Rhythmic Icon Pulse logic
                float pulseWave = Mathf.Sin(elapsed * 20f);
                float pulseFactor = Mathf.Abs(pulseWave);
                iconTransform.localScale = _originalIconScale * (1f + pulseFactor * (rapidPulseScale - 1f));

                // Particle emission on the peak of each pulse
                if (pulseWave < 0 && lastPulseWave >= 0 && clickParticles != null)
                {
                    clickParticles.Emit(particlesPerBeat);
                }
                lastPulseWave = pulseWave;

                yield return null;
            }
        }

        // 3. Finalization
        _currentValue = targetValue;
        UpdateTextDisplay(_currentValue);
        iconTransform.localScale = _originalIconScale;
        mainContainer.localScale = _originalMainScale;

        _isAnimating = false;
    }

    // Helper to format numbers with commas (e.g., 1,234)
    private void UpdateTextDisplay(int value)
    {
        if (countText != null)
        {
            countText.text = value.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        }
    }

    private IEnumerator IdleRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(idleInterval);

            // Wait if the main click animation is playing
            if (!_isAnimating && shineImage != null)
            {
                yield return PlayShineEffect();
            }
        }
    }

    private IEnumerator PlayShineEffect()
    {
        shineImage.gameObject.SetActive(true);
        float st = 0;
        while (st < 1)
        {
            st += Time.deltaTime * 2f;
            // Move shine across the container
            shineImage.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(-100, 100, st), 0);
            yield return null;
        }
        shineImage.gameObject.SetActive(false);
    }
}