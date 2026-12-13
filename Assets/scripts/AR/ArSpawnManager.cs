using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.XR.Interaction.Toolkit.Utilities;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEditor;
using UnityEditor.Search;
using UnityEngine.UI;

public class ArSpawnManager : MonoBehaviour
{
    public static ArSpawnManager Instance;

    [Header("Spawnable database")]
    public List<GameObject> ringObjects = new List<GameObject>();
    public List<GameObject> gemObjects = new List<GameObject>();
    public GameObject spawnedObject;

    public int itemToShowID = 0;

    [Header("AR Components")]
    //To determine where to spawn objects
    public XRRayInteractor ARinteractor;
    public Camera camera;
    public GameObject selectedObject;


    public int itemIndex;
    public int groupIndex;

    [Header("Flags")]
    private bool attemptSpawn;
    private bool everHadSelection;

    public List<GameObject> spawnedRings = new List<GameObject>();
    public List<GameObject> spawnedGems = new List<GameObject>();
    public GameObject shopSpawn;
    public List<GameObject> shopItems = new List<GameObject>();

    public Dictionary<int, GameObject> prefabDatabase = new Dictionary<int, GameObject>();

    public int shopViewSpawnCount = 0;


    [Header("Settings")]
    //Area in the view which can objects can be spawned
    public float viewportPeriphery = 0f;
    //Only spawn in viewport
    public bool onlySpawnInView = true;
    public bool replacement = false;

    public bool shopView = false;

    public bool imageView = false;

    public Button listener;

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

    void Start()
    {
        if (ARinteractor == null)
        {
            Debug.LogError("Missing AR Interactor reference, disabling component.", this);
            enabled = false;
        }

        SetUpDatabase();
    }

    void Update()
    {
        // Wait a frame after the Spawn Object input is triggered to actually cast against AR planes and spawn
        // in order to ensure the touchscreen gestures have finished processing to allow the ray pose driver
        // to update the pose based on the touch position of the gestures.
        if (attemptSpawn && !imageView)
        {
            attemptSpawn = false;

            // Cancel the spawn if the select was delayed until the frame after the spawn trigger.
            // This can happen if the select action uses a different input source than the spawn trigger.
            if (ARinteractor.hasSelection)
                return;

            // Don't spawn the object if the tap was over screen space UI.
            var isPointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(-1);
            if (!isPointerOverUI && ARinteractor.TryGetCurrentARRaycastHit(out var arRaycastHit))
            {
                if (!(arRaycastHit.trackable is ARPlane arPlane))
                    return;

                //Spawn code here
                TrySpawnObject(arRaycastHit.pose.position, arPlane.normal);
            }

            return;
        }

        var selectState = ARinteractor.logicalSelectState;

        //Check if theres a selection.
        if (selectState.wasPerformedThisFrame)
            everHadSelection = ARinteractor.hasSelection;

        //Checks if it ends up on a selection while dragging.
        else if (selectState.active)
            everHadSelection |= ARinteractor.hasSelection;

        attemptSpawn = false;

        //if the click is released
        if (selectState.wasCompletedThisFrame)
        {
            //No current selection and never had one
            attemptSpawn = !ARinteractor.hasSelection && !everHadSelection;

            //Make sure the item that is being spawned isnt more than 3!
            if (attemptSpawn && ((groupIndex == 0 && spawnedRings.Count >= 3) || (groupIndex == 1 && spawnedGems.Count >= 3)))
            {
                attemptSpawn = false;

                if (groupIndex == 0)
                {
                    //Open UI to say too many rings
                }
                else if (groupIndex == 1)
                {
                    //Open UI to say too many gems
                }
            }
        }
    }

    public void SetUpDatabase()
    {
        List<GameObject> tempData = new List<GameObject>();

        tempData.AddRange(gemObjects);
        tempData.AddRange(ringObjects);
        tempData.AddRange(shopItems);

        foreach(GameObject item in tempData)
        {
            prefabDatabase.Add(item.GetComponent<ShopItem>().itemID, item);
        }
    }

    public bool TrySpawnObject(Vector3 spawnPoint, Vector3 spawnNormal)
    {
        if (onlySpawnInView)
        {
            var inViewMin = viewportPeriphery;
            var inViewMax = 1f - viewportPeriphery;
            var pointInViewportSpace = camera.WorldToViewportPoint(spawnPoint);
            if (pointInViewportSpace.z < 0f || pointInViewportSpace.x > inViewMax || pointInViewportSpace.x < inViewMin ||
                pointInViewportSpace.y > inViewMax || pointInViewportSpace.y < inViewMin)
            {
                Debug.LogWarning("Object spawn point out of view and OnlySpawnInView is set to true.", this);
                return false;
            }
        }

        if(!shopView)
        {
            if (groupIndex == 0)
            {
                spawnedObject = Instantiate(ringObjects[itemIndex]);
                spawnedRings.Add(spawnedObject);
            }
            else if (groupIndex == 1)
            {
                spawnedObject = Instantiate(gemObjects[itemIndex]);
                spawnedGems.Add(spawnedObject);
            }
        }
        else if(shopView && shopViewSpawnCount == 0)
        {
            spawnedObject = Instantiate(prefabDatabase[itemToShowID]);
            shopSpawn = spawnedObject;

            shopViewSpawnCount++;
        }

        spawnedObject.transform.parent = transform;

        spawnedObject.transform.position = spawnPoint;

        if (camera == null)
        {
            camera = Camera.main;
        }

        if (replacement)
        {
            spawnedObject.transform.Rotate(spawnNormal);
            replacement = false;
        }
        else
        {
            var facePosition = camera.transform.position;
            var forward = facePosition - spawnPoint;
            BurstMathUtility.ProjectOnPlane(forward, spawnNormal, out var projectedForward);
            spawnedObject.transform.rotation = Quaternion.LookRotation(projectedForward, spawnNormal);
        }

        //objectSpawned?.Invoke(spawnedObject);
        return true;

    }

    public void EnterShopView()
    {

        listener = GameObject.Find("AddToCartShop").GetComponent<Button>();
        listener.onClick.AddListener(prefabDatabase[itemToShowID].gameObject.GetComponent<ShopItem>().AddToCart);
    }

    public void CloseShopView()
    {
        shopView = false;

        Destroy(shopSpawn);
        shopSpawn = null;
        shopViewSpawnCount = 0;

        listener.onClick.RemoveAllListeners();
    }

    public void EnterImageView()
    {
        imageView = true;
    }

    public void ExitImageView()
    {
        imageView = false;
    }
}
