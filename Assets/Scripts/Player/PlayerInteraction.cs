using UnityEngine;
using UnityEngine.InputSystem;

// Oyuncunun eşya alma / bırakma işlemleri. Aynı anda tek eşya.
public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Transform tutmaNoktasi;        // Eşyanın taşınacağı yer (başın üstü)
    [SerializeField] private float etkilesimMesafesi = 1.6f;
    [SerializeField] private float birakmaMesafesi = 0.9f;

    private CarryableObject tasinanEsya;
    public CarryableObject TasinanEsya => tasinanEsya;

    // Teslim yapılan kare: aynı E basışıyla konuşma açılmasın diye
    public int SonTeslimKaresi { get; private set; } = -1;


    private void Update()
    {
        if (Keyboard.current == null) return;

        // F: Al / Bırak
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (tasinanEsya != null)
            {
                // Yakında boş bir yerleştirme noktası varsa oraya oturt, yoksa önüne bırak
                PlacementSlot slot = PlacementSlot.EnYakinBos(transform.position, 1.8f);

                if (slot != null)
                {
                    slot.Yerlestir(tasinanEsya);
                    Debug.Log("Yerleştirdin: " + tasinanEsya.EsyaAdi + " → " + slot.Etiket);
                    tasinanEsya = null;
                }
                else
                {
                    EsyayiBirak();
                }
            }
            else
            {
                EsyaAlmayiDene();
            }
        }

        // E: Elindeki eşyayı yakındaki NPC'ye teslim et
        if (Keyboard.current.eKey.wasPressedThisFrame && tasinanEsya != null)
        {
            TeslimEtmeyiDene();
        }
    }

    private void EsyaAlmayiDene()
    {
        // Görev başlamadan görev eşyaları alınamaz
        if (GameClock.Instance != null && !GameClock.Instance.Calisiyor) return;

        CarryableObject enYakin = EnYakinEsyayiBul();
        if (enYakin == null) return;

        tasinanEsya = enYakin;
        tasinanEsya.Tut(tutmaNoktasi);
        Debug.Log("Aldın: " + tasinanEsya.EsyaAdi);
    }

    private void EsyayiBirak()
    {
        Vector3 nokta = transform.position + transform.forward * birakmaMesafesi;
        tasinanEsya.Birak(nokta);
        Debug.Log("Bıraktın: " + tasinanEsya.EsyaAdi);
        tasinanEsya = null;
    }

    // Çevredeki en yakın, kimsenin tutmadığı eşyayı bul
    private CarryableObject EnYakinEsyayiBul()
    {
        Collider[] yakindakiler = Physics.OverlapSphere(transform.position, etkilesimMesafesi);

        CarryableObject enYakin = null;
        float enKisaMesafe = Mathf.Infinity;

        foreach (Collider c in yakindakiler)
        {
            CarryableObject esya = c.GetComponent<CarryableObject>();
            if (esya == null || esya.TutuluyorMu) continue;

            float mesafe = Vector3.Distance(transform.position, esya.transform.position);
            if (mesafe < enKisaMesafe)
            {
                enKisaMesafe = mesafe;
                enYakin = esya;
            }
        }

        return enYakin;
    }

    // Teslim sistemi için: eşyayı oyuncunun elinden çıkar ve geri döndür
    public CarryableObject EsyayiElindenAl()
    {
        CarryableObject esya = tasinanEsya;
        tasinanEsya = null;
        return esya;
    }

    // Çevrede bu eşyayı kabul eden bir NPC ara
    private void TeslimEtmeyiDene()
    {
        Collider[] yakindakiler = Physics.OverlapSphere(transform.position, etkilesimMesafesi);

        foreach (Collider c in yakindakiler)
        {
            ItemReceiver alici = c.GetComponent<ItemReceiver>();

            if (alici != null && alici.KabulEderMi(tasinanEsya))
            {
                alici.TeslimAl(EsyayiElindenAl());
                SonTeslimKaresi = Time.frameCount;
                return;
            }
        }

        Debug.Log("Yakında bu eşyayı isteyen kimse yok.");
    }

}