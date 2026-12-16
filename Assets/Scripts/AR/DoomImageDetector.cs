using Mono.Cecil;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class DoomImageDetectoor : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private Vector3 prefabOffset;
    private GameObject dragon;
    private ARTrackedImageManager aRTrackedImageManager;

    void Start()
    {
        if (prefab == null)
        {
            prefab = Resources.Load<GameObject>("Prefabs/DoomHologram");
        }
    }

    private void OnEnable()
    {
        aRTrackedImageManager = gameObject.GetComponent<ARTrackedImageManager>();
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
        foreach(ARTrackedImage image in obj.added)
        {
            if (image.referenceImage.name == "Doom")
            {
                Debug.Log("Tracked image detected: " + image.referenceImage.name);
                dragon = Instantiate(prefab, image.transform.position, Quaternion.Euler(0, -90, 0));
                dragon.transform.position = dragon.transform.position + (image.transform.up * 0.2f);
                Debug.Log("Dragon created!");
            }
        }
    }
}