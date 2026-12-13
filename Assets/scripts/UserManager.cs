using System;
using System.Collections.Generic;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;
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
    public string UID;
    public Dictionary<int, int> customRings;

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

    async void SetScreenBaseOnLoginState(bool start=false)
    {
        if (FirebaseAuth.DefaultInstance.CurrentUser != mUser)
        {
            bool signedIn = mUser != FirebaseAuth.DefaultInstance.CurrentUser && FirebaseAuth.DefaultInstance.CurrentUser != null;
            Debug.Log(signedIn);
            if (!signedIn && mUser == null)
            {
                // signed out
                UIManager.Instance.SwitchScreens(0);
            } else
            {
                // signed in
                Debug.Log("running signed in code");
                // determine if user dat exists
                Debug.Log(FirebaseAuth.DefaultInstance.CurrentUser.UserId);
                await DatabaseReadWrite.Instance.GetUserDat(FirebaseAuth.DefaultInstance.CurrentUser.UserId);
                if (user != null) // for some reason
                {
                    Debug.Log(user);
                    UIManager.Instance.SwitchScreens(4);
                    return;
                }
                

                // if no data, force sign them out & delete the account
                if (start)
                {
                    FirebaseAuth.DefaultInstance.SignOut();
                    UIManager.Instance.SwitchScreens(0);
                    await FirebaseAuth.DefaultInstance.CurrentUser.DeleteAsync().ContinueWithOnMainThread(task =>
                    {
                        if (task.IsCanceled) {
                            Debug.LogError("del was canceled.");
                            return;
                        }
                        if (task.IsFaulted) {
                            Debug.LogError("del encountered an error: " + task.Exception);
                            return;
                        }

                        Debug.Log("User deleted successfully.");
                    }); 
                }
                
                
                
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

        Debug.Log(user);
        Debug.Log(mUser);
        Debug.Log(zodiac);
    }

}
