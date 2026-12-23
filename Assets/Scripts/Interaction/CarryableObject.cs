using UnityEngine;

// Taşınabilir eşya. Oyuncu da NPC'ler de bu eşyayı tutabilir.
public class CarryableObject : MonoBehaviour
{
    [SerializeField] private string esyaAdi = "Eşya";

    private Collider col;
    private bool tutuluyor = false;

    public string EsyaAdi => esyaAdi;
    public bool TutuluyorMu => tutuluyor;

    private void Awake()
    {
        col = GetComponent<Collider>();
    }

    // Eşyayı verilen noktaya (oyuncunun ya da NPC'nin elinin üstü) bağla
    public void Tut(Transform nokta)
    {
        tutuluyor = true;
        if (col != null) col.enabled = false; // Taşınırken hiçbir şeye çarpmasın

        transform.SetParent(nokta);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    // Eşyayı verilen noktanın altındaki yüzeye (zemin veya tezgâh) bırak
    public void Birak(Vector3 nokta)
    {
        transform.SetParent(null);

        float yarimYukseklik = transform.localScale.y * 0.5f;
        Vector3 isinBaslangici = nokta + Vector3.up * 2f;

        if (col != null) col.enabled = false; // Işın kendi üstüne çarpıp eşyayı havada bırakmasın
        if (Physics.Raycast(isinBaslangici, Vector3.down, out RaycastHit hit, 10f, ~0, QueryTriggerInteraction.Ignore))
        {
            transform.position = hit.point + Vector3.up * yarimYukseklik;
        }
        else
        {
            transform.position = new Vector3(nokta.x, yarimYukseklik, nokta.z);
        }

        transform.rotation = Quaternion.identity;
        if (col != null) col.enabled = true;
        tutuluyor = false;
    }
}