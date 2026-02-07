using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class PickUp_TitleCircle : MonoBehaviour
{
    [SerializeField] private QuanLy_ChiSo QL_ChiSo;
    [SerializeField] private Image LOGO_Object;
    [SerializeField] private Image Wave_Loop_FX;
    [SerializeField] private RectTransform All_ThreeCircle;
    [SerializeField] private RectTransform Point_Target;
    [SerializeField] private RectTransform Point_Rotation;
    [SerializeField] private RectTransform[] ButtonInScene;
    [SerializeField] private GameObject[] contentInScn;
    public GameObject menu_button;
    private Vector3 def_pos;
    private Vector3 def_Scale;
    private float fadeDuration = 0.5f;
    private float moveScaleDuration = 0.5f;
    private float rotationSpeed = 300f;
    private float scaleDuration = 1f;
    private float scaleFactor = 2f;
    private float minDistanceThreshold = 0.7f;
    private Coroutine animationCoroutine;
    private bool isAnimating = false;

    void Awake()
    {
        if (All_ThreeCircle != null)
        {
            def_pos = All_ThreeCircle.anchoredPosition;
            def_Scale = All_ThreeCircle.localScale;
            Debug.Log($"Set def_pos: {def_pos}, def_Scale: {def_Scale} for All_ThreeCircle", All_ThreeCircle.gameObject);
        }
    }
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
    void Start()
    {
        if (QL_ChiSo == null) Debug.LogError("QL_ChiSo chưa được gán!", gameObject);
        if (LOGO_Object == null) Debug.LogError("LOGO_Object chưa được gán!", gameObject);
        if (Wave_Loop_FX == null) Debug.LogError("Wave_Loop_FX chưa được gán!", gameObject);
        if (All_ThreeCircle == null) Debug.LogError("All_ThreeCircle chưa được gán!", gameObject);
        if (Point_Target == null) Debug.LogError("Point_Target chưa được gán!", gameObject);
        if (Point_Rotation == null) Debug.LogError("Point_Rotation chưa được gán!", gameObject);
        if (ButtonInScene == null || ButtonInScene.Length == 0) Debug.LogError("ButtonInScene chưa được gán hoặc rỗng!", gameObject);
        if (contentInScn == null || contentInScn.Length == 0) Debug.LogError("contentInScn chưa được gán hoặc rỗng!", gameObject);
        if (menu_button == null) Debug.LogError("menu_button chưa được gán!", gameObject);
    }

     void Update()
    {

    }
    public void OnButtonClick(RectTransform rect_button)
    {
        GameObject content = rect_button.gameObject.name == "GiaTri" ? contentInScn[0]
            : rect_button.gameObject.name == "SuMenh" ? contentInScn[1]
            : rect_button.gameObject.name == "TamNhin" ? contentInScn[2] : null;

        if (rect_button.localScale.z > 0.87f) return;
        if (rect_button == null)
        {
            Debug.LogWarning("rect_button is null!", gameObject);
            return;
        }
        if (content == null)
        {
            Debug.LogWarning("content is null for button " + rect_button.gameObject.name, gameObject);
            return;
        }
        if (isAnimating)
        {
            Debug.LogWarning("Animation is already running, ignoring button click!", gameObject);
            return;
        }

        if (animationCoroutine != null) StopCoroutine(animationCoroutine);
        animationCoroutine = StartCoroutine(AnimationSequence(rect_button, content));
    }

    public void OnReScale(RectTransform button_Call, GameObject content)
    {
        if (ButtonInScene == null || ButtonInScene.Length == 0)
        {
            Debug.LogWarning("ButtonInScene is null or empty!", gameObject);
            return;
        }
        if (contentInScn == null || contentInScn.Length == 0)
        {
            Debug.LogWarning("contentInScn is null or empty!", gameObject);
            return;
        }

        // Thu nhỏ các button khác
        foreach (RectTransform b in ButtonInScene)
        {
            if (b == button_Call || b == null) continue;
            if (b.localScale.x > 0.87f)
            {
                Vector3 targetScale = new Vector3(0.87f, 0.87f, 0.87f);
                Sequence scaleSequence = DOTween.Sequence();
                scaleSequence.Append(b.DOScale(targetScale, scaleDuration).SetEase(Ease.OutCubic));
                scaleSequence.OnStart(() => Debug.Log($"Started scaling button {b.name} from {b.localScale} to {targetScale}", b.gameObject));
                scaleSequence.OnComplete(() => Debug.Log($"Completed scaling button {b.name} to {b.localScale}", b.gameObject));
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
                    .OnStart(() => Debug.Log($"Started fading content {obj.name} to alpha = 0", obj))
                    .OnComplete(() =>
                    {
                        obj.SetActive(false);
                        canvasGroup.alpha = 1f;
                        Debug.Log($"Deactivated content {obj.name} and reset alpha to 1", obj);
                    }));
            }
            else
            {
                obj.SetActive(false);
                Debug.Log($"Deactivated content {obj.name} (no CanvasGroup found)", obj);
            }
        }
        contentSequence.Play();
    }

    public void PickOut()
    {
        if (isAnimating)
        {
            Debug.LogWarning("Animation is already running, ignoring PickOut!", gameObject);
            return;
        }

        // Đặt QL_ChiSo.speedXoay = 2.5f
        if (QL_ChiSo != null)
        {
            QL_ChiSo.speedXoay = 2.5f;
            Debug.Log("Set QL_ChiSo.speedXoay to 2.5", gameObject);
        }
        else
        {
            Debug.LogWarning("QL_ChiSo is null, cannot set speedXoay!", gameObject);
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
                        .OnStart(() => Debug.Log($"Started fading content {obj.name} to alpha = 0 in PickOut", obj))
                        .OnComplete(() =>
                        {
                            obj.SetActive(false);
                            canvasGroup.alpha = 1f;
                            Debug.Log($"Deactivated content {obj.name} and reset alpha to 1 in PickOut", obj);
                        }));
                }
                else
                {
                    obj.SetActive(false);
                    Debug.Log($"Deactivated content {obj.name} (no CanvasGroup found) in PickOut", obj);
                }
            }
        }

        // Fade-out menu_button trong 0.5s
        if (menu_button != null)
        {
            Image menuButtonImage = menu_button.GetComponent<Image>();
            if (menuButtonImage != null)
            {
                pickOutSequence.Join(menuButtonImage.DOFade(0f, 0.5f).SetEase(Ease.OutCubic)
                    .OnStart(() => Debug.Log($"Started fading menu_button to alpha = 0 in PickOut", menu_button))
                    .OnComplete(() =>
                    {
                        menu_button.SetActive(false);
                        Debug.Log($"Deactivated menu_button in PickOut", menu_button);
                    }));
            }
            else
            {
                menu_button.SetActive(false);
                Debug.Log($"Deactivated menu_button (no Image component found) in PickOut", menu_button);
            }
        }

        // Thu nhỏ tất cả ButtonInScene về (0.87, 0.87, 0.87)
        if (ButtonInScene != null && ButtonInScene.Length > 0)
        {
            foreach (RectTransform b in ButtonInScene)
            {
                if (b == null) continue;
                if (b.localScale.x != 0.87f)
                {
                    Vector3 targetScale = new Vector3(0.87f, 0.87f, 0.87f);
                    pickOutSequence.Join(b.DOScale(targetScale, scaleDuration).SetEase(Ease.OutCubic)
                        .OnStart(() => Debug.Log($"Started scaling button {b.name} from {b.localScale} to {targetScale} in PickOut", b.gameObject))
                        .OnComplete(() => Debug.Log($"Completed scaling button {b.name} to {b.localScale} in PickOut", b.gameObject)));
                }
            }
        }

        // Di chuyển và scale All_ThreeCircle về def_pos, def_Scale
        if (All_ThreeCircle != null)
        {
            pickOutSequence.Join(All_ThreeCircle.DOAnchorPos(def_pos, moveScaleDuration).SetEase(Ease.OutCubic));
            pickOutSequence.Join(All_ThreeCircle.DOScale(def_Scale, moveScaleDuration).SetEase(Ease.OutCubic)
                .OnStart(() => Debug.Log($"Started moving All_ThreeCircle to {def_pos} and scaling to {def_Scale} in PickOut", All_ThreeCircle.gameObject))
                .OnComplete(() => Debug.Log($"Completed moving All_ThreeCircle to {All_ThreeCircle.anchoredPosition} and scaling to {All_ThreeCircle.localScale} in PickOut", All_ThreeCircle.gameObject)));
        }

        // Sau khi All_ThreeCircle hoàn tất, fade-in Wave_Loop_FX và LOGO_Object
        if (Wave_Loop_FX != null && LOGO_Object != null)
        {
            Wave_Loop_FX.color = new Color(Wave_Loop_FX.color.r, Wave_Loop_FX.color.g, Wave_Loop_FX.color.b, 0f);
            LOGO_Object.color = new Color(LOGO_Object.color.r, LOGO_Object.color.g, LOGO_Object.color.b, 0f);
            pickOutSequence.Append(Wave_Loop_FX.DOFade(1f, 1f).SetEase(Ease.OutCubic)
                .OnStart(() => Debug.Log("Started fading Wave_Loop_FX to alpha = 1 in PickOut", Wave_Loop_FX.gameObject)));
            pickOutSequence.Join(LOGO_Object.DOFade(1f, 1f).SetEase(Ease.OutCubic)
                .OnStart(() => Debug.Log("Started fading LOGO_Object to alpha = 1 in PickOut", LOGO_Object.gameObject))
                .OnComplete(() => Debug.Log("Completed fading Wave_Loop_FX and LOGO_Object to alpha = 1 in PickOut", gameObject)));
        }

        // Phát Sequence
        pickOutSequence.Play();
    }

    private IEnumerator AnimationSequence(RectTransform rect_button, GameObject content)
    {
        isAnimating = true;

        // Bước 1: Gọi QuanTinhXoay_Effect và thu nhỏ các button khác
        if (QL_ChiSo != null)
        {
            QL_ChiSo.QuanTinhXoay_Effect();
            Debug.Log("Called QL_ChiSo.QuanTinhXoay_Effect", gameObject);
        }
        else
        {
            Debug.LogWarning("QL_ChiSo is null, skipping QuanTinhXoay_Effect!", gameObject);
        }
        OnReScale(rect_button, content); // Thu nhỏ các button và fade-out content khác

        // Bước 2: Làm mờ LOGO_Object và Wave_Loop_FX
        if (LOGO_Object != null && Wave_Loop_FX != null)
        {
            Sequence fadeSequence = DOTween.Sequence();
            fadeSequence.Append(LOGO_Object.DOFade(0f, fadeDuration));
            fadeSequence.Join(Wave_Loop_FX.DOFade(0f, fadeDuration));
            fadeSequence.OnStart(() => Debug.Log("Started fading LOGO_Object and Wave_Loop_FX", gameObject));
            yield return fadeSequence.WaitForCompletion();
            Debug.Log($"Faded LOGO_Object and Wave_Loop_FX to alpha = 0 in {fadeDuration}s", gameObject);
        }

        // Bật menu_button với fade-in từ 0 lên 1 trong 1s
        if (menu_button != null)
        {
            Image menuButtonImage = menu_button.GetComponent<Image>();
            if (menuButtonImage != null)
            {
                menuButtonImage.color = new Color(menuButtonImage.color.r, menuButtonImage.color.g, menuButtonImage.color.b, 0f);
                menu_button.SetActive(true);
                menuButtonImage.DOFade(1f, 1f).SetEase(Ease.OutCubic)
                    .OnStart(() => Debug.Log($"Started fading menu_button to alpha = 1 in AnimationSequence", menu_button))
                    .OnComplete(() => Debug.Log($"Completed fading menu_button to alpha = 1 in AnimationSequence", menu_button));
            }
            else
            {
                menu_button.SetActive(true);
                Debug.Log($"Activated menu_button (no Image component found) in AnimationSequence", menu_button);
            }
        }

        // Bước 3: Di chuyển, scale All_ThreeCircle và xoay
        if (All_ThreeCircle != null && Point_Target != null && Point_Rotation != null)
        {
            Vector2 startPosition = All_ThreeCircle.anchoredPosition;
            Vector3 startScale = All_ThreeCircle.localScale;
            Vector3 targetScale = Point_Target.localScale;
            Vector2 targetPosition = Point_Target.anchoredPosition;

            Sequence moveScaleSequence = DOTween.Sequence();
            moveScaleSequence.Append(All_ThreeCircle.DOAnchorPos(targetPosition, moveScaleDuration).SetEase(Ease.OutCubic));
            moveScaleSequence.Join(All_ThreeCircle.DOScale(targetScale, moveScaleDuration).SetEase(Ease.OutCubic));
            moveScaleSequence.OnStart(() => Debug.Log("Started moving and scaling All_ThreeCircle", All_ThreeCircle.gameObject));
            yield return moveScaleSequence.WaitForCompletion();
            Debug.Log($"Completed moving All_ThreeCircle to position {All_ThreeCircle.anchoredPosition} and scale {All_ThreeCircle.localScale}", All_ThreeCircle.gameObject);

            float rotationDirection = rect_button.position.y > Point_Rotation.position.y ? -1f : 1f;
            while (true)
            {
                float distance = Vector2.Distance(rect_button.position, Point_Rotation.position);
                Debug.Log($"Rotation distance: {distance}");

                if (distance <= minDistanceThreshold)
                {
                    Debug.Log($"Stopped rotation, distance = {distance} <= {minDistanceThreshold}", gameObject);
                    break;
                }

                float speedMultiplier = Mathf.Clamp01(distance / 10f);
                float deltaRotation = rotationSpeed * speedMultiplier * rotationDirection * Time.deltaTime;
                All_ThreeCircle.Rotate(0f, 0f, deltaRotation);
                yield return new WaitForEndOfFrame();
                if (Time.deltaTime > 0.033f)
                {
                    Debug.LogWarning($"Low FPS detected: {1f / Time.deltaTime:F2}, may cause rotation jitter", gameObject);
                }
            }
        }

        // Bước 4: Scale rect_button và kích hoạt content
        if (rect_button != null)
        {
            Vector3 startScale = rect_button.localScale;
            Vector3 targetScale = startScale * scaleFactor;
            Sequence scaleSequence = DOTween.Sequence();
            scaleSequence.Append(rect_button.DOScale(targetScale, scaleDuration).SetEase(Ease.OutCubic));
            scaleSequence.OnStart(() => Debug.Log($"Started scaling rect_button from {startScale} to {targetScale}", rect_button.gameObject));
            scaleSequence.OnUpdate(() => Debug.Log($"Current rect_button scale: {rect_button.localScale}", rect_button.gameObject));
            yield return scaleSequence.WaitForCompletion();
            rect_button.localScale = targetScale;
            Debug.Log($"Completed scaling rect_button to {rect_button.localScale} in {scaleDuration}s", rect_button.gameObject);

            if (content != null)
            {
                content.SetActive(true);
                Debug.Log($"Activated content GameObject {content.name}", content);
            }
            else
            {
                Debug.LogWarning("content is null, cannot activate!", gameObject);
            }
        }
        
        isAnimating = false;
    }
}