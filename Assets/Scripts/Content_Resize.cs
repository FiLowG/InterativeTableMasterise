using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class Content_Resize : MonoBehaviour
{
    private AntiMultiClicker animulTi;
    public QuanLy_ChiSo quanLyChiSo;
    private CanvasGroup this_All;
    [SerializeField] private RectTransform line;
    [SerializeField] private RectTransform content_1;
    [SerializeField] private RectTransform content_2; // Nullable
    [SerializeField] private RectTransform content_3; // Nullable
    public CanvasGroup after_Show;

    private Vector2 lineStartPos;
    private Vector2 content1StartPos;
    private Vector2? content2StartPos;
    private Vector2? content3StartPos;

    void Start()
    {
        // Lấy CanvasGroup nếu chưa gán
        if (this_All == null)
        {
            this_All = GetComponent<RectTransform>().parent.GetComponent<CanvasGroup>();
            if (this_All == null)
            {
                Debug.LogError("this_All (CanvasGroup) chưa được gán và không tìm thấy trên parent GameObject!", gameObject);
            }
        }

        if (quanLyChiSo != null)
        {
            animulTi = quanLyChiSo.gameObject.GetComponent<AntiMultiClicker>();
        }
    }

    void OnEnable()
    {
        // Kiểm tra null
        if (quanLyChiSo == null)
        {
            Debug.LogError("QuanLy_ChiSo chưa được gán trong Inspector!", gameObject);
            return;
        }
        if (content_1 == null)
        {
            Debug.LogError("Content_1 chưa được gán trong Inspector!", gameObject);
            return;
        }
        if (line == null)
        {
            Debug.LogWarning("Line chưa được gán trong Inspector, sẽ bỏ qua animation của line!", gameObject);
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
        lineStartPos = line != null ? line.anchoredPosition : Vector2.zero;
        content1StartPos = content_1.anchoredPosition;
        content2StartPos = content_2 != null ? content_2.anchoredPosition : null;
        content3StartPos = content_3 != null ? content_3.anchoredPosition : null;

        // Dịch chuyển sang trái để ẩn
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

    private IEnumerator PullElements()
    {
        // Nếu line không null, kéo line trước
        if (line != null)
        {
            yield return new WaitForSeconds(quanLyChiSo.waitPull_line);
            line.DOAnchorPos(lineStartPos, quanLyChiSo.slideSpeed)
                .SetEase(Ease.OutCubic);
            Debug.Log($"Pulled line to {lineStartPos}", line.gameObject);
        }
        else
        {
            Debug.Log($"Skipped pulling line (line is null), proceeding with contents", gameObject);
        }

        // Kéo content_1
        if (content_1 != null)
        {
            float waitTime = line != null ? quanLyChiSo.waitPull_content_1 : 0f;
            yield return new WaitForSeconds(waitTime);
            content_1.DOAnchorPos(content1StartPos, quanLyChiSo.slideSpeed)
                .SetEase(Ease.OutCubic);
            Debug.Log($"Pulled content_1 to {content1StartPos}", content_1.gameObject);
        }

        // Kéo content_2 (nếu có)
        if (content_2 != null && content2StartPos.HasValue)
        {
            yield return new WaitForSeconds(quanLyChiSo.waitPull_content_2);
            content_2.DOAnchorPos(content2StartPos.Value, quanLyChiSo.slideSpeed)
                .SetEase(Ease.OutCubic);
            Debug.Log($"Pulled content_2 to {content2StartPos.Value}", content_2.gameObject);
        }

        // Kéo content_3 (nếu có) và fade-in after_Show sau khi hoàn tất
        if (content_3 != null && content3StartPos.HasValue)
        {
            yield return new WaitForSeconds(quanLyChiSo.waitPull_content_3);
            content_3.DOAnchorPos(content3StartPos.Value, quanLyChiSo.slideSpeed)
                .SetEase(Ease.OutCubic)
                .OnComplete(() =>
                {
                    Debug.Log($"Completed pulling content_3 to {content3StartPos.Value}", content_3.gameObject);
                    // Fade-in after_Show sau khi content_3 hoàn tất
                    if (after_Show != null)
                    {
                        if (after_Show.gameObject != null)
                        {
                            after_Show.gameObject.SetActive(true);
                            after_Show.alpha = 0f;
                            after_Show.DOFade(1f, 0.5f).SetEase(Ease.OutCubic)
                                .OnStart(() => Debug.Log($"Started fading {after_Show.name} to alpha = 1", after_Show.gameObject))
                                .OnComplete(() => Debug.Log($"Completed fading {after_Show.name} to alpha = 1", after_Show.gameObject));
                        }
                        else
                        {
                            Debug.LogWarning($"after_Show GameObject is null!", gameObject);
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"after_Show CanvasGroup is null!", gameObject);
                    }
                });
        }
        else
        {
            // Nếu content_3 null, fade-in after_Show sau content_2 (hoặc content_1)
            if (content_2 != null && content2StartPos.HasValue)
            {
                yield return new WaitForSeconds(quanLyChiSo.waitPull_content_2);
                if (after_Show != null)
                {
                    if (after_Show.gameObject != null)
                    {
                        after_Show.gameObject.SetActive(true);
                        after_Show.alpha = 0f;
                        after_Show.DOFade(1f, 0.5f).SetEase(Ease.OutCubic)
                            .OnStart(() => Debug.Log($"Started fading {after_Show.name} to alpha = 1", after_Show.gameObject))
                            .OnComplete(() => Debug.Log($"Completed fading {after_Show.name} to alpha = 1", after_Show.gameObject));
                    }
                    else
                    {
                        Debug.LogWarning($"after_Show GameObject is null!", gameObject);
                    }
                }
                else
                {
                    Debug.LogWarning($"after_Show CanvasGroup is null!", gameObject);
                }
            }
            else
            {
                // Nếu cả content_3 và content_2 null, fade-in after_Show sau content_1
                float waitTime = line != null ? quanLyChiSo.waitPull_content_1 : 0f;
                yield return new WaitForSeconds(waitTime);
                if (after_Show != null)
                {
                    if (after_Show.gameObject != null)
                    {
                        after_Show.gameObject.SetActive(true);
                        after_Show.alpha = 0f;
                        after_Show.DOFade(1f, 0.5f).SetEase(Ease.OutCubic)
                            .OnStart(() => Debug.Log($"Started fading {after_Show.name} to alpha = 1", after_Show.gameObject))
                            .OnComplete(() => Debug.Log($"Completed fading {after_Show.name} to alpha = 1", after_Show.gameObject));
                    }
                    else
                    {
                        Debug.LogWarning($"after_Show GameObject is null!", gameObject);
                    }
                }
                else
                {
                    Debug.LogWarning($"after_Show CanvasGroup is null!", gameObject);
                }
            }
        }
    }

    void OnDisable()
    {
        if (this_All != null)
        {
            this_All.DOFade(0f, 1f).SetEase(Ease.OutCubic)
                .OnStart(() => Debug.Log("Started fading this_All to alpha = 0", gameObject))
                .OnComplete(() => Debug.Log("Completed fading this_All to alpha = 0", gameObject));
        }
        else
        {
            Debug.LogWarning("this_All is null, cannot fade in OnDisable!", gameObject);
        }
    }
}