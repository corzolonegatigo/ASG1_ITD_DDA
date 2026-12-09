using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs;

public class Jewel
{

    public int purchase_amount;
    public float price;
    public DateTime last_purchase_time;
    public int[] zodiacbuys;
    public Dictionary<string, int> pairings;

    public Jewel(int purchaseIn, float priceIn, DateTime timeIn)
    {
        purchase_amount = purchaseIn;
        price = priceIn;
        last_purchase_time = timeIn;

    }

}
