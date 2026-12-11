using UnityEngine;
using System.Collections.Generic;
using UnityEditor.AdaptivePerformance.Editor;
using UnityEngine.UI;
using TMPro;

public class ArCartManager : MonoBehaviour
{
    public static ArCartManager Instance;

    public List<int> cart = new List<int>();
    public float totalPrice;
    public float finalPrice;

    public GameObject scrollObject;
    public GameObject itemTemplate;

    public List<GameObject> createdUiItems = new List<GameObject>();

    public Button pay;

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

    public void OpenCartMenu()
    {
        CloseCartMenu();

        createdUiItems.Clear();

        foreach (int i in cart)
        {
            int currentID = i;

            GameObject createdUI = Instantiate(itemTemplate, scrollObject.transform);

            Debug.Log(ArSpawnManager.Instance.prefabDatabase[i].GetComponent<ShopItem>().itemImage);
            if(ArSpawnManager.Instance.prefabDatabase[i].GetComponent<ShopItem>().itemImage != null)
            {
                createdUI.transform.Find("Horizontal Layout/ItemImage").GetComponent<Image>().sprite = ArSpawnManager.Instance.prefabDatabase[i].GetComponent<ShopItem>().itemImage;
            }

            createdUI.transform.Find("Horizontal Layout/Description/Name").GetComponent<TMP_Text>().text = ArSpawnManager.Instance.prefabDatabase[i].GetComponent<ShopItem>().name;
            createdUI.transform.Find("Horizontal Layout/Description/Description").GetComponent<TMP_Text>().text = ArSpawnManager.Instance.prefabDatabase[i].GetComponent<ShopItem>().description;
            createdUI.transform.Find("Horizontal Layout/Price").GetComponent<TMP_Text>().text = "" + ArSpawnManager.Instance.prefabDatabase[i].GetComponent<ShopItem>().price;
            createdUI.transform.Find("Horizontal Layout/Delete").GetComponent<Button>().onClick.AddListener(() => DeleteItem(currentID));
            createdUI.transform.name = "" + i;

            createdUiItems.Add(createdUI);
        }
    }

    public void DeleteItem(int id)
    {
        cart.Remove(id);

        OpenCartMenu();
    }

    public void CloseCartMenu()
    {
        foreach (GameObject removeItem in createdUiItems)
        {
            Destroy(removeItem);
        }
    }

    public void PayItems()
    {
        ArSpawnManager arSpawnManager = ArSpawnManager.Instance;
        for (int i = 0; i < cart.Count; i++)
        {
            ShopItem item = arSpawnManager.prefabDatabase[cart[i]].GetComponent<ShopItem>();

            if (item.type == ShopItem.itemType.shopItem)
            {
                DatabaseReadWrite.Instance.TrackPurchaseStatistics(item.name, "bundled", item.price);
            }
            else if (item.type != ShopItem.itemType.shopItem)
            {
                i++;
                ShopItem item2 = arSpawnManager.prefabDatabase[cart[i]].GetComponent<ShopItem>();
                DatabaseReadWrite.Instance.TrackPurchaseStatistics(item.name, item2.name, item.price+item2.price);
            }
        }

        cart.Clear();
    }
}
