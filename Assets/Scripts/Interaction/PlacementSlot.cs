using UnityEngine;

// Sabit yerleştirme noktası: eşya buraya bırakılınca otomatik olarak ortalanır.
public class PlacementSlot : MonoBehaviour
{
    [SerializeField] private string etiket = "Teslimat noktası";
    [SerializeField] private CarryableObject baslangicEsyasi;   // Oyun başında burada duran eşya
    [SerializeField] private GameObject isaret;                 // Yerleştirilebilir olunca görünen işaret
    [SerializeField] private float isaretMesafesi = 1.8f;

    private CarryableObject icerik;
    private PlayerInteraction oyuncu;

    public string Etiket => etiket;

    public CarryableObject Icerik
    {
        get
        {
            // Eşyayı biri aldıysa nokta artık boştur
            if (icerik != null && icerik.TutuluyorMu) icerik = null;
            return icerik;
        }
    }

    public bool Bos => Icerik == null;

    private void Start()
    {
        oyuncu = FindAnyObjectByType<PlayerInteraction>();
        if (baslangicEsyasi != null) Yerlestir(baslangicEsyasi);
    }

    private void Update()
    {
        if (isaret == null || oyuncu == null) return;

        // İşaret: oyuncunun elinde eşya var, nokta boş ve oyuncu yakında
        bool goster = oyuncu.TasinanEsya != null && Bos &&
                      Vector3.Distance(oyuncu.transform.position, transform.position) <= isaretMesafesi;
        isaret.SetActive(goster);
    }

    public void Yerlestir(CarryableObject esya)
    {
        esya.Birak(transform.position); // Birak, noktanın tam altındaki yüzeye oturtur
        icerik = esya;
    }

    // Verilen konuma en yakın BOŞ yerleştirme noktasını bulur (yoksa null)
    public static PlacementSlot EnYakinBos(Vector3 konum, float mesafe)
    {
        PlacementSlot enYakin = null;
        float enKisa = mesafe;

        foreach (PlacementSlot slot in FindObjectsByType<PlacementSlot>())
        {
            if (!slot.Bos) continue;

            float m = Vector3.Distance(konum, slot.transform.position);
            if (m <= enKisa)
            {
                enKisa = m;
                enYakin = slot;
            }
        }
        return enYakin;
    }
}