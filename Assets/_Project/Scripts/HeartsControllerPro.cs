using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class HeartsControllerPro : MonoBehaviour
{
    [Header("UI Component Links")]
    public TextMeshProUGUI mainCountText;
    public TextMeshProUGUI iconNumberText;
    public RectTransform heartTransform;
    public RectTransform mainContainer;
    public ParticleSystem clickParticles;
    public Image shineImage;

    [Header("Values")]
    [SerializeField] private int _currentLives = 0;

    [Header("Animation Settings")]
    public float countDuration = 0.8f;
    public float clickScaleDown = 0.9f;
    public float rapidPulseScale = 1.25f;
    public int particlesPerBeat = 8;
    public float idleInterval = 5.0f;

    private bool _isAnimating = false;
    private Vector3 _originalMainScale;
    private Vector3 _originalHeartScale;
    private Coroutine _idleCoroutine; // Reference to track the routine

    private void OnEnable()
    {
        // Restart the idle shine cycle every time the screen is activated
        if (_idleCoroutine != null) StopCoroutine(_idleCoroutine);
        _idleCoroutine = StartCoroutine(IdleRoutine());
    }

    void Start()
    {
        _originalMainScale = mainContainer.localScale;
        _originalHeartScale = heartTransform.localScale;

        UpdateHeartsDisplay(_currentLives);

        if (shineImage != null) shineImage.gameObject.SetActive(false);
        // Logic moved to OnEnable to handle object re-activation
    }

    public void SetLives(int targetLives)
    {
        if (_isAnimating || !gameObject.activeInHierarchy) return;

        bool isValueChanging = (targetLives != _currentLives);
        StartCoroutine(HeartsAnimationSequence(targetLives, isValueChanging));
    }

    private IEnumerator HeartsAnimationSequence(int targetLives, bool shouldPulse)
    {
        _isAnimating = true;

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 25f;
            mainContainer.localScale = Vector3.Lerp(_originalMainScale, _originalMainScale * clickScaleDown, t);
            yield return null;
        }

        if (shouldPulse)
        {
            float elapsed = 0;
            int startVal = _currentLives;
            float lastPulseWave = 0;

            while (elapsed < countDuration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / countDuration;

                _currentLives = (int)Mathf.Lerp(startVal, targetLives, progress);
                UpdateHeartsDisplay(_currentLives);

                float pulseWave = Mathf.Sin(elapsed * 20f);
                float pulseFactor = Mathf.Abs(pulseWave);
                heartTransform.localScale = _originalHeartScale * (1f + pulseFactor * (rapidPulseScale - 1f));

                if (pulseWave < 0 && lastPulseWave >= 0 && clickParticles != null)
                    clickParticles.Emit(particlesPerBeat);

                lastPulseWave = pulseWave;
                yield return null;
            }
        }

        mainContainer.localScale = _originalMainScale;
        heartTransform.localScale = _originalHeartScale;

        _currentLives = targetLives;
        UpdateHeartsDisplay(_currentLives);
        _isAnimating = false;
    }

    private IEnumerator PlayShineEffect()
    {
        if (shineImage == null) yield break;
        shineImage.gameObject.SetActive(true);
        float st = 0;
        while (st < 1)
        {
            st += Time.deltaTime * 2.5f;
            shineImage.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(-150, 150, st), 0);
            yield return null;
        }
        shineImage.gameObject.SetActive(false);
    }

    private IEnumerator IdleRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(idleInterval);
            if (!_isAnimating) yield return PlayShineEffect();
        }
    }

    private void UpdateHeartsDisplay(int value)
    {
        if (value >= 5)
        {
            mainCountText.text = "Full";
            if (iconNumberText != null)
            {
                iconNumberText.text = "5";
                iconNumberText.gameObject.SetActive(true);
            }
        }
        else
        {
            mainCountText.text = value.ToString();
            if (iconNumberText != null) iconNumberText.gameObject.SetActive(false);
        }
    }
}