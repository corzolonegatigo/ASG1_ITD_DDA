using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs;

public class User
{

    public string username;
    public string email;
    public DateTime birthday;
    public string zodiac;
    public UnityEngine.Object[] customRings;

    public User(string usernameIn, string emailIn, string birthdayStr, string zodiacIn)
    {
        username = usernameIn;
        email = emailIn;
        birthday = DateTime.Parse(birthdayStr);
        zodiac = zodiacIn;

    }

}
