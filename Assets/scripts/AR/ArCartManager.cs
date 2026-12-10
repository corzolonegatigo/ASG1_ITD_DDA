using UnityEngine;
using System.Collections.Generic;
using UnityEditor.AdaptivePerformance.Editor;

public class ArCartManager : MonoBehaviour
{
    public static ArCartManager Instance;

    public List<GameObject> cart = new List<GameObject>();
    public float totalPrice;
    public float finalPrice;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }
}
