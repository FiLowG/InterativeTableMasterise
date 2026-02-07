using System.Collections;
using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class Slide_DuAnTieuBieu : MonoBehaviour
{
    [SerializeField] private List<RectTransform> slides; // Danh sách 22 slide
    [SerializeField] private float slideWidth = 800f; // Chiều rộng slide
    [SerializeField] private float slideDuration = 0.5f; // Thời gian animation
    [SerializeField] private float initialDelay = 0f; // Thời gian chờ trước khi slide
    [SerializeField] private float autoSlideDelay = 30f; // Thời gian chờ tự động slide
    private int currentSlideIndex = 0; // Index của slide hiện tại (0-21)
    private bool isSliding = false; // Ngăn click khi đang slide
    private Coroutine autoSlideCoroutine; // Quản lý coroutine tự động slide

    void OnEnable()
    {
        // Kiểm tra null và số lượng slide
        if (slides == null || slides.Count != 22)
        {
            Debug.LogError($"Danh sách slides chưa được gán hoặc không có đúng 22 slide (hiện có: {slides?.Count})!", gameObject);
            return;
        }

        // Đặt alpha = 0 cho title của các slide không hiển thị
        ResetTitlesAlpha();

        // Gọi FadeIn cho slide hiện tại
        if (slides[currentSlideIndex] != null)
        {
            PJ_Title_FadeIN[] fadeIns = slides[currentSlideIndex].GetComponentsInChildren<PJ_Title_FadeIN>();
            foreach (var fadeIn in fadeIns)
            {
                if (fadeIn != null)
                {
                    fadeIn.FadeIn();
                    Debug.Log($"Called FadeIn on PJ_Title_FadeIN for slide {currentSlideIndex} on enable", fadeIn.gameObject);
                }
            }
            Debug.Log($"OnEnable: Slide {currentSlideIndex} is displayed", slides[currentSlideIndex].gameObject);
        }
        else
        {
            Debug.LogWarning($"Slide tại index {currentSlideIndex} là null, không thể fade-in!", gameObject);
        }

        // Bắt đầu tự động slide nếu có nhiều hơn 1 slide
        if (slides.Count > 1 && autoSlideCoroutine == null)
        {
            autoSlideCoroutine = StartCoroutine(AutoSlide());
            Debug.Log("Started AutoSlide coroutine on enable", gameObject);
        }
    }

    void Start()
    {
        // Kiểm tra null và số lượng slide
        if (slides == null || slides.Count != 22)
        {
            Debug.LogError($"Danh sách slides chưa được gán hoặc không có đúng 22 slide (hiện có: {slides?.Count})!", gameObject);
            return;
        }

        // Khởi tạo vị trí slide và đặt alpha title
        for (int i = 0; i < slides.Count; i++)
        {
            if (slides[i] == null)
            {
                Debug.LogWarning($"Slide tại index {i} là null!", gameObject);
            }
            else
            {
                slides[i].anchoredPosition = new Vector2(slideWidth * (i - currentSlideIndex), 0f);
                slides[i].gameObject.SetActive(true);
                Debug.Log($"Initialized slide {i} at position {slides[i].anchoredPosition}", slides[i].gameObject);
            }
        }

        // Đặt alpha = 0 cho title của các slide không hiển thị
        ResetTitlesAlpha();

        // Gọi FadeIn cho slide hiện tại
        if (slides[currentSlideIndex] != null)
        {
            PJ_Title_FadeIN[] fadeIns = slides[currentSlideIndex].GetComponentsInChildren<PJ_Title_FadeIN>();
            foreach (var fadeIn in fadeIns)
            {
                if (fadeIn != null)
                {
                    fadeIn.FadeIn();
                    Debug.Log($"Called FadeIn on PJ_Title_FadeIN for slide {currentSlideIndex} in Start", fadeIn.gameObject);
                }
            }
        }
    }

    public void SlideRight()
    {
        if (isSliding || slides.Count <= 1 || slides[currentSlideIndex] == null) return;

        isSliding = true;
        if (autoSlideCoroutine != null) StopCoroutine(autoSlideCoroutine);
        autoSlideCoroutine = StartCoroutine(AutoSlide());

        int nextIndex = (currentSlideIndex + 1) % 22; // Tăng index, vòng lặp 0-21
        StartCoroutine(SlideTo(nextIndex, -slideWidth));
        Debug.Log($"Triggered SlideRight to index {nextIndex}", gameObject);
    }

    public void SlideLeft()
    {
        if (isSliding || slides.Count <= 1 || slides[currentSlideIndex] == null) return;

        isSliding = true;
        if (autoSlideCoroutine != null) StopCoroutine(autoSlideCoroutine);
        autoSlideCoroutine = StartCoroutine(AutoSlide());

        int prevIndex = (currentSlideIndex - 1 + 22) % 22; // Giảm index, vòng lặp 0-21
        StartCoroutine(SlideTo(prevIndex, slideWidth));
        Debug.Log($"Triggered SlideLeft to index {prevIndex}", gameObject);
    }

    private IEnumerator SlideTo(int targetIndex, float direction)
    {
        yield return new WaitForSeconds(initialDelay);

        if (slides[targetIndex] == null)
        {
            Debug.LogWarning($"Slide tại index {targetIndex} là null, hủy slide!", gameObject);
            isSliding = false;
            yield break;
        }

        slides[targetIndex].anchoredPosition = new Vector2(-direction, 0f);

        Sequence slideSequence = DOTween.Sequence();
        slideSequence.Append(slides[currentSlideIndex].DOAnchorPosX(direction, slideDuration).SetEase(Ease.OutCubic));
        slideSequence.Join(slides[targetIndex].DOAnchorPosX(0f, slideDuration).SetEase(Ease.OutCubic));
        slideSequence.OnComplete(() =>
        {
            currentSlideIndex = targetIndex;
            isSliding = false;

            // Đặt alpha = 0 cho title của các slide không hiển thị
            ResetTitlesAlpha();

            // Gọi FadeIn cho slide hiện tại
            PJ_Title_FadeIN[] fadeIns = slides[currentSlideIndex].GetComponentsInChildren<PJ_Title_FadeIN>();
            foreach (var fadeIn in fadeIns)
            {
                if (fadeIn != null)
                {
                    fadeIn.FadeIn();
                    Debug.Log($"Called FadeIn on PJ_Title_FadeIN for slide {currentSlideIndex}", fadeIn.gameObject);
                }
            }

        });

        yield return slideSequence.WaitForCompletion();
    }

    private IEnumerator AutoSlide()
    {
        while (true)
        {
            yield return new WaitForSeconds(autoSlideDelay);
            if (!isSliding && slides.Count > 1 && slides[currentSlideIndex] != null)
            {
                SlideRight();
                Debug.Log($"Auto slid to right after {autoSlideDelay}s", gameObject);
            }
        }
    }

    void OnDisable()
    {
        if (autoSlideCoroutine != null)
        {
            StopCoroutine(autoSlideCoroutine);
            autoSlideCoroutine = null;
            Debug.Log("Stopped AutoSlide coroutine on disable", gameObject);
        }
    }

    private void ResetTitlesAlpha()
    {
        for (int i = 0; i < slides.Count; i++)
        {
            if (i != currentSlideIndex && slides[i] != null)
            {
                PJ_Title_FadeIN[] fadeIns = slides[i].GetComponentsInChildren<PJ_Title_FadeIN>();
                foreach (var fadeIn in fadeIns)
                {
                    if (fadeIn != null)
                    {
                        fadeIn.SetAlpha(0f);
                        Debug.Log($"Set alpha = 0 for PJ_Title_FadeIN in slide {i}", fadeIn.gameObject);
                    }
                }
            }
        }
    }
}