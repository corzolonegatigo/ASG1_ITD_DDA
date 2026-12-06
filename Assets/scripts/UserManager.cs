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
    public string username;
    public string email;
    public DateTime dateOfBirth;
    public string zodiac;

    // screens 
    public GameObject usernameSetupPanel;
    public GameObject dobSetupPanel;
    public GameObject signupPanel;
    public GameObject homePanel;
    public GameObject loginPanel;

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
