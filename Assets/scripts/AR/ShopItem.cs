using UnityEngine;
using System;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Samples.ARStarterAssets;
using UnityEngine.UI;
using JetBrains.Annotations;

public class ShopItem : MonoBehaviour
{
    XRSocketInteractor socketInteractor;
    XRGrabInteractable grabInteractable;

    public enum itemType
    {
        customRing,
        customGem,
        shopItem
    }

    public string name;
    public string description;
    public float price;
    public itemType type;
    public TMP_Text descriptionItem;
    public GameObject uiDisplay;
    public Button cartButton;
    public int itemID;

    public Button saveButton;


    //For custom item (Save the pair)
    public GameObject pair;

    public Sprite itemImage;

    private void Awake()
    {
        grabInteractable = gameObject.GetComponent<XRGrabInteractable>();

        switch (type)
        {
            case itemType.customRing:
                grabInteractable = gameObject.GetComponent<XRGrabInteractable>();
                socketInteractor = gameObject.GetComponent<XRSocketInteractor>();
                break;
        }
    }

    private void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(openUI);
        if (cartButton != null) 
        {
            cartButton.onClick.AddListener(AddToCart);
        }

        if (saveButton != null)
        {
            saveButton.onClick.AddListener(SaveRing);
        }

        uiDisplay.transform.Find("WorldCanvas").GetComponent<Canvas>().worldCamera = Camera.main;

        if(type == itemType.customRing)
        {
            socketInteractor.selectEntered.AddListener(PlaySFX);
        }
    }

    private void OnDisable()
    {
        grabInteractable.selectEntered.AddListener(openUI);

        if (cartButton != null)
        {
            cartButton.onClick.RemoveListener(AddToCart);
        }

        if (type == itemType.customRing)
        {
            socketInteractor.selectEntered.RemoveListener(PlaySFX);
        }
    }
    private void Update()
    {
        setUpUI();


        if(ARUIManager.Instance.selectedObject != gameObject)
        {
            closeUI();
        }
    }

    public void setUpUI()
    {
        uiDisplay.transform.LookAt(Camera.main.transform.position);
        if(descriptionItem != null)
        {
            descriptionItem.text = name;
        }
        
    }

    public void openUI(SelectEnterEventArgs args)
    {
        if(ArSpawnManager.Instance.shopView == false)
        {
            if (uiDisplay != null && args.interactorObject is XRRayInteractor)
            {
                ARUIManager.Instance.selectedObject = gameObject;
                uiDisplay.SetActive(true);

                if ((type == itemType.customRing && ArSpawnManager.Instance.groupIndex == 0) || (type == itemType.customGem && ArSpawnManager.Instance.groupIndex == 1))
                    ARUIManager.Instance.SetArHeader();
            }
        }
    }

    public void closeUI()
    {
        if (ArSpawnManager.Instance.shopView == false)
        {
            if (uiDisplay != null)
                uiDisplay.SetActive(false);
        }
    }

    public void AddToCart()
    {
        switch (type)
        {
            case itemType.customRing:
                if (socketInteractor.hasSelection)
                {
                    //Adds ring + gem as a whole
                    ArCartManager.Instance.cart.Add(itemID);
                    ArCartManager.Instance.cart.Add(socketInteractor.firstInteractableSelected.transform.gameObject.GetComponent<ShopItem>().itemID);
                }
                break;
            case itemType.customGem:
                if(grabInteractable.isSelected)
                {
                    foreach (var interactor in grabInteractable.interactorsSelecting)
                    {
                        if (interactor is XRSocketInteractor)
                        {
                            //Adds ring + gem as a whole
                            ArCartManager.Instance.cart.Add(itemID);
                            ArCartManager.Instance.cart.Add(interactor.transform.gameObject.GetComponent<ShopItem>().itemID);
                        }
                    }
                }
                break;
            case itemType.shopItem:
                ArCartManager.Instance.cart.Add(itemID);
                break;
        }
    }

    public void ExpandUI()
    {
        Debug.Log("im gonna say whoa");
        ARUIManager.Instance.OpenUi();
    }

    public void SaveRing()
    {
        switch (type)
        {
            case itemType.customRing:
                if (socketInteractor.hasSelection)
                {
                    //Adds ring + gem as a whole
                    UserManager.Instance.user.customRings.Add(itemID, socketInteractor.firstInteractableSelected.transform.gameObject.GetComponent<ShopItem>().itemID);
                }
                break;
            case itemType.customGem:
                if (grabInteractable.isSelected)
                {
                    foreach (var interactor in grabInteractable.interactorsSelecting)
                    {
                        if (interactor is XRSocketInteractor)
                        {
                            //Adds ring + gem as a whole
                            Debug.Log(UserManager.Instance.user.customRings);
                            UserManager.Instance.user.customRings.Add(itemID, interactor.transform.gameObject.GetComponent<ShopItem>().itemID);
                        }
                    }
                }
                break;
        }

        DatabaseReadWrite.Instance.WriteUser(UserManager.Instance.UID);
    }

    public void PlaySFX(SelectEnterEventArgs args)
    {
        AudioManager.Instance.sfxSource.clip = AudioManager.Instance.socketSound;
        AudioManager.Instance.sfxSource.time = 1f; // Start at 2 seconds
        AudioManager.Instance.sfxSource.Play();
    }
        
}
