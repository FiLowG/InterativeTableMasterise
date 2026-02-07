using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PJ_Title_FadeIN : MonoBehaviour
{
    private Image title; // Image để fade (hoặc Text, tùy cấu hình)
    [SerializeField] private float speed = 1.3f; // Tốc độ fade (alpha/giây), đồng bộ với FadeOut_Awake
    private Coroutine fadeCoroutine; // Quản lý coroutine fade

    void OnEnable()
    {
        title = GetComponent<Image>();
        if (title == null)
        {
            Debug.LogError("Title (Image) chưa được gán trong Inspector!", gameObject);
            return;
        }

        // Đặt alpha về 0 khi enable, chờ Slide_DuAnTieuBieu gọi FadeIn
        SetAlpha(0f);
        Debug.Log($"Set initial alpha = 0 for title on enable", gameObject);
    }

    public void FadeIn()
    {
        if (title == null)
        {
            Debug.LogWarning("Title is null, cannot perform FadeIn!", gameObject);
            return;
        }

        // Dừng coroutine cũ nếu đang chạy
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeInCoroutine());
        Debug.Log($"Started FadeIn for title, FPS: {1f / Time.deltaTime}", gameObject);
    }

    public void SetAlpha(float value)
    {
        if (title == null)
        {
            Debug.LogWarning("Title is null, cannot set alpha!", gameObject);
            return;
        }

        Color titleColor = title.color;
        titleColor.a = Mathf.Clamp01(value);
        title.color = titleColor;
        Debug.Log($"Set title alpha to {value}", gameObject);
    }

    private IEnumerator FadeInCoroutine()
    {
        float alpha = title.color.a; // Bắt đầu từ alpha hiện tại
        while (alpha < 1f)
        {
            alpha += speed * Time.deltaTime;
            if (alpha > 1f) alpha = 1f;
            Color titleColor = title.color;
            titleColor.a = alpha;
            title.color = titleColor;
            yield return new WaitForEndOfFrame(); // Đồng bộ với FadeOut_Awake
            if (Time.deltaTime > 0.033f)
            {
                Debug.LogWarning($"Low FPS detected: {1f / Time.deltaTime:F2}, may cause alpha jitter", gameObject);
            }
        }
        Debug.Log($"Completed FadeIn, alpha = {title.color.a}, FPS: {1f / Time.deltaTime}", gameObject);
    }

    void OnDisable()
    {
        // Dừng coroutine nếu đang chạy
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        // Đặt alpha về 0 để chuẩn bị cho lần enable tiếp theo
        if (title != null)
        {
            SetAlpha(0f);
            Debug.Log("Reset title alpha to 0 on disable", gameObject);
        }
    }
}