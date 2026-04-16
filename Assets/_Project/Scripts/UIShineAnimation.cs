using UnityEngine;
using DG.Tweening;


public class UIShineAnimation : MonoBehaviour
{
    [Header("UI Reference")]
    // Drag your "Shine_Effect" object here
    [SerializeField] private RectTransform shineEffect;

    [Header("Animation Settings")]
    [SerializeField] private float startPosX = -100f;
    [SerializeField] private float endPosX = 100f;
    [SerializeField] private float duration = 0.8f;
    [SerializeField] private float delayBetweenShines = 3f;

    private void Start()
    {
        StartShineLoop();
    }

    private void StartShineLoop()
    {
        if (shineEffect == null) return;

        // Reset position before starting
        shineEffect.anchoredPosition = new Vector2(startPosX, shineEffect.anchoredPosition.y);

        // Sequence: Move -> Delay -> Repeat
        DOTween.Sequence()
            .Append(shineEffect.DOAnchorPosX(endPosX, duration).SetEase(Ease.Linear))
            .AppendInterval(delayBetweenShines)
            .SetLoops(-1)
            .SetUpdate(true);
    }
}