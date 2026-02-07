using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AntiMultiClicker : MonoBehaviour
{
    private List<Button> buttonsInScene = new List<Button>();
    private bool isButtonsDisabled = false;
    private float disableStartTime;
    private float disableDuration;

    void Start()
    {
        // Tìm tất cả Button trong scene, bao gồm cả inactive
        Button[] buttons = Resources.FindObjectsOfTypeAll<Button>();
        foreach (Button button in buttons)
        {
            if (button != null && button.gameObject.scene.IsValid() && button.gameObject.scene == gameObject.scene)
            {
                buttonsInScene.Add(button);
            }
        }
        Debug.Log($"Found {buttonsInScene.Count} buttons (including inactive) in scene.", gameObject);
    }

    void Update()
    {
        // Kiểm tra nếu button đang bị vô hiệu hóa
        if (isButtonsDisabled)
        {
            // Nếu đã đủ thời gian, bật lại interactable
            if (Time.time >= disableStartTime + disableDuration)
            {
                EnableAllButtons();
            }
        }
    }

    // Hàm công khai để vô hiệu hóa tất cả button trong khoảng thời gian time (giây)
    public void DisableButtonsForTime(Button but)
    {
        if (!but.interactable) 
        {
            return;
        }
        float time = 2;
        if (isButtonsDisabled)
        {
            Debug.LogWarning("Buttons are already disabled, ignoring new disable request!", gameObject);
            return;
        }
        but.interactable = false;

        // Đặt interactable = false cho tất cả button
        foreach (Button button in buttonsInScene)
        {
            if (button != null)
            {
                button.interactable = false;
                Debug.Log($"Disabled button {button.name}", button.gameObject);
            }
        }

        // Lưu thời điểm bắt đầu và thời gian vô hiệu hóa
        isButtonsDisabled = true;
        disableStartTime = Time.time;
        disableDuration = time;
        Debug.Log($"Buttons disabled for {time} seconds starting at {disableStartTime}", gameObject);
    }

    // Hàm bật lại interactable cho tất cả button
    private void EnableAllButtons()
    {
        foreach (Button button in buttonsInScene)
        {
            if (button != null)
            {
                button.interactable = true;
                Debug.Log($"Enabled button {button.name}", button.gameObject);
            }
        }
        isButtonsDisabled = false;
        Debug.Log("All buttons re-enabled", gameObject);
    }
}