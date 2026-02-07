using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Unity.VisualScripting;
using TMPro;
public class DoiLoai_LuaChon : MonoBehaviour
{
    public CanvasGroup Next_To;
    public CanvasGroup this_;
    private bool Ok_To_Next;
    void OnEnable()
    {
        Ok_To_Next = false;
        if (this_ != null)
        {
            // Đặt alpha về 0 khi enable
            this_.alpha = 0f;
            // Fade từ 0 lên 1 trong 1s
            this_.DOFade(1f, 2f)
                .SetEase(Ease.OutCubic); // Giảm tốc khi gần kết thúc để hiệu ứng mượt
        }
    }

    public void Set_NextScn()
    {
        if (Ok_To_Next || this_ == null || Next_To == null) return;

        Ok_To_Next = true;

        // Fade CanvasGroup về 0 trong 0.77s
        this_.DOFade(0f, 0.77f)
            .SetEase(Ease.InCubic) // Tăng tốc khi gần kết thúc để hiệu ứng mượt
            .OnComplete(() =>
            {
                // Kích hoạt Next_To và tắt gameObject hiện tại
                Next_To.gameObject.SetActive(true);
                Next_To.GetComponent<RectTransform>()
                .GetChild(3).GetComponent<RectTransform>().rotation 
                = this_.GetComponent<RectTransform>()
                .GetChild(3).GetComponent<RectTransform>().rotation;
                this_.gameObject.SetActive(false);
            });
    }

}
