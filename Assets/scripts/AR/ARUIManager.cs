using UnityEngine;
using TMPro;

public class ARUIManager : MonoBehaviour
{
    public static ARUIManager Instance;

    public GameObject selectedObject;

    [Header("UI Objects")]
    public GameObject arUiCard;
    public TMP_Text itemName;
    public TMP_Text itemDescription;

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
}
