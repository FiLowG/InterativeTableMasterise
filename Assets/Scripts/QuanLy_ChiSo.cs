using System.Collections;
using UnityEngine;
using DG.Tweening;

public class QuanLy_ChiSo : MonoBehaviour
{
    [Header("Others")]
    private Tween tweenSpeed;

    [Header("Main_Menu")]
    internal float speedXoay = 2.5f;

    [Header("Compahy_Infomation")]
    internal float speedXoay_Ring = 2.5f;

    [Header("Speed For Content")]
    internal float waitPull_line = 0.5f;
    internal float waitPull_content_1 = 1f;
    internal float waitPull_content_2 = 1.5f;
    internal float waitPull_content_3 = 2f;
    internal float slideSpeed = 1f; // Thời gian kéo (giây)

    void OnEnable()
    {
        speedXoay = 2.5f;
    }

    private void Update()
    {
    }

    public void QuanTinhXoay_Effect()
    {
        // Nếu đang tween thì hủy để không bị chồng
        if (tweenSpeed != null && tweenSpeed.IsActive()) tweenSpeed.Kill();

        // Tween speedXoay từ giá trị hiện tại về 0 trong 1.5s (linear)
        tweenSpeed = DOTween.To(
            () => speedXoay,
            x => speedXoay = x,
            0f,
            1.5f
        ).SetEase(Ease.Linear);
         
    }
}