using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeOut_About : MonoBehaviour
{
    public CanvasGroup All_Object;
    private float speedFade = 1.3f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void FadeOut()
    {
        while (All_Object.alpha >= 0.01f)
        {
            All_Object.alpha -= speedFade * Time.deltaTime;
        }
        All_Object.gameObject.SetActive(false);

    }
    public void FadeIn()
    {
        All_Object.gameObject.SetActive(true);
        while (All_Object.alpha <= 0.01f)
        {
            All_Object.alpha += speedFade * Time.deltaTime;
        }
    }
    public void NextToMenu(CanvasGroup cgr)
    {
        All_Object.gameObject.SetActive(false);
        cgr.gameObject.SetActive(true);
        CanvasGroup this_ = GetComponent<RectTransform>().parent?.GetComponent<CanvasGroup>();
        while (this_.alpha >= 0.01f)
        {
            this_.alpha -= speedFade * Time.deltaTime;
        }

    }
}
