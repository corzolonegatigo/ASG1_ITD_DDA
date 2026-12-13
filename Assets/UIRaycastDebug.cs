using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class UIRaycastDebug : MonoBehaviour
{
    public TMP_Text debugText;

    void Update()
    {
        if (Touchscreen.current == null)
            return;

        if (Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            PointerEventData pointer =
                new PointerEventData(EventSystem.current);

            pointer.position =
                Touchscreen.current.primaryTouch.position.ReadValue();

            List<RaycastResult> results = new List<RaycastResult>();

            EventSystem.current.RaycastAll(pointer, results);

            if (results.Count > 0)
                debugText.text = "UI Hit: " + results[0].gameObject.name;
            else
                debugText.text = "UI Hit: NOTHING";
        }
    }
}