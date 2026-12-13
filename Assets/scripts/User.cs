using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs;

public class User
{

    public string username;
    public string email;
    public DateTime birthday;
    public string zodiac;
    public Dictionary<int, int> customRings;

    public User(string usernameIn, string emailIn, DateTime dobDate, string zodiacIn)
    {
        username = usernameIn;
        email = emailIn;
        birthday = dobDate;
        zodiac = zodiacIn;
        customRings = new Dictionary<int, int>();

        Debug.Log(customRings);

    }

}
