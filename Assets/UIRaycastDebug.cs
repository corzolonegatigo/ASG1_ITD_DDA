
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class UIRaycastDebug : MonoBehaviour
{
    void Update()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos =
                Mouse.current.position.ReadValue();

            Debug.Log("Mouse Position: " + mousePos);

            PointerEventData pointer =
                new PointerEventData(EventSystem.current);

            pointer.position = mousePos;

            List<RaycastResult> results =
                new List<RaycastResult>();

            EventSystem.current.RaycastAll(pointer, results);

            foreach (RaycastResult result in results)
            {
                Debug.Log("UI Hit: " + result.gameObject.name);
            }
        }
    }
}
