using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Firebase.Database;
using Firebase.Extensions;
using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.Rendering;

public class DatabaseReadWrite : MonoBehaviour
{

    DatabaseReference databaseRef;

    public void Create()
    {
        UnityEngine.Debug.Log("hi");

    }
    


    void Start()
    {
        databaseRef = FirebaseDatabase.DefaultInstance.RootReference;
    }
}