using System;
using Firebase;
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

    private string _username;
    public string username
    {
        get => _username;
        set
        {
            if (_username == value) return;
            _username = value;
            Set_Greeting();

        }
    }
    public string email;
    public DateTime dateOfBirth;
    public string zodiac;
    public UnityEngine.Object[] customRings;

    // home page greeting text
    [SerializeField]
    private TMP_Text NameTextHome;

    // profile usrname
    [SerializeField]
    private TMP_Text UsernameTextProfile;

    // db ref
    public DatabaseReference databaseRef;

    public void setErrorMessage (AuthError errorCode, TMP_Text errorTxtbox) // firebase errors or stuff not caught by ValidateSignIn (which are still firebase errors mind)
    {
        Debug.Log(errorCode);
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
        NameTextHome.text = $"Hello, {username}";
        UsernameTextProfile.text = username;
    }

    void SetScreenBaseOnLoginState()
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

    // from docs https://firebase.google.com/docs/auth/unity/manage-users
    void AuthStateChanged(object sender, System.EventArgs eventArgs)
    {
        SetScreenBaseOnLoginState();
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
        databaseRef = FirebaseDatabase.DefaultInstance.RootReference;
        FirebaseAuth.DefaultInstance.StateChanged += AuthStateChanged;
        AuthStateChanged(this, null);

        SetScreenBaseOnLoginState();
        FirebaseApp.CheckAndFixDependenciesAsync();
    }

}
