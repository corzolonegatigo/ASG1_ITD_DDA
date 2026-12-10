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
        screens = new GameObject[] {signupPanel, loginPanel, usernameSetupPanel, dobSetupPanel, homePanel, zodiacRecPanel };
        SwitchScreens(0);
    }
    
}
