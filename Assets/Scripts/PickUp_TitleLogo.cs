using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class PickUp_TitleLogo : MonoBehaviour
{
    [SerializeField] private QuanLy_ChiSo QL_ChiSo;
    [SerializeField] private GameObject[] InMain;

    [SerializeField] private RectTransform All_ThreeCircle;
    [SerializeField] private RectTransform Point_Target;
    [SerializeField] private RectTransform Point_Rotation;
    [SerializeField] private RectTransform[] ButtonInScene;
    [SerializeField] private GameObject[] contentInScn;
    public GameObject Swipe_button;
    public RawImage BKG_1;
    public RawImage BKG_2;
    public RawImage BKG_3;

    private Vector3 def_pos;
    private Vector3 def_Scale;
    private float fadeDuration = 0.5f;
    private float moveScaleDuration = 0.5f;
    private float rotationSpeed = 300f;
    private float scaleDuration = 1f;
    private float scaleFactor = 1.5f;
    private float minDistanceThreshold = 0.4f;
    private Coroutine animationCoroutine;
    private bool isAnimating = false;

     void OnDisable()
    {

        foreach (var im in ButtonInScene)
        {
            if (im.localScale.z > 0.9745742f)
            {
                PickOut();
                break;
            }

        }
    }
    void Awake()
    {
        if (All_ThreeCircle != null)
        {
            def_pos = All_ThreeCircle.anchoredPosition;
            def_Scale = All_ThreeCircle.localScale;
        }
    }

    void Start()
    {
        if (QL_ChiSo == null || InMain == null || InMain.Length == 0 || BKG_1 == null || BKG_2 == null || BKG_3 == null ||
            All_ThreeCircle == null || Point_Target == null || Point_Rotation == null || ButtonInScene == null ||
            ButtonInScene.Length == 0 || contentInScn == null || contentInScn.Length == 0 || Swipe_button == null)
        {
            return;
        }
    }
    void Update()
    {
       
        foreach (var im in ButtonInScene)
        {
            if (im.localScale.z > 0.9745742f)
            {
                im.GetComponent<Button>().interactable = false;
            }
            else
            {
                im.GetComponent<Button>().interactable = true;
            }
        }
    }
    public void OnButtonClick(RectTransform rect_button)
    {
        GameObject content = rect_button.gameObject.name == "Masterise_Home" ? contentInScn[0]
            : rect_button.gameObject.name == "Masterise_Property" ? contentInScn[1]
            : rect_button.gameObject.name == "Masterise_Hostapitality" ? contentInScn[2] : null;

        if (rect_button.localScale.z > 0.9745742f) return;
        if (rect_button == null || content == null || isAnimating) return;

        if (animationCoroutine != null) StopCoroutine(animationCoroutine);
        animationCoroutine = StartCoroutine(AnimationSequence(rect_button, content));
    }

    public void OnReScale(RectTransform button_Call, GameObject content)
    {
        if (ButtonInScene == null || ButtonInScene.Length == 0 || contentInScn == null || contentInScn.Length == 0)
        {
            return;
        }

        // Thu nhỏ các button khác
        foreach (RectTransform b in ButtonInScene)
        {
            if (b == button_Call || b == null) continue;
            if (b.localScale.x > 0.9745742f)
            {
                Vector3 targetScale = new Vector3(0.9745742f, 0.9745742f, 0.9745742f);
                Sequence scaleSequence = DOTween.Sequence();
                scaleSequence.Append(b.DOScale(targetScale, scaleDuration).SetEase(Ease.OutCubic));
            }
        }

        // Fade-out và tắt các content khác
        Sequence contentSequence = DOTween.Sequence();
        foreach (GameObject obj in contentInScn)
        {
            if (obj == content || obj == null) continue;
            CanvasGroup canvasGroup = obj.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                contentSequence.Join(canvasGroup.DOFade(0f, 1f).SetEase(Ease.OutCubic)
                    .OnComplete(() =>
                    {
                        obj.SetActive(false);
                        canvasGroup.alpha = 1f;
                    }));
            }
            else
            {
                obj.SetActive(false);
            }
        }
        contentSequence.Play();
    }

    public void PickOut()
    {
        if (isAnimating) return;

        // Đặt QL_ChiSo.speedXoay = 2.5f
        if (QL_ChiSo != null)
        {
            QL_ChiSo.speedXoay = 2.5f;
        }

        // Tạo Sequence để chạy các animation
        Sequence pickOutSequence = DOTween.Sequence();

        // Fade-out và tắt tất cả contentInScn trong 0.5s
        if (contentInScn != null && contentInScn.Length > 0)
        {
            foreach (GameObject obj in contentInScn)
            {
                if (obj == null) continue;
                CanvasGroup canvasGroup = obj.GetComponent<CanvasGroup>();
                if (canvasGroup != null)
                {
                    pickOutSequence.Join(canvasGroup.DOFade(0f, 0.5f).SetEase(Ease.OutCubic)
                        .OnComplete(() =>
                        {
                            obj.SetActive(false);
                            canvasGroup.alpha = 1f;
                        }));
                }
                else
                {
                    obj.SetActive(false);
                }
            }
        }

      

        if (Swipe_button != null)
        {
            Image swipeButtonImage = Swipe_button.GetComponent<Image>();
            if (swipeButtonImage != null)
            {
                pickOutSequence.Join(swipeButtonImage.DOFade(0f, 0.5f).SetEase(Ease.OutCubic)
                    .OnComplete(() => Swipe_button.SetActive(false)));
            }
            else
            {
                Swipe_button.SetActive(false);
            }
        }

        // Fade-out BKG_1, BKG_2, BKG_3 trong 0.5s
        if (BKG_1 != null)
        {
            pickOutSequence.Join(BKG_1.DOFade(0f, 0.5f).SetEase(Ease.OutCubic)
                .OnComplete(() => BKG_1.gameObject.SetActive(false)));
        }
        if (BKG_2 != null)
        {
            pickOutSequence.Join(BKG_2.DOFade(0f, 0.5f).SetEase(Ease.OutCubic)
                .OnComplete(() => BKG_2.gameObject.SetActive(false)));
        }
        if (BKG_3 != null)
        {
            pickOutSequence.Join(BKG_3.DOFade(0f, 0.5f).SetEase(Ease.OutCubic)
                .OnComplete(() => BKG_3.gameObject.SetActive(false)));
        }

        // Thu nhỏ tất cả ButtonInScene về (0.9745742f, 0.9745742f, 0.9745742f) và fade-in
        if (ButtonInScene != null && ButtonInScene.Length > 0)
        {
            foreach (RectTransform b in ButtonInScene)
            {
                if (b == null) continue;
                if (b.localScale.x != 0.9745742f)
                {
                    Vector3 targetScale = new Vector3(0.9745742f, 0.9745742f, 0.9745742f);
                    pickOutSequence.Join(b.DOScale(targetScale, scaleDuration).SetEase(Ease.OutCubic));
                }
                Image buttonImage = b.GetComponent<Image>();
                Image buttonImage2 = b.GetComponent<RectTransform>().GetChild(0).GetComponent<Image>();
                if (buttonImage != null)
                {
                    pickOutSequence.Join(buttonImage.DOFade(1f, fadeDuration).SetEase(Ease.OutCubic));
                }
                if (buttonImage2 != null)
                {
                    pickOutSequence.Join(buttonImage2.DOFade(1f, fadeDuration).SetEase(Ease.OutCubic));
                }
            }
        }

        // Di chuyển và scale All_ThreeCircle về def_pos, def_Scale
        if (All_ThreeCircle != null)
        {
            pickOutSequence.Join(All_ThreeCircle.DOAnchorPos(def_pos, moveScaleDuration).SetEase(Ease.OutCubic));
            pickOutSequence.Join(All_ThreeCircle.DOScale(def_Scale, moveScaleDuration).SetEase(Ease.OutCubic));
        }

        // Fade-in các đối tượng trong InMain
        if (InMain != null && InMain.Length > 0)
        {
            foreach (GameObject obj in InMain)
            {
                if (obj == null) continue;
                Image image = obj.GetComponent<Image>();
                TMP_Text tmpText = obj.GetComponent<TMP_Text>();
                if (image != null)
                {
                    image.color = new Color(image.color.r, image.color.g, image.color.b, 0f);
                    pickOutSequence.Join(image.DOFade(1f, 1f).SetEase(Ease.OutCubic));
                }
                else if (tmpText != null)
                {
                    tmpText.color = new Color(tmpText.color.r, tmpText.color.g, tmpText.color.b, 0f);
                    pickOutSequence.Join(tmpText.DOFade(1f, 1f).SetEase(Ease.OutCubic));
                }
            }
        }

        // Phát Sequence
        pickOutSequence.Play();

        
    }

    private IEnumerator AnimationSequence(RectTransform rect_button, GameObject content)
    {
        isAnimating = true;

        // Bước 1: Gọi QuanTinhXoay_Effect và đợi hoàn tất
        if (QL_ChiSo != null)
        {
            QL_ChiSo.QuanTinhXoay_Effect();
        }

        // Thu nhỏ các button khác và fade-out content
        OnReScale(rect_button, content);

        // Bước 2: Fade-out InMain, các ButtonInScene (trừ rect_button), đồng thời di chuyển/scale/xoay All_ThreeCircle
        Sequence animationSequence = DOTween.Sequence();

        // Fade-out các đối tượng trong InMain
        if (InMain != null && InMain.Length > 0)
        {
            foreach (GameObject obj in InMain)
            {
                if (obj == null) continue;
                Image image = obj.GetComponent<Image>();
                TMP_Text tmpText = obj.GetComponent<TMP_Text>();
                if (image != null)
                {
                    animationSequence.Join(image.DOFade(0f, fadeDuration).SetEase(Ease.OutCubic));
                }
                else if (tmpText != null)
                {
                    animationSequence.Join(tmpText.DOFade(0f, fadeDuration).SetEase(Ease.OutCubic));
                }
            }
        }

        // Fade-out các ButtonInScene (trừ rect_button)
        if (ButtonInScene != null && ButtonInScene.Length > 0)
        {
            foreach (RectTransform b in ButtonInScene)
            {
                if (b == rect_button || b == null) continue;
                Image buttonImage = b.GetComponent<Image>();
                Image buttonImage2 = b.GetComponent<RectTransform>().GetChild(0).GetComponent<Image>();
                if (buttonImage != null)
                {
                    animationSequence.Join(buttonImage.DOFade(0f, fadeDuration).SetEase(Ease.OutCubic));
                }
                if (buttonImage2 != null)
                {
                    animationSequence.Join(buttonImage2.DOFade(0f, fadeDuration).SetEase(Ease.OutCubic));
                }
            }
        }

        // Di chuyển và scale All_ThreeCircle
        if (All_ThreeCircle != null && Point_Target != null && Point_Rotation != null)
        {
            Vector2 targetPosition = Point_Target.anchoredPosition;
            Vector3 targetScale = Point_Target.localScale;
            animationSequence.Join(All_ThreeCircle.DOAnchorPos(targetPosition, moveScaleDuration).SetEase(Ease.OutCubic));
            animationSequence.Join(All_ThreeCircle.DOScale(targetScale, moveScaleDuration).SetEase(Ease.OutCubic));
        }

        // Bắt đầu xoay All_ThreeCircle
        Coroutine rotationCoroutine = StartCoroutine(RotateAllThreeCircle(rect_button));
        yield return animationSequence.WaitForCompletion();

        // Đợi xoay hoàn tất
        yield return rotationCoroutine;

        // Bật menu_button và Swipe_button với fade-in từ 0 lên 1 trong 0.5s
      

        if (Swipe_button != null)
        {
            Image swipeButtonImage = Swipe_button.GetComponent<Image>();
            if (swipeButtonImage != null)
            {
                swipeButtonImage.color = new Color(swipeButtonImage.color.r, swipeButtonImage.color.g, swipeButtonImage.color.b, 0f);
                Swipe_button.SetActive(true);
                swipeButtonImage.DOFade(1f, 0.5f).SetEase(Ease.OutCubic);
            }
            else
            {
                Swipe_button.SetActive(true);
            }
        }

        // Bật và fade-in BKG tương ứng với rect_button
        if (rect_button != null)
        {
            Sequence bkgSequence = DOTween.Sequence();
            if (rect_button.gameObject.name == "Masterise_Home" && BKG_1 != null)
            {
                BKG_1.gameObject.SetActive(true);
                BKG_1.color = new Color(BKG_1.color.r, BKG_1.color.g, BKG_1.color.b, 0f);
                bkgSequence.Join(BKG_1.DOFade(1f, 0.5f).SetEase(Ease.OutCubic));
            }
            else if (rect_button.gameObject.name == "Masterise_Property" && BKG_2 != null)
            {
                BKG_2.gameObject.SetActive(true);
                BKG_2.color = new Color(BKG_2.color.r, BKG_2.color.g, BKG_2.color.b, 0f);
                bkgSequence.Join(BKG_2.DOFade(1f, 0.5f).SetEase(Ease.OutCubic));
            }
            else if (rect_button.gameObject.name == "Masterise_Hostapitality" && BKG_3 != null)
            {
                BKG_3.gameObject.SetActive(true);
                BKG_3.color = new Color(BKG_3.color.r, BKG_3.color.g, BKG_3.color.b, 0f);
                bkgSequence.Join(BKG_3.DOFade(1f, 0.5f).SetEase(Ease.OutCubic));
            }
            bkgSequence.Play();
        }

        // Bước 3: Scale rect_button lên 1.5 lần
        if (rect_button != null)
        {
            Vector3 startScale = rect_button.localScale;
            Vector3 targetScale = startScale * scaleFactor;
            Sequence scaleSequence = DOTween.Sequence();
            scaleSequence.Append(rect_button.DOScale(targetScale, scaleDuration).SetEase(Ease.OutCubic));
            yield return scaleSequence.WaitForCompletion();
            rect_button.localScale = targetScale;

            if (content != null)
            {
                content.SetActive(true);
            }
        }

        isAnimating = false;
    }

    private IEnumerator RotateAllThreeCircle(RectTransform rect_button)
    {
        if (All_ThreeCircle == null || Point_Rotation == null || rect_button == null)
        {
            yield break;
        }

        float rotationDirection = rect_button.position.y > Point_Rotation.position.y ? -1f : 1f;
        while (true)
        {
            float distance = Vector2.Distance(rect_button.position, Point_Rotation.position);
            if (distance <= minDistanceThreshold)
            {
                break;
            }

            float speedMultiplier = Mathf.Clamp01(distance / 10f);
            float deltaRotation = rotationSpeed * speedMultiplier * rotationDirection * Time.deltaTime;
            All_ThreeCircle.Rotate(0f, 0f, deltaRotation);
            yield return new WaitForEndOfFrame();
        }
    }
}