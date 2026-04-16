using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class StarsControllerPro : MonoBehaviour
{
    [Header("UI Component Links")]
    [Tooltip("Main text display for the Stars amount")]
    public TextMeshProUGUI countText;
    [Tooltip("The Star icon that will pulse during animation")]
    public RectTransform iconTransform;
    [Tooltip("The entire Stars bar for the bounce effect")]
    public RectTransform mainContainer;
    [Tooltip("Particle effect for stars (e.g., golden sparkles)")]
    public ParticleSystem clickParticles;
    [Tooltip("The shine/glare effect image")]
    public Image shineImage;

    [Header("Values")]
    [SerializeField] private int _currentValue = 0;

    [Header("Animation Settings")]
    public float countDuration = 1.0f;
    public float idleInterval = 5.0f;
    public float clickScaleDown = 0.9f;
    public float rapidPulseScale = 1.15f;
    public int particlesPerBeat = 5;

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
        _originalMainScale = mainContainer.localScale;
        _originalIconScale = iconTransform.localScale;

        UpdateTextDisplay(_currentValue);

        if (shineImage != null) shineImage.gameObject.SetActive(false);
        // Routine is now managed by OnEnable
    }

    public void AddStars(int targetValue)
    {
        if (_isAnimating || !gameObject.activeInHierarchy) return;

        bool isValueDifferent = (targetValue != _currentValue);
        StartCoroutine(ClickAnimationSequence(targetValue, isValueDifferent));
    }

    private IEnumerator ClickAnimationSequence(int targetValue, bool playEffects)
    {
        _isAnimating = true;

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 20f;
            mainContainer.localScale = Vector3.Lerp(_originalMainScale, _originalMainScale * clickScaleDown, t);
            yield return null;
        }

        if (playEffects)
        {
            float elapsed = 0;
            int startVal = _currentValue;
            float lastPulseWave = 0;

            while (elapsed < countDuration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / countDuration;

                _currentValue = (int)Mathf.Lerp(startVal, targetValue, progress);
                UpdateTextDisplay(_currentValue);

                float pulseWave = Mathf.Sin(elapsed * 20f);
                float pulseFactor = Mathf.Abs(pulseWave);
                iconTransform.localScale = _originalIconScale * (1f + pulseFactor * (rapidPulseScale - 1f));

                if (pulseWave < 0 && lastPulseWave >= 0 && clickParticles != null)
                {
                    clickParticles.Emit(particlesPerBeat);
                }
                lastPulseWave = pulseWave;

                yield return null;
            }
        }

        _currentValue = targetValue;
        UpdateTextDisplay(_currentValue);
        mainContainer.localScale = _originalMainScale;
        iconTransform.localScale = _originalIconScale;

        _isAnimating = false;
    }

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
            shineImage.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(-150, 150, st), 0);
            yield return null;
        }
        shineImage.gameObject.SetActive(false);
    }
}