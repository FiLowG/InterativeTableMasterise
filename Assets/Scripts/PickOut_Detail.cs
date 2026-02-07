using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TouchScript.Examples.Tap;

public class PickOut_Detail : MonoBehaviour
{
    public QuanLy_ChiSo QL_ChiSo;
    public RectTransform this_button;
    public RectTransform target_button;
    public GameObject AllOf_Target;
    public RectTransform Default_Point;
    internal GameObject waves;
    public Circle_INFO_FX FX_Circle;
    private float speedXoay_Nochange;
    void Awake()
    {
        waves = Resources.Load<GameObject>("Prefabs/Waves_FX");
    }
    void Start()
    {
        speedXoay_Nochange = QL_ChiSo.speedXoay;
    }
    public void On_ScaleToTarget(GameObject waveObj)
    {
        if (this_button == null || target_button == null) return;

        // Reset tween nếu đang chạy
        this_button.DOKill();
        AllOf_Target.GetComponent<FadeOut_Awake>().OnExit();

        // Giai đoạn 1: scale +0.5 trong 1s
        Vector3 originalScale = this_button.localScale;
        Vector3 plusHalfScale = originalScale + Vector3.one * 0.5f;
        this_button.DOScale(plusHalfScale, 1f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            // Giai đoạn 2: bay về target + scale bằng target
            this_button.DOMove(target_button.position, 1.5f)
                       .SetEase(Ease.InQuad)
                       .OnComplete(() =>
                       {
                           AllOf_Target.SetActive(true);
                       });

            this_button.DOScale(target_button.localScale, 1.5f)
                       .SetEase(Ease.InQuad);
        });
    }

    public void OnButtonBack()
    {
        if (FX_Circle != null)
        {
            FX_Circle.Deactive();
        }
        // 1. Set speedXoay = 0
        QL_ChiSo.speedXoay = 0;
        Waves_FX[] wave = FindObjectsOfType<Waves_FX>();
        if (wave.Length < 1)
        {
            GameObject prf = Instantiate(waves, target_button.position, Quaternion.identity);
            prf.GetComponent<Waves_FX>().button_Follow = target_button;
            prf.GetComponent<Waves_FX>().SmallToMedium = 20f;
            prf.GetComponent<Waves_FX>().MediumToUltra = 139f;
            StartCoroutine(BackAnimationSequence(prf));
        }
        else
        {
            foreach(var w in wave)
            {
                Destroy(w.gameObject);
                GameObject prf = Instantiate(waves, target_button.position, Quaternion.identity);
                prf.GetComponent<Waves_FX>().button_Follow = target_button;
                prf.GetComponent<Waves_FX>().SmallToMedium = 20f;
                prf.GetComponent<Waves_FX>().MediumToUltra = 139f;
                StartCoroutine(BackAnimationSequence(prf));
            }
        }

    }

    private IEnumerator BackAnimationSequence(GameObject waveObj)
    {
        // Chờ 1 frame
        yield return null;

        // Gọi Scale_OnStart và chờ hoàn thành (1s theo Waves_FX)
        waveObj.GetComponent<Waves_FX>().Scale_OnStart();
        yield return new WaitForSeconds(1.15f); // Thời gian của Scale_OnStart là 1s

        // Gọi OnExit của FadeOut_Awake
        var fadeOut = this_button.parent.GetComponent<FadeOut_Awake>();
        fadeOut.OnExit();

       
        // Set speedXoay trước khi bắt đầu animation
        QL_ChiSo.speedXoay = 2.5f;
        waveObj.GetComponent<RectTransform>().position = this_button.position;
        target_button.position = this_button.position;

        // Animation di chuyển và scale về Default_Point trong 1.2s
        target_button.DOMove(Default_Point.position, 1.7f)
            .SetEase(Ease.InCubic); // Tăng tốc khi gần đích

        target_button.DOScale(Default_Point.localScale, 1.7f)
            .SetEase(Ease.InCubic); // Tăng tốc khi gần đích
        
    }

}