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
        zodiac_suggestions: 
            {
                zodiac: 
                {
                    name: 
                    price: 
                    desc:
                    img_path:
                }
            },
        stones: 
        {
            0:  
            {
                name: 
                price: 
                desc:
                file_link: // lowkey impossible lmao
            }
        },
    }
*/
public class DatabaseReadWrite : MonoBehaviour
{

    public static DatabaseReadWrite Instance;

    // take 1 inputs, user id, to use as key
    // used for both update and create, since points where you update db are fixed depending on user action
    public void Write(string UID) 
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

                    UserManager.Instance.user = userLow;

                }
            });

    }
    public void Delete(string key)
    {
        // will find a use
        UserManager.Instance.databaseRef.Child(key).RemoveValueAsync();

    }

    public void GetZodiacRec()
    {
        UserManager.Instance.databaseRef
            .Child("zodiac_suggestion")
            .Child(UserManager.Instance.zodiac)
            .GetValueAsync()
            .ContinueWithOnMainThread( task =>
            {
                if (task.IsFaulted)
                {
                    UnityEngine.Debug.Log("get user rec fail");

                } else if (task.IsCanceled)
                {
                    UnityEngine.Debug.Log("get user rec cancel");
  
                }  // no other error cases
                {
                    string zodiacRecRaw = task.Result.GetRawJsonValue();
                    UnityEngine.Object zodiacRec = JsonUtility.FromJson<UnityEngine.Object>(zodiacRecRaw); // no idea if the pulled data is already formatted properly

                    // some function i havent fully decided yet - should show certain image and text depending on data pulled
                    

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