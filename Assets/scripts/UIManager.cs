using System;
using System.Collections;
using Firebase.Auth;
using UnityEngine;

public class UIManager : MonoBehaviour
{
  
    public static UIManager Instance;

    // screens 
    public GameObject signupPanel;
    public GameObject loginPanel;
    public GameObject usernameSetupPanel;
    public GameObject dobSetupPanel;
    public GameObject homePanel;
    public GameObject zodiacRecPanel;
    public GameObject UIDec;
    public GameObject ProfilePanel;
    public CanvasGroup PwResetPopup;
    public GameObject ShopScreen;

    private GameObject[] screens;
    public void SwitchScreens(int idx) // not the most intuitive, but -1 (oor) to turn of all
    {
        if (idx == -1) // turn off all 2d screens
        {
            foreach (GameObject screen in screens) 
            {
                screen.SetActive(false);
            }

            if (UIDec.activeSelf)
            {
                UIDec.SetActive(false);
            }
        }
        for (int i = 0; i < screens.Length; i++)
        {
            if (i == idx)
            {
                screens[i].SetActive(true);
            } else
            {
                screens[i].SetActive(false);
            }

            if (!UIDec.activeSelf)
            {
                UIDec.SetActive(true);
            }
        }

        Debug.Log($"switching to screen {idx}");
    }

    // wrap a ienumerator using coroutine to create an animated popup. popup is uninteractible
    public void ResetPWSuccessNotif()
    
    {
        PwResetPopup.gameObject.SetActive(true);
        StartCoroutine(FadeInOut(0f, 100f, true));
        StartCoroutine(FadeInOut(100f, 0f, false));
        PwResetPopup.gameObject.SetActive(false);
    }

    private IEnumerator FadeInOut(float start, float end, bool active)
    {
        PwResetPopup.blocksRaycasts = true;

        float t = 0.0f;
        float duration = 1.0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            PwResetPopup.alpha = Mathf.Lerp(start, end, t / duration);
            yield return null;
        }

        PwResetPopup.alpha = end;
        PwResetPopup.blocksRaycasts = active; // in case it does some weird shit
        yield return new WaitForSeconds(1.5f);
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // persists across scenes

        // set up screens arr
        screens = new GameObject[] {signupPanel, loginPanel, usernameSetupPanel, dobSetupPanel, homePanel, zodiacRecPanel, ProfilePanel, ShopScreen };
        
    }
    void Start()
    {
        SwitchScreens(0);
        if (FirebaseAuth.DefaultInstance.CurrentUser != null)
        {
            Debug.Log("signbned in");
            Debug.Log(UserManager.Instance.mUser);
        }
    }

}
