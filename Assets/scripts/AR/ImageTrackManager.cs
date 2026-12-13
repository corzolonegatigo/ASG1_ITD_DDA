using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;


public class ImageTrackManager : MonoBehaviour
{
    [SerializeField]
    private ARTrackedImageManager trackedImageManager;

    [SerializeField]
    private GameObject[] placeablePrefabs;

    private Dictionary<string, int> prefabIndex = new Dictionary<string, int>()
    {
        {"TourmalineRing", 0},
        {"DiamondRing", 1}
    };

    private Dictionary<TrackableId, GameObject> spawnedPrefabs = new Dictionary<TrackableId, GameObject>();

    private Dictionary<GameObject, GameObject> spawnedObjects = new Dictionary<GameObject, GameObject>();

    private void Start()
    {

        if (trackedImageManager != null)
        {

            trackedImageManager.trackablesChanged.AddListener(OnImageChanged);
        }
    }

    void OnImageChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {

        foreach (ARTrackedImage trackedImage in eventArgs.added)
        {
            UpdateImage(trackedImage);
        }

        foreach (ARTrackedImage trackedImage in eventArgs.updated)
        {
            UpdateImage(trackedImage);
        }

        foreach (KeyValuePair<TrackableId, ARTrackedImage> lostObj in eventArgs.removed)
        {
            UpdateImage(lostObj.Value);
        }
    }

    void UpdateImage(ARTrackedImage trackedImage)
    {
        if (trackedImage != null && ArSpawnManager.Instance.imageView == true)
        {
            if (trackedImage.trackingState == TrackingState.Limited || trackedImage.trackingState == TrackingState.None)
            {
                //Deletes the object
                //Disable the associated content
                Destroy(spawnedPrefabs[trackedImage.trackableId]);
                spawnedObjects.Remove(spawnedPrefabs[trackedImage.trackableId]);
                spawnedPrefabs.Remove(trackedImage.trackableId);           
            }
            else if (trackedImage.trackingState == TrackingState.Tracking)
            {
                if (!spawnedPrefabs.ContainsKey(trackedImage.trackableId) && prefabIndex[trackedImage.referenceImage.name] != null)
                {
                    Debug.Log(trackedImage.gameObject.name + " is being tracked.");

                    //Creates the object, and links by ID. This way can check each image's ID and find the child component to remove.
                    GameObject newObject = Instantiate(placeablePrefabs[prefabIndex[trackedImage.referenceImage.name]]);
                    newObject.name = trackedImage.referenceImage.name;
                    spawnedPrefabs.Add(trackedImage.trackableId, newObject);
                    spawnedObjects.Add(newObject, placeablePrefabs[prefabIndex[trackedImage.referenceImage.name]]);

                    Debug.Log("Enabling associated content: " + spawnedPrefabs[trackedImage.trackableId].name);

                    //Sets parent, position and location
                    spawnedPrefabs[trackedImage.trackableId].transform.SetParent(trackedImage.transform);
                    spawnedPrefabs[trackedImage.trackableId].transform.localPosition = spawnedObjects[spawnedPrefabs[trackedImage.trackableId]].transform.localPosition;
                    spawnedPrefabs[trackedImage.trackableId].transform.localRotation = spawnedObjects[spawnedPrefabs[trackedImage.trackableId]].transform.localRotation;
                }
            }
        }
    }
}
