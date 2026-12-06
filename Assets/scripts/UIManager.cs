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
    

    private GameObject[] screens;
    public void SwitchScreens(int idx)
    {
        for (int i = 0; i < screens.Length; i++)
        {
            if (i == idx)
            {
                screens[i].SetActive(true);
            } else
            {
                screens[i].SetActive(false);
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
        screens = new GameObject[] {signupPanel, loginPanel, usernameSetupPanel, dobSetupPanel, homePanel };
        SwitchScreens(0);
    }
    
}
