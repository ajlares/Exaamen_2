using System;
using UnityEngine;
using System.Collections.Generic;

using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

using UnityEngine.UI;
using TMPro;

public class ImageTracker : MonoBehaviour
{
    public ARTrackedImageManager trackedImages;
    public List<GameObject> ArPrefabs;
    public List<GameObject> prefabGeneratedsList;
    public static ImageTracker Instance;

    private void Awake()
    {
        trackedImages = GetComponent<ARTrackedImageManager>();
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }
    
    void OnEnable()
    {
        trackedImages.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        trackedImages.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        foreach (var trackedImage in eventArgs.added)
        {
            foreach (var arPrefab in ArPrefabs)
            {
                if (trackedImage.referenceImage.name == arPrefab.name)
                {
                    var newPrefab = Instantiate(arPrefab, trackedImage.transform);
                    prefabGeneratedsList.Add(newPrefab);
                }
            }
        }
        
        foreach (var trackedImage in eventArgs.updated)
        {
            foreach (var gameObject in prefabGeneratedsList)
            {
                if (gameObject.name == trackedImage.name)
                {
                    gameObject.SetActive(trackedImage.trackingState == TrackingState.Tracking);
                }
            }
        }
    }
}
public enum SelectValues
{
    Null,
    Rocks,
    Paper,
    Scissors,
}