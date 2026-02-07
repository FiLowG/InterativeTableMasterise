using System.Collections;
using UnityEngine;
using UnityEngine.UI; // Cần cho CanvasGroup
using DG.Tweening;

public class GiaTri_Content_Resize : MonoBehaviour
{
    private static float waitPull_logo = 0.5f;
    private static float waitPull_line = 0.5f;
    private static float waitPull_title = 0.5f;
    private static float waitPull_content_2 = 0.5f;
    private static float waitPull_content_3 = 0.5f;
    private static float slideSpeed = 1f;
    public GameObject PanelAnti;
    [SerializeField] private float initialDelay = 0.5f;
    [SerializeField] private RectTransform logo;
    [SerializeField] private RectTransform line;
    [SerializeField] private RectTransform content_1; // title
    [SerializeField] private RectTransform content_2; // Nullable
    [SerializeField] private RectTransform content_3; // Nullable
    private static CanvasGroup this_All;
    private Vector2 logoStartPos;
    private Vector2 lineStartPos;
    private Vector2 content1StartPos;
    private Vector2? content2StartPos;
    private Vector2? content3StartPos;
    private bool isPulling = false;

    void Start()
    {
        this_All = GetComponent<RectTransform>().parent.GetComponent<CanvasGroup>();
        if (this_All == null)
        {
            Debug.LogError("this_All (CanvasGroup) không tìm thấy trên parent GameObject!", gameObject);
        }
    }

    void OnEnable()
    {
        // Kiểm tra null
        if (content_1 == null)
        {
            Debug.LogError("Content_1 (title) chưa được gán trong Inspector!", gameObject);
            return;
        }
        if (logo == null)
        {
            Debug.LogWarning("Logo chưa được gán trong Inspector, sẽ bỏ qua animation của logo!", gameObject);
        }
        if (line == null)
        {
            Debug.LogWarning("Line chưa được gán trong Inspector, sẽ bỏ qua animation của line!", gameObject);
        }
        if (content_2 == null)
        {
            Debug.LogWarning("Content_2 chưa được gán trong Inspector!", gameObject);
        }
        if (content_3 == null)
        {
            Debug.LogWarning("Content_3 chưa được gán trong Inspector!", gameObject);
        }
        if (PanelAnti == null)
        {
            Debug.LogWarning("PanelAnti chưa được gán trong Inspector!", gameObject);
        }

        // Đặt alpha = 0 và fade-in trong 1 giây
        if (this_All != null)
        {
            this_All.alpha = 0f;
            this_All.DOFade(1f, 1f).SetEase(Ease.OutCubic)
                .OnStart(() => Debug.Log("Started fading this_All to alpha = 1", gameObject))
                .OnComplete(() => Debug.Log("Completed fading this_All to alpha = 1", gameObject));
        }

        // Lưu vị trí gốc
        logoStartPos = logo != null ? logo.anchoredPosition : Vector2.zero;
        lineStartPos = line != null ? line.anchoredPosition : Vector2.zero;
        content1StartPos = content_1.anchoredPosition;
        content2StartPos = content_2 != null ? content_2.anchoredPosition : null;
        content3StartPos = content_3 != null ? content_3.anchoredPosition : null;

        // Dịch chuyển sang trái để ẩn
        if (logo != null)
        {
            Vector2 logoPos = logo.anchoredPosition;
            logoPos.x -= logo.sizeDelta.x;
            logo.anchoredPosition = logoPos;
        }
        if (line != null)
        {
            Vector2 linePos = line.anchoredPosition;
            linePos.x -= line.sizeDelta.x;
            line.anchoredPosition = linePos;
        }
        if (content_1 != null)
        {
            Vector2 content1Pos = content_1.anchoredPosition;
            content1Pos.x -= content_1.sizeDelta.x;
            content_1.anchoredPosition = content1Pos;
        }
        if (content_2 != null)
        {
            Vector2 content2Pos = content_2.anchoredPosition;
            content2Pos.x -= content_2.sizeDelta.x;
            content_2.anchoredPosition = content2Pos;
        }
        if (content_3 != null)
        {
            Vector2 content3Pos = content_3.anchoredPosition;
            content3Pos.x -= content_3.sizeDelta.x;
            content_3.anchoredPosition = content3Pos;
        }

        // Bắt đầu coroutine để kéo các phần tử
        StartCoroutine(PullElements());
    }

    void Update()
    {
        if (isPulling && PanelAnti != null)
        {
            PanelAnti.SetActive(true);
        }
        else if (!isPulling && PanelAnti != null)
        {
            PanelAnti.SetActive(false);
        }
    }

    private IEnumerator PullElements()
    {
        isPulling = true;
        yield return new WaitForSeconds(initialDelay);
        Debug.Log($"Started pulling elements after initialDelay of {initialDelay}s", gameObject);

        // Kéo logo (nếu có)
        if (logo != null)
        {
            yield return new WaitForSeconds(waitPull_logo);
            logo.DOAnchorPos(logoStartPos, slideSpeed)
                .SetEase(Ease.OutCubic);
            Debug.Log($"Pulled logo to {logoStartPos}", logo.gameObject);
        }

        // Kéo line (nếu có)
        if (line != null)
        {
            yield return new WaitForSeconds(waitPull_line);
            line.DOAnchorPos(lineStartPos, slideSpeed)
                .SetEase(Ease.OutCubic);
            Debug.Log($"Pulled line to {lineStartPos}", line.gameObject);
        }

        // Kéo content_1 (title)
        if (content_1 != null)
        {
            float waitTime = (logo != null || line != null) ? waitPull_title : 0f;
            yield return new WaitForSeconds(waitTime);
            content_1.DOAnchorPos(content1StartPos, slideSpeed)
                .SetEase(Ease.OutCubic);
            Debug.Log($"Pulled content_1 (title) to {content1StartPos}", content_1.gameObject);
        }

        // Kéo content_2 (nếu có)
        if (content_2 != null && content2StartPos.HasValue)
        {
            yield return new WaitForSeconds(waitPull_content_2);
            content_2.DOAnchorPos(content2StartPos.Value, slideSpeed)
                .SetEase(Ease.OutCubic);
            Debug.Log($"Pulled content_2 to {content2StartPos.Value}", content_2.gameObject);
        }

        // Kéo content_3 (nếu có)
        if (content_3 != null && content3StartPos.HasValue)
        {
            yield return new WaitForSeconds(waitPull_content_3);
            content_3.DOAnchorPos(content3StartPos.Value, slideSpeed)
                .SetEase(Ease.OutCubic)
                .OnComplete(() =>
                {
                    Debug.Log($"Completed pulling content_3 to {content3StartPos.Value}", content_3.gameObject);
                });
        }

        isPulling = false;
    }

    void OnDisable()
    {
        if (this_All != null)
        {
            this_All.DOFade(0f, 1f).SetEase(Ease.OutCubic)
                .OnStart(() => Debug.Log("Started fading this_All to alpha = 0", gameObject))
                .OnComplete(() => Debug.Log("Completed fading this_All to alpha = 0", gameObject));
        }
    }
}