using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Firebase.Database;
using Firebase.Extensions;
using NUnit.Framework.Constraints;
using TreeEditor;
using UnityEditor.MPE;
using UnityEditor.ShaderGraph.Serialization;
using UnityEngine;
using UnityEngine.Experimental.AI;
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
        stone_sales: 
        {
            name:  
            {
                int purchase_amt: 
                float price: 
                datetime last_purchase_time:
                int[] zodiacbuys: // how many times someone from that particular zodiac grp buys this
                dict<string, int> pairings: // the popular matching ring/whatever
            }
        },
    }
*/
public class DatabaseReadWrite : MonoBehaviour
{

    public static DatabaseReadWrite Instance;

    public string[] zodiacs = {"Monkey", "Rooster", "Dog", "Pig", "Rat", "Ox", "Tiger", "Rabbit", "Dragon", "Snake", "Horse", "Goat"};
    
    public class UserDataFirebaseFriendly
    {
        public string username;
        public string email;
        public string birthday;
        public string zodiac;
        public List<int> ringItem1;
        public List<int> ringItem2;

        public UserDataFirebaseFriendly(string userIn, string emIn, string bdIn, string zodiacIn, List<int> ring1In, List<int> ring2In)
        {
            username = userIn;
            email = emIn;
            birthday = bdIn;
            zodiac = zodiacIn;
            ringItem1 = ring1In;
            ringItem2 = ring2In;
        }
    };

    public User ConvertUserFromFirebaseToUnity(UserDataFirebaseFriendly userIn)
    {
        User userLow = new User(userIn.username, userIn.email, DateTime.ParseExact(userIn.birthday, "yyyyMMdd", CultureInfo.InvariantCulture), userIn.zodiac);
        for (int i = 0; i < userIn.ringItem1.Count; i++)
        {
            userLow.customRings[userIn.ringItem1[i]] = userIn.ringItem2[i];
        }

        return userLow;
    }

    public UserDataFirebaseFriendly ConvertUserToFirebaseFromUnity(User userIn)
    {
        List<int> ring1In = new List<int>();
        List<int> ring2In = new List<int>();

        foreach (var ring in userIn.customRings)
        {
            ring1In.Add(ring.Key);
            ring2In.Add(ring.Value);
        }

        UserDataFirebaseFriendly user = new UserDataFirebaseFriendly(userIn.username, userIn.email, userIn.birthday.ToString("yyyyMMdd"), userIn.zodiac, ring1In, ring2In);
        return user;
    }
    




    // take 1 inputs, user id, to use as key
    // used for both update and create, since points where you update db are fixed depending on user action
    public void WriteUser(string UID) 
    {
        UnityEngine.Debug.Log("hi");
        Debug.Log(UID);
        
        // json conversion
        string userJSON = JsonUtility.ToJson(UserManager.Instance.user);
        

        UnityEngine.Debug.Log(userJSON);
        Debug.Log(UserManager.Instance.user.customRings);
        Debug.Log("got my cheyv");
        UnityEngine.Debug.Log(UID);
        // write to firebase
        UserManager.Instance.databaseRef
            .Child("users")
            .Child(UID)
            .SetRawJsonValueAsync(userJSON)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    UnityEngine.Debug.Log("failed");
                    UnityEngine.Debug.LogError(task.Exception);
                } else if (task.IsCanceled)
                {
                    UnityEngine.Debug.Log("cancelled");
                }
            });

    }

    public async Task GetUserDat(string UID) // assume have ui, else probably use username?
    {
        if (UID == "") {return;}
        Debug.Log(UID);
        Debug.Log(UserManager.Instance.databaseRef);
        await UserManager.Instance.databaseRef
            .Child("users")
            .Child(UID)
            .GetValueAsync()
            .ContinueWithOnMainThread( task =>
            {
                if (task.IsFaulted)
                {
                    UnityEngine.Debug.Log("get user dat fail");
                    return;

                } else if (task.IsCanceled)
                {
                    UnityEngine.Debug.Log("get user dat cancel");
                    return;
  
                } else // no other error cases
                {
                    string userDatRaw = task.Result.GetRawJsonValue();
                    UnityEngine.Debug.Log("running get dat");
                    UnityEngine.Debug.Log(userDatRaw);
                    User userLow = JsonUtility.FromJson<User>(userDatRaw); // local var within func 

                    // reassign local user dat
                    UserManager.Instance.user = userLow;
                    UserManager.Instance.username = userLow.username;
                    UserManager.Instance.email = userLow.email;
                    UserManager.Instance.zodiac = userLow.zodiac;
                    UserManager.Instance.dateOfBirth = userLow.birthday;
                    UserManager.Instance.customRings = userLow.customRings;
                    return;


                }
            });

    }
    public void Delete(string key)
    {
        // will find a use
        UserManager.Instance.databaseRef.Child(key).RemoveValueAsync();

    }

    public async Task<ZodiacRec> GetZodiacRec()
    {
        return await UserManager.Instance.databaseRef
            .Child("zodiac_suggestion")
            .Child(UserManager.Instance.zodiac)
            .GetValueAsync()
            .ContinueWithOnMainThread( task =>
            {
                if (task.IsFaulted)
                {
                    UnityEngine.Debug.Log("get user rec fail");
                    return null;

                } else if (task.IsCanceled)
                {
                    UnityEngine.Debug.Log("get user rec cancel");
                    return null;
  
                } else // no other error cases
                {
                    string zodiacRecRaw = task.Result.GetRawJsonValue();
                    ZodiacRec zodiacRec = JsonUtility.FromJson<ZodiacRec>(zodiacRecRaw); // no idea if the pulled data is already formatted properly
                    return zodiacRec;
                }
            });

    }


    // track popularity of certain jewels
    public async void TrackPurchaseStatistics(string name, string itemPair, float price)
    {
        // checking if path exists, gets data if exists
        // else, return null.
        DataSnapshot snapshot = await UserManager.Instance.databaseRef
            .Child("stone_sales")
            .Child(name)
            .GetValueAsync()
            .ContinueWithOnMainThread( task =>
            {
                if (task.IsCanceled || task.IsFaulted) return null;
                return task.Result;
            });


        Jewel jewel;
        // run two seperate funcs depending on if data already exists or not
        if (snapshot != null)
        {
            jewel = new Jewel(1, price, DateTime.UtcNow);
            jewel.zodiacbuys = new int[12];
            jewel.pairings = new Dictionary<string, int> {};

            
        } else
        {
            string jewelRaw = snapshot.GetRawJsonValue();
            jewel = JsonUtility.FromJson<Jewel>(jewelRaw);
            jewel.last_purchase_time = DateTime.UtcNow;
            jewel.purchase_amount++;
        }

        // global code regardless or stored or not
        for (int i = 0; i < zodiacs.Length; i++)
        {
            if (zodiacs[i] == UserManager.Instance.zodiac)
            {
                jewel.zodiacbuys[i]++;
            } 
        }

        if (jewel.pairings.ContainsKey(itemPair))
        {
            jewel.pairings[itemPair]++;
        } else
        {
            jewel.pairings.Add(itemPair, 1);
        }

        // write to db
        // convert to json first
        string jewelJSON = JsonUtility.ToJson(jewel);

        // write
        await UserManager.Instance.databaseRef
            .Child("stone_sales")
            .Child(name)
            .SetRawJsonValueAsync(jewelJSON);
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