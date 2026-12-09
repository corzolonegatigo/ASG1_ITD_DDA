using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs;

public class ZodiacRec
{
    public string name;
    public string desc;
    public string img_name;

    public ZodiacRec(string nameIn, string descIn, string imgIn, string zodiacIn)
    {
        name = nameIn;
        desc = descIn;
        img_name = imgIn;

    }

}
