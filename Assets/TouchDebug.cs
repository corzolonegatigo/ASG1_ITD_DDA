using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class TouchDebug : MonoBehaviour
{
    public TMP_Text debugText;

    void Update()
    {
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            debugText.text = "TOUCH DETECTED!";
        }
    }
}