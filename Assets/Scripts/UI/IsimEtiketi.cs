using TMPro;
using UnityEngine;

// Karakter isimleri: yalnızca oyuncu yaklaşınca belirir, uzakta kaybolur; diyalogda gizlenir.
public class IsimEtiketi : MonoBehaviour
{
    [SerializeField] private float yakin = 4.2f, uzak = 6.5f;
    private TextMeshPro yazi;
    private Transform oyuncu;

    private void Start()
    {
        yazi = GetComponentInChildren<TextMeshPro>();
        GameObject p = GameObject.Find("Player");
        if (p != null) oyuncu = p.transform;
    }

    private void LateUpdate()
    {
        if (yazi == null || oyuncu == null) return;
        float hedef = 1f - Mathf.InverseLerp(yakin, uzak, Vector3.Distance(oyuncu.position, transform.position));
        if (DialogueUI.Instance != null && DialogueUI.Instance.Acik) hedef = 0f;
        yazi.alpha = Mathf.MoveTowards(yazi.alpha, hedef * 0.92f, Time.deltaTime * 4f);
    }
}
