using System;
using Firebase.Auth;
using Firebase.Database;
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

    // db ref
    public DatabaseReference databaseRef = FirebaseDatabase.DefaultInstance.RootReference;

    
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
