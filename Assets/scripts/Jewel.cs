using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs;

public class Jewel
{

    public int purchase_amount;
    public float price;
    public int[] zodiacbuys;
    public Dictionary<string, int> pairings;

    public Jewel(int purchaseIn, float priceIn)
    {
        purchase_amount = purchaseIn;
        price = priceIn;

    }

}
