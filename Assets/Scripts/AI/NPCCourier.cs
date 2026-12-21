using UnityEngine;

// NPC'nin bir noktadan eşya alıp başka bir NPC'ye götürmesini sağlar (Kurye).
[RequireComponent(typeof(NPCRoutine))]
public class NPCCourier : MonoBehaviour
{
    [Header("Eşyayı alma")]
    [SerializeField] private Transform alisNoktasi;        // Buraya varınca çevresindeki eşyayı alır
    [SerializeField] private string[] alinacakEsyalar;      // Hangi eşyaları alabilir
    [SerializeField] private float aramaYaricapi = 2.5f;
    [SerializeField] private PlacementSlot alisSlotu;       // Atanırsa sadece buradaki eşyayı alır

    [Header("Teslim etme")]
    [SerializeField] private Transform teslimNoktasi;       // Buraya varınca teslim etmeye çalışır
    [SerializeField] private ItemReceiver teslimAlacakKisi; // Kime teslim edecek
    [SerializeField] private float teslimMesafesi = 3.5f;

    [SerializeField] private Transform tutmaNoktasi;

    private NPCRoutine rutin;
    private CarryableObject tasinanEsya;
    private bool teslimNoktasinda = false;
    private bool alisNoktasinda = false;

    private void Awake()
    {
        rutin = GetComponent<NPCRoutine>();
    }

    // Olaya abone ol / aboneliği bırak (sahne yeniden yüklenince hata olmasın diye)
    private void OnEnable()
    {
        GameEvents.OnNPCArrived += VarisOldu;
    }

    private void OnDisable()
    {
        GameEvents.OnNPCArrived -= VarisOldu;
    }

    // Herhangi bir NPC bir yere vardığında çağrılır
    private void VarisOldu(NPCRoutine npc, Transform yer)
    {
        if (npc != rutin) return; // Başka bir NPC'nin varışı, bizi ilgilendirmez

        if (yer == alisNoktasi)
        {
            alisNoktasinda = true;
            EsyaAl();
        }
        else if (yer == teslimNoktasi) teslimNoktasinda = true;
    }

    private void EsyaAl()
    {
        // Teslimat noktası atanmışsa sadece oradaki eşyaya bak
        if (alisSlotu != null)
        {
            CarryableObject e = alisSlotu.Icerik;

            if (e != null && AlabilirMi(e))
            {
                tasinanEsya = e;
                e.Tut(tutmaNoktasi);
                Debug.Log(rutin.NpcAdi + " teslimat noktasından aldı: " + e.EsyaAdi);
                GameEvents.RaiseNPCPickedUp(rutin, e);
            }
            else
            {
                Debug.Log(rutin.NpcAdi + " teslimat noktasında alınacak bir şey bulamadı.");
            }
            return;
        }

        Collider[] yakindakiler = Physics.OverlapSphere(alisNoktasi.position, aramaYaricapi);

        foreach (Collider c in yakindakiler)
        {
            CarryableObject esya = c.GetComponent<CarryableObject>();
            if (esya == null || esya.TutuluyorMu) continue;
            if (!AlabilirMi(esya)) continue;

            tasinanEsya = esya;
            esya.Tut(tutmaNoktasi);
            Debug.Log(rutin.NpcAdi + " aldı: " + esya.EsyaAdi);
            GameEvents.RaiseNPCPickedUp(rutin, esya);
            return;
        }

        Debug.Log(rutin.NpcAdi + " alınacak bir şey bulamadı.");
    }

    private bool AlabilirMi(CarryableObject esya)
    {
        foreach (string ad in alinacakEsyalar)
        {
            if (esya.EsyaAdi == ad) return true;
        }
        return false;
    }

    private void Update()
    {
        // Dükkândayken eli boşsa, yola çıkana kadar teslimat noktasını kontrol etmeye devam et
        if (alisNoktasinda)
        {
            if (rutin.MevcutHedef != alisNoktasi)
            {
                alisNoktasinda = false; // Yola çıktı
            }
            else if (tasinanEsya == null && alisSlotu != null &&
                     alisSlotu.Icerik != null && AlabilirMi(alisSlotu.Icerik))
            {
                EsyaAl();
            }
        }

        // Teslim noktasındaysa ve elinde eşya varsa, alıcı yaklaşınca teslim et
        if (!teslimNoktasinda || tasinanEsya == null || teslimAlacakKisi == null) return;

        float mesafe = Vector3.Distance(transform.position, teslimAlacakKisi.transform.position);

        if (mesafe <= teslimMesafesi && teslimAlacakKisi.KabulEderMi(tasinanEsya))
        {
            Debug.Log(rutin.NpcAdi + " teslim ediyor → " + teslimAlacakKisi.Rutin.NpcAdi);
            teslimAlacakKisi.TeslimAl(tasinanEsya);
            tasinanEsya = null;
        }
    }
}