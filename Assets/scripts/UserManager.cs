using System;
using Firebase.Auth;
using Firebase.Database;
using TMPro;
using UnityEngine;

public class UserManager : MonoBehaviour
{
    public static UserManager Instance;

    // user info (- uid cause udn to store that i think (subj to change))
    public User user;
    public FirebaseUser mUser;

    public string username
    {
        get => username;
        set
        {
            if (username == value) return;
            username = value;
            Set_Greeting();

        }
    }
    public string email;
    public DateTime dateOfBirth;
    public string zodiac;
    public UnityEngine.Object[] customRings;

    // screens 
    public GameObject usernameSetupPanel;
    public GameObject dobSetupPanel;
    public GameObject signupPanel;
    public GameObject homePanel;
    public GameObject loginPanel;

    // home page greeting text
    [SerializeField]
    private TMP_Text NameText;

    // db ref
    public DatabaseReference databaseRef = FirebaseDatabase.DefaultInstance.RootReference;

    public void setErrorMessage (AuthError errorCode, TMP_Text errorTxtbox) // firebase errors or stuff not caught by ValidateSignIn (which are still firebase errors mind)
    {
         switch (errorCode)
        {
            case AuthError.MissingEmail:
                errorTxtbox.text = "Please enter a valid email";
                break;
            case AuthError.MissingPassword:
                errorTxtbox.text = "Please enter a valid password";
                break;
            case AuthError.WrongPassword:
                errorTxtbox.text = "Password is incorrect";
                break;
            case AuthError.InvalidEmail:
                errorTxtbox.text = "Please enter a valid email";
                break;
            case AuthError.EmailAlreadyInUse:
                errorTxtbox.text = "This email is already in use";
                break;
            default:
                errorTxtbox.text = "Undefined Error";
                Debug.Log(errorCode);
                break;
        }
    }
    public void Set_Greeting()
    {
        NameText.text = username;
    }

    // from docs https://firebase.google.com/docs/auth/unity/manage-users
    void AuthStateChanged(object sender, System.EventArgs eventArgs)
    {
        if (FirebaseAuth.DefaultInstance.CurrentUser != mUser)
        {
            bool signedIn = mUser != FirebaseAuth.DefaultInstance.CurrentUser && FirebaseAuth.DefaultInstance.CurrentUser != null;
            if (!signedIn && mUser == null)
            {
                // signed out
                UIManager.Instance.SwitchScreens(0);
            } else
            {
                // signed in
                UIManager.Instance.SwitchScreens(4);
            }
            mUser = FirebaseAuth.DefaultInstance.CurrentUser;
            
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
    }
    void Start()
    {
        FirebaseAuth.DefaultInstance.StateChanged += AuthStateChanged;
        AuthStateChanged(this, null);
    }

}
