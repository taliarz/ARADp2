using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PrefabCreator : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    private ARTrackedImageManager aRTrackedImageManager;
    private bool gameLaunched = false;

    private void OnEnable()
    {
        aRTrackedImageManager = GetComponent<ARTrackedImageManager>();
        aRTrackedImageManager.trackablesChanged.AddListener(OnImageChanged);
    }

    private void OnDisable()
    {
        if (aRTrackedImageManager != null)
        {
            aRTrackedImageManager.trackablesChanged.RemoveListener(OnImageChanged);
        }
    }

    private void OnImageChanged(ARTrackablesChangedEventArgs<ARTrackedImage> obj)
    {
        if (gameLaunched) return;

        foreach (ARTrackedImage image in obj.added)
        {
            Debug.Log("Tracked image detected: " + image.referenceImage.name);
            gameManager.ShowGame();
            gameLaunched = true;
            break;
        }
    }
}