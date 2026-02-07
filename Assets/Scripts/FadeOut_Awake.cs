using System.Collections;
using UnityEngine;

public class FadeOut_Awake : MonoBehaviour
{
    [SerializeField] private CanvasGroup All_Object; // CanvasGroup để fade
    [SerializeField] private float speedFade = 1.3f; // Tốc độ fade (alpha/giây)
    private Coroutine fadeCoroutine; // Quản lý coroutine fade

    void OnEnable()
    {
        if (All_Object == null)
        {
            Debug.LogError("All_Object (CanvasGroup) chưa được gán trong Inspector!", gameObject);
            return;
        }

        // Đặt alpha về 0 và bắt đầu fade-in
        All_Object.alpha = 0f;
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeIn());
        Debug.Log("Started FadeIn for All_Object", All_Object.gameObject);
    }

    void OnDisable()
    {
        if (All_Object == null)
        {
            Debug.LogWarning("All_Object is null, cannot perform FadeOut!", gameObject);
            return;
        }

        // Dừng coroutine nếu đang chạy
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        // Đặt alpha về 1 để chuẩn bị cho lần enable tiếp theo
        Debug.Log("Reset All_Object alpha to 1 on disable", All_Object.gameObject);
    }

    public void OnExit()
    {
        if (All_Object == null)
        {
            Debug.LogWarning("All_Object is null, cannot perform OnExit!", gameObject);
            return;
        }

        // Bắt đầu fade-out và tắt GameObject khi hoàn tất
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeOut());
        Debug.Log("Started FadeOut for OnExit", All_Object.gameObject);
    }

    private IEnumerator FadeIn()
    {
        float alpha = 0f;
        while (alpha < 1f)
        {
            alpha += speedFade * Time.deltaTime;
            if (alpha > 1f) alpha = 1f;
            All_Object.alpha = alpha;
            yield return new WaitForEndOfFrame();
        }
        Debug.Log($"Completed FadeIn, alpha = {All_Object.alpha}", All_Object.gameObject);
    }

    private IEnumerator FadeOut()
    {
        float alpha = All_Object.alpha; // Bắt đầu từ alpha hiện tại
        while (alpha > 0f)
        {
            alpha -= speedFade * Time.deltaTime;
            if (alpha < 0f) alpha = 0f;
            All_Object.alpha = alpha;
            yield return new WaitForEndOfFrame();
        }
        All_Object.gameObject.SetActive(false);
        Debug.Log($"Completed FadeOut, alpha = {All_Object.alpha}, deactivated GameObject", All_Object.gameObject);
    }
}