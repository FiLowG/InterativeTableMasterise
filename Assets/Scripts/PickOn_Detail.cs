using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PickOn_Detail : MonoBehaviour
{
    public QuanLy_ChiSo QL_ChiSo;

    public RectTransform this_button;
    public RectTransform target_button;
    public GameObject AllOf_Target;
    internal GameObject waves;
    void Awake()
    {
        waves = Resources.Load<GameObject>("Prefabs/Waves_FX");
    }
    public void On_ScaleToTarget(GameObject waveObj)
    {
        if (this_button == null || target_button == null) return;

        // Reset tween nếu đang chạy
        this_button.DOKill();
        AllOf_Target.GetComponent<FadeOut_Awake>().OnExit();
        // --- Giai đoạn 1: scale +2 trong 1.5s ---
        Vector3 originalScale = this_button.localScale;
        Vector3 plusTwoScale = originalScale + Vector3.one * 0.3f;
        this_button.DOScale(plusTwoScale, 1f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            // --- Giai đoạn 2: bay về target + scale bằng target ---
            this_button.DOMove(target_button.position, 1.2f)
                       .SetEase(Ease.InQuad)
                       .OnComplete(() =>
                       {
                           AllOf_Target.SetActive(true);
                           // Khi bay xong thì gọi Scale_To_NextScene() của waves
                           waveObj.GetComponent<Waves_FX>().Scale_To_NextScene(1.5f);
                       });

            this_button.DOScale(target_button.localScale, 1.2f)
                       .SetEase(Ease.InQuad);
        });
    }
    public void OnButtonClick()
    {
        this_button.SetAsLastSibling();
        // 1. Giảm speedXoay
        QL_ChiSo.QuanTinhXoay_Effect();

        // 2. Sinh waves prefab
        GameObject prf = Instantiate(waves, this_button.position, Quaternion.identity);
        prf.GetComponent<Waves_FX>().button_Follow = this_button;

        // 3. Scale_OnStart() gọi sẵn trong Awake() => không cần gọi lại

        // 4. Chờ 1 giây rồi gọi On_ScaleToTarget()
        DOVirtual.DelayedCall(1f, () =>
        {
            On_ScaleToTarget(prf);
        });


    }

}
