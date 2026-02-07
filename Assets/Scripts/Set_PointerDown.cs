using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class Set_PointerDown : MonoBehaviour
{
    void Start()
    {
        // Tìm tất cả Button trong scene, bao gồm cả inactive
        Button[] buttons = Resources.FindObjectsOfTypeAll<Button>();
        Debug.Log($"Found {buttons.Length} buttons (including inactive) for PointerDown setup.", gameObject);

        foreach (Button button in buttons)
        {
            if (button == null) continue;

            // Kiểm tra Button thuộc scene hiện tại
            if (!button.gameObject.scene.IsValid() || button.gameObject.scene != gameObject.scene)
            {
                Debug.Log($"Skipped button {button.name} (not in current scene or invalid).", button.gameObject);
                continue;
            }

            // Lấy danh sách sự kiện OnClick
            var onClick = button.onClick;
            if (onClick.GetPersistentEventCount() == 0)
            {
                Debug.LogWarning($"Button {button.name} has no OnClick events assigned!", button.gameObject);
                continue;
            }

            // Thêm component EventTrigger nếu chưa có
            EventTrigger eventTrigger = button.GetComponent<EventTrigger>();
            if (eventTrigger == null)
            {
                eventTrigger = button.gameObject.AddComponent<EventTrigger>();
                Debug.Log($"Added EventTrigger to {button.name}", button.gameObject);
            }

            // Tạo Entry cho PointerDown
            EventTrigger.Entry pointerDownEntry = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerDown
            };

            // Sao chép tất cả delegate từ OnClick sang PointerDown
            for (int i = 0; i < onClick.GetPersistentEventCount(); i++)
            {
                Object target = onClick.GetPersistentTarget(i);
                string methodName = onClick.GetPersistentMethodName(i);
                pointerDownEntry.callback.AddListener((data) =>
                {
                    // Gọi hàm OnClick với tham số từ Inspector
                    onClick.Invoke();
                });
            }

            // Thêm Entry vào EventTrigger
            if (eventTrigger.triggers == null)
            {
                eventTrigger.triggers = new List<EventTrigger.Entry>();
            }
            // Xóa các entry PointerDown cũ (nếu có) để tránh trùng lặp
            eventTrigger.triggers.RemoveAll(entry => entry.eventID == EventTriggerType.PointerDown);
            eventTrigger.triggers.Add(pointerDownEntry);

            Debug.Log($"Assigned PointerDown to {button.name}, copied {onClick.GetPersistentEventCount()} OnClick events.", button.gameObject);

            // (Tùy chọn) Xóa sự kiện OnClick để chỉ dùng PointerDown
            // button.onClick.RemoveAllListeners();
            // Debug.Log($"Removed OnClick listeners from {button.name}", button.gameObject);
        }
    }
}