using System.Collections;
using System.Collections.Generic;
using TouchScript.Examples.Colors;
using UnityEngine;

public class Circle_INFO_FX : MonoBehaviour
{
    [SerializeField] private Animator Circle; // Animator của Circle
    [SerializeField] private Animator Circle_1; // Animator của Circle_1
    [SerializeField] private Animator Circle_2; // Animator của Circle_2
    [SerializeField] private Animator Ring; // Animator của Ring

    private bool isReverse = false;

    private void Start()
    {

    }
    public void OnNameToActive()
    {
        if (gameObject.tag == "Circle" && !isReverse)
        {
            if (Ring != null)
            {
                Ring.gameObject.SetActive(true);
            }
           
        }

        else if (gameObject.tag == "Ring" && !isReverse)
        {
            if (Circle_1 != null)
            {
                Circle_1.gameObject.SetActive(true);
            }
           
            if (Circle_2 != null)
            {
                Circle_2.gameObject.SetActive(true);
            }
        }
    }
    
    public void Deactive()
    {
        // Phát animation Ring_Reverse của Ring nếu có
        if (Ring != null)
        {
            Circle_1.Play("Reverse_Us");
            Circle_2.Play("Light_Reverse");
        }
    }

    public void OnNameToDeactive()
    {
        isReverse = true;
        if (gameObject.tag == "AboutUs" && isReverse || gameObject.tag == "Light_PJ" && isReverse)
        {
            Ring.Play("Ring_Reverse");
        }

        if (gameObject.tag == "Ring" && isReverse)
        {
            if (Circle != null)
            {
                // Lấy AnimatorController và phát state có index 1
                AnimatorStateInfo stateInfo = Circle.GetCurrentAnimatorStateInfo(0);
                if (Circle.runtimeAnimatorController != null && Circle.runtimeAnimatorController.animationClips.Length > 1)
                {
                    Circle.Play(Circle.runtimeAnimatorController.animationClips[1].name);
                }
            }
        }
        
    }
}