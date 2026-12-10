using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.Rendering;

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
    }

    private void Start()
    {
        CreateButtons(0);
    }

    public void OpenUi()
    {
        if(selectedObject != null)
        {
            arUiCard.SetActive(true);
            selectedObject.GetComponent<ShopItem>().closeUI();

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

        Debug.Log(item);
        ArSpawnManager.Instance.itemIndex = item;

        foreach (Button button in spawnedButtons)
        {
            button.image.enabled = false;
        }

        if (spawnedButtons[item] != null)
        {
            spawnedButtons[item].image.enabled = true;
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
}
