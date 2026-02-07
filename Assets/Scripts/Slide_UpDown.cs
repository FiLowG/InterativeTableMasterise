using UnityEngine;
using DG.Tweening;

public class Slide_UpDown : MonoBehaviour
{
    private RectTransform rectTransform;
    private Tween slideTween;
    private float moveDuration = 1f;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
        {
            Debug.LogError("RectTransform not found on " + gameObject.name, gameObject);
        }
    }

    public void SlideToY(float targetY)
    {
        if (rectTransform == null)
        {
            Debug.LogWarning("Cannot slide: RectTransform is null!", gameObject);
            return;
        }

        // Dừng tween trước đó nếu có
        if (slideTween != null && slideTween.IsActive())
        {
            slideTween.Kill();
            Debug.Log("Stopped previous slide animation on " + gameObject.name, gameObject);
        }

        // Tạo tween mới để di chuyển anchoredPosition.y
        Vector2 targetPos = new Vector2(rectTransform.anchoredPosition.x, targetY);
        slideTween = rectTransform.DOAnchorPosY(targetY, moveDuration)
            .SetEase(Ease.OutCubic)
            .OnStart(() => Debug.Log($"Started sliding {gameObject.name} to y={targetY}", gameObject))
            .OnComplete(() => Debug.Log($"Completed sliding {gameObject.name} to y={rectTransform.anchoredPosition.y}", gameObject));
    }

    void OnDestroy()
    {
        // Hủy tween khi đối tượng bị phá hủy
        if (slideTween != null && slideTween.IsActive())
        {
            slideTween.Kill();
        }
    }
}