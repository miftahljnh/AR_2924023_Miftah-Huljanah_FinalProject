using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Pasang di XR Origin (atau GameObject kosong) yang punya ARTrackedImageManager.
[RequireComponent(typeof(ARTrackedImageManager))]
public class TrackedImageHandler : MonoBehaviour
{
    [Header("Referensi")]
    [SerializeField] private GameObject motherboardPrefab;   // Prefab Motherboard
    [SerializeField] private ARObjectController controller;  // objek di scene (UI Manager)
    [SerializeField] private GameObject infoPanel;           // Panel info (opsional tampil saat tracked)

    private ARTrackedImageManager manager;
    private GameObject spawned; // hanya SATU instance -> tidak ada duplikasi saat Recover

    private void Awake()
    {
        manager = GetComponent<ARTrackedImageManager>();
        if (infoPanel != null) infoPanel.SetActive(false);
    }

    private void OnEnable()  { manager.trackedImagesChanged += OnChanged; }
    private void OnDisable() { manager.trackedImagesChanged -= OnChanged; }

    private void OnChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var img in args.added)   UpdateImage(img);
        foreach (var img in args.updated) UpdateImage(img);
        foreach (var img in args.removed) Hide();
    }

    private void UpdateImage(ARTrackedImage img)
    {
        if (img.trackingState == TrackingState.Tracking)
        {
            // Found / Recover: buat sekali, sesudahnya hanya aktifkan kembali
            if (spawned == null)
            {
                spawned = Instantiate(motherboardPrefab, img.transform);
                spawned.transform.localPosition = Vector3.zero;
                spawned.transform.localRotation = Quaternion.identity;
                if (controller != null) controller.SetTarget(spawned.transform);
            }
            else if (spawned.transform.parent != img.transform)
            {
                spawned.transform.SetParent(img.transform, false);
            }

            spawned.SetActive(true);
            if (infoPanel != null) infoPanel.SetActive(true);
            Debug.Log("[AR] Marker TRACKED: " + img.referenceImage.name);
        }
        else
        {
            // Lost (Limited / None)
            Hide();
        }
    }

    private void Hide()
    {
        if (spawned != null && spawned.activeSelf)
        {
            spawned.SetActive(false);
            Debug.Log("[AR] Marker LOST");
        }
        if (infoPanel != null) infoPanel.SetActive(false);
    }
}
