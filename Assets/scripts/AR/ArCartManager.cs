using UnityEngine;
using System.Collections.Generic;
using UnityEditor.AdaptivePerformance.Editor;

public class ArCartManager : MonoBehaviour
{
    public static ArCartManager instance;

    public List<GameObject> cart = new List<GameObject>();
    public float totalPrice;
    public float finalPrice;

    public GameObject selectedObject;

    private void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }
}
