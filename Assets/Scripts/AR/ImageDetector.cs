using Mono.Cecil;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ImageDetectoor : MonoBehaviour
{
    [SerializeField] private Vector3 prefabOffset;
    private ARTrackedImageManager aRTrackedImageManager;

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
            GameObject hologram = null;

            switch (image.referenceImage.name)
            {
                case "Doom":
                    GameObject prefab = Resources.Load<GameObject>("Prefabs/Doom/DoomHologram");
                    hologram = Instantiate(prefab, image.transform.position, Quaternion.Euler(0, -90, 0));
                    break;
            }

            if (hologram == null) return;
            hologram.transform.position = hologram.transform.position + (image.transform.up * 0.2f);
            hologram.transform.parent = GameObject.Find("Holograms").transform;
        }
    }
}