using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using DG.Tweening;
using UnityEngine.UI;

public class Waves_FX : MonoBehaviour
{
    public RectTransform this_waves;
    internal RectTransform button_Follow;
    private Canvas allCanvas;
    private Image waveImage;
    internal float SmallToMedium;
    internal float MediumToUltra;

    private void Awake()
    {
        // Tìm Canvas có tên "All_Canvas"
        allCanvas = FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                             .FirstOrDefault(c => c.name == "All_Canvas");

        if (allCanvas != null)
        {
            // Đặt object này thành con của All_Canvas
            transform.SetParent(allCanvas.transform, false);
            transform.SetAsLastSibling();
        }
        else
        {
            Debug.LogWarning("Không tìm thấy Canvas có tên 'All_Canvas'!");
        }

        // Cache Image
        waveImage = this_waves.GetComponent<Image>();
        
    }
    void Start()
    {
        if (SmallToMedium == 0 || MediumToUltra == 0)
        {
            SmallToMedium = 12.10632f;
            MediumToUltra = 139f;
        }
        Scale_OnStart();
    }
    void LateUpdate()
    {
        this_waves.position = button_Follow.position;
    }

    public void Scale_To_NextScene(float timeToMaxScale)
    {
        float targetScale = 139f;
        timeToMaxScale = timeToMaxScale == 0? 1.5f : timeToMaxScale;
        // Scale từ hiện tại lên 139 trong 1.5s
        this_waves.DOScale(targetScale, timeToMaxScale)
            .SetEase(Ease.InCubic) // càng gần target càng nhanh
            .OnUpdate(() =>
            {
                // Khi đạt mức 70 thì bắt đầu fade
                if (this_waves.localScale.x >= 70f && waveImage != null && waveImage.color.a > 0)
                {
                    // Fade về 0 trong 1s (chỉ gọi 1 lần)
                    waveImage.DOFade(0f, 1f);
                }
            })
            .OnComplete(() =>
            {
                Destroy(gameObject); // Xong thì hủy object
            });
    }
    public void Scale_OnStart()
    {
        this_waves.localScale = new Vector3(4.066997f, 4.066997f, 4.066997f);
        float targetScale = SmallToMedium;

        this_waves.DOScale(targetScale, 1f)
            .SetEase(Ease.InCubic); // càng gần target càng nhanh
        DOVirtual.DelayedCall(2f, () =>
        {
            Scale_To_NextScene(1);
        });
    }
}

