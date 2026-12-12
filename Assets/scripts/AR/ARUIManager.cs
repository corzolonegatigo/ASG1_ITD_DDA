using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.Rendering;
using System.Data;
using JetBrains.Annotations;

public class ARUIManager : MonoBehaviour
{
    public static ARUIManager Instance;

    public GameObject selectedObject;

    [Header("UI Objects")]
    public GameObject arUiCard;
    public TMP_Text itemName;
    public TMP_Text itemDescription;

    public Button ringSection;
    public Button gemSection;

    public GameObject customItemButtonTemplate;
    public GameObject scrollContent;

    public List<Button> spawnedButtons = new List<Button>();

    public Button Ring1;
    public Button Ring2;

    public TMP_Text ShopItemName;
    public TMP_Text ShopItemDescription;
    public TMP_Text ShopItemPrice;
    public Image ShopItemIcon;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void OnEnable()
    {
        ringSection.onClick.AddListener(() => CategorySelect(0));
        gemSection.onClick.AddListener(() => CategorySelect(1));

        Ring1.onClick.AddListener(() => ShopChooseRing(31));
        Ring2.onClick.AddListener(() => ShopChooseRing(32));
    }

    private void Start()
    {
        CreateButtons(0);
    }

    public void OpenUi()
    {
        Debug.Log("whoa");
        if(selectedObject != null)
        {
            arUiCard.SetActive(true);
            selectedObject.GetComponent<ShopItem>().closeUI();

            itemName.text = selectedObject.GetComponent<ShopItem>().name;
            itemDescription.text = selectedObject.GetComponent<ShopItem>().description;
        }
    }

    public void CloseUi()
    {
        if(selectedObject != null)
        {
            arUiCard.SetActive(false);
        }
    }

    private void CategorySelect(int category)
    {
        ArSpawnManager.Instance.groupIndex = category;

        if (category == 0)
        {
            gemSection.image.enabled = false;
            ringSection.image.enabled = true;
        }
        else if (category == 1)
        {
            gemSection.image.enabled = true;
            ringSection.image.enabled = false;
        }

        CreateButtons(category);
    }

    private void ItemSelect(int item)
    {  
        ArSpawnManager.Instance.itemIndex = item;

        foreach (Button button in spawnedButtons)
        {
            button.image.enabled = false;
        }

        if (spawnedButtons[item] != null)
        {
            spawnedButtons[item].image.enabled = true;
        }

        if(selectedObject != null)
        {
            if ((ArSpawnManager.Instance.groupIndex == 0 && selectedObject.GetComponent<ShopItem>().type == ShopItem.itemType.customRing) || (ArSpawnManager.Instance.groupIndex == 1 && selectedObject.GetComponent<ShopItem>().type == ShopItem.itemType.customGem))
            {
                ArSpawnManager.Instance.replacement = true;
                ArSpawnManager.Instance.TrySpawnObject(selectedObject.transform.position, selectedObject.transform.rotation.eulerAngles);
                DeleteObject();
            }
            else
            {
                selectedObject.GetComponent<ShopItem>().closeUI();

                selectedObject = null;
            }
        }
    }

    private void CreateButtons(int category)
    {
        DeleteButtons();

        if (category == 0)
        {
            for (int i = 0; i < ArSpawnManager.Instance.ringObjects.Count; i++)
            {
                int index = i;

                Button newButton = Instantiate(customItemButtonTemplate, scrollContent.transform).GetComponent<Button>();

                newButton.onClick.AddListener(() => ItemSelect(index));
                spawnedButtons.Add(newButton);

                newButton.gameObject.transform.name = ArSpawnManager.Instance.ringObjects[index].GetComponent<ShopItem>().name;

                if (ArSpawnManager.Instance.ringObjects[index].GetComponent<ShopItem>().itemImage != null)
                    newButton.transform.Find("ItemDisplayImage").GetComponent<Image>().sprite = ArSpawnManager.Instance.ringObjects[index].GetComponent<ShopItem>().itemImage;
            }
        }
        else if (category == 1)
        {
            for (int i = 0; i < ArSpawnManager.Instance.gemObjects.Count; i++)
            {
                int index = i;

                Button newButton = Instantiate(customItemButtonTemplate, scrollContent.transform).GetComponent<Button>();

                newButton.onClick.AddListener(() => ItemSelect(index));
                spawnedButtons.Add(newButton);

                newButton.gameObject.transform.name = ArSpawnManager.Instance.gemObjects[index].GetComponent<ShopItem>().name;

                if (ArSpawnManager.Instance.gemObjects[index].GetComponent<ShopItem>().itemImage != null)
                    newButton.transform.Find("ItemDisplayImage").GetComponent<Image>().sprite = ArSpawnManager.Instance.gemObjects[index].GetComponent<ShopItem>().itemImage;
            }
        }
    }

    private void DeleteButtons()
    {
        foreach (Button button in spawnedButtons)
        {
            Destroy(button.gameObject);
        }

        spawnedButtons.Clear();
    }

    public void DeleteObject()
    {
        if(selectedObject == null)
        {
            //Show error message
        }
        else
        {
            switch (selectedObject.GetComponent<ShopItem>().type)
            {
                case ShopItem.itemType.customRing:
                    ArSpawnManager.Instance.spawnedRings.Remove(selectedObject);
                    break;
                case ShopItem.itemType.customGem:
                    ArSpawnManager.Instance.spawnedGems.Remove(selectedObject);
                    break;
            }

            Destroy(selectedObject.gameObject);
        }
    }

    public void ClearSpace()
    {
        if(ArSpawnManager.Instance.spawnedRings.Count == 0 && ArSpawnManager.Instance.spawnedGems.Count == 0)
        {
            //Display error UI
        }
        else
        {
            foreach (GameObject item in ArSpawnManager.Instance.spawnedRings)
            {
                Destroy(item);
            }

            foreach (GameObject item2 in ArSpawnManager.Instance.spawnedGems)
            {
                Destroy(item2);
            }

            ArSpawnManager.Instance.spawnedGems.Clear();
            ArSpawnManager.Instance.spawnedRings.Clear();
        }
    }

    public void SetArHeader()
    {
        foreach (Button button in spawnedButtons)
        {
            button.image.enabled = false;
        }

        scrollContent.transform.Find(selectedObject.GetComponent<ShopItem>().name).GetComponent<Image>().enabled = true;
    }

    public void ShopChooseRing(int showID)
    {
        ArSpawnManager.Instance.shopView = true;
        ArSpawnManager.Instance.itemToShowID = showID;

        ShopItemName.text = ArSpawnManager.Instance.prefabDatabase[showID].GetComponent<ShopItem>().name;
        ShopItemDescription.text = ArSpawnManager.Instance.prefabDatabase[showID].GetComponent<ShopItem>().description;
        ShopItemPrice.text = "Price: " + ArSpawnManager.Instance.prefabDatabase[showID].GetComponent<ShopItem>().price;
        ShopItemIcon.sprite = ArSpawnManager.Instance.prefabDatabase[showID].GetComponent<ShopItem>().itemImage;

        ArSpawnManager.Instance.EnterShopView();
    }
}
