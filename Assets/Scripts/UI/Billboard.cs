using UnityEngine;

// Yazının her zaman kameraya dönük durmasını sağlar (NPC dönse bile okunur).
public class Billboard : MonoBehaviour
{
    private Transform kamera;

    private void Start()
    {
        if (Camera.main != null) kamera = Camera.main.transform;
    }

    private void LateUpdate()
    {
        if (kamera != null) transform.rotation = kamera.rotation;
    }
}