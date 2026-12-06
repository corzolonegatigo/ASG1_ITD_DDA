using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Firebase.Database;
using Firebase.Extensions;
using NUnit.Framework.Constraints;
using UnityEditor.MPE;
using UnityEngine;
using UnityEngine.Rendering;


// db struct (subj to change depending on how pricing is determined (if it is even determined))
/* 
    { 
        users: {},
        zodiac_suggestions: {},
        stone_prices: {},
    }
*/
public class DatabaseReadWrite : MonoBehaviour
{

    public static DatabaseReadWrite Instance;

    public void Create(string UID) // take 1 inputs, user id, to use as key
    {
        UnityEngine.Debug.Log("hi");
        
        // json conversion
        string userJSON = JsonUtility.ToJson(UserManager.Instance.user);

        // write to firebase
        UserManager.Instance.databaseRef
            .Child("users")
            .Child(UID)
            .SetRawJsonValueAsync(userJSON);

    }

    public void GetUserDat(string UID) // assume have ui, else probably use username?
    {
        UserManager.Instance.databaseRef
            .Child("users")
            .Child(UID)
            .GetValueAsync()
            .ContinueWithOnMainThread( task =>
            {
                if (task.IsFaulted)
                {
                    UnityEngine.Debug.Log("get user dat fail");

                } else if (task.IsCanceled)
                {
                    UnityEngine.Debug.Log("get user dat cancel");
  
                }  // no other error cases
                {
                    string userDatRaw = task.Result.GetRawJsonValue();
                    User userLow = JsonUtility.FromJson<User>(userDatRaw); // local var within func 

                    // reassign local user dat
                    UserManager.Instance.user = userLow;
                    UserManager.Instance.username = userLow.username;
                    UserManager.Instance.email = userLow.email;
                    UserManager.Instance.zodiac = userLow.zodiac;
                    UserManager.Instance.dateOfBirth = userLow.birthday;



                }
            });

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
}