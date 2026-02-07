using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening; // thêm DOTween

public class Rotation_Circle : MonoBehaviour
{
    public QuanLy_ChiSo QL_ChiSo;
    public RectTransform objectXoay;
    internal float speedXoay;
    public RectTransform[] khongXoay = new RectTransform[3];

    private Quaternion[] initialRotations;

   
    void Start()
    {

        if (gameObject.name == "Ring")
        {
            speedXoay = QL_ChiSo.speedXoay_Ring;
        }
        else
        {
            speedXoay = QL_ChiSo.speedXoay;
        }
        // Lưu rotation ban đầu của các child không xoay
        initialRotations = new Quaternion[khongXoay.Length];
        for (int i = 0; i < khongXoay.Length; i++)
        {
            if (khongXoay[i] != null)
                initialRotations[i] = new Quaternion(0f, 0f, 0f, 1f);
        }

        
    }
     void Update()
    {
        if (gameObject.name == "Ring")
        {
            speedXoay = QL_ChiSo.speedXoay_Ring;
        }
        else
        {
            speedXoay = QL_ChiSo.speedXoay;
        }
       objectXoay.Rotate(Vector3.forward * (360f * speedXoay * 0.01f) * Time.deltaTime);
        
    }
    void LateUpdate()
    {

        // Reset rotation cho các child đã chọn
        for (int i = 0; i < khongXoay.Length; i++)
        {
            if (khongXoay[i] != null)
                khongXoay[i].rotation = initialRotations[i];
        }
    }
}
