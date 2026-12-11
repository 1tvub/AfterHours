using UnityEngine;

// NPC'nin bir noktadan eşya alıp başka bir NPC'ye götürmesini sağlar (Kurye).
[RequireComponent(typeof(NPCRoutine))]
public class NPCCourier : MonoBehaviour
{
    [Header("Eşyayı alma")]
    [SerializeField] private Transform alisNoktasi;        // Buraya varınca çevresindeki eşyayı alır
    [SerializeField] private string[] alinacakEsyalar;      // Hangi eşyaları alabilir
    [SerializeField] private float aramaYaricapi = 2.5f;

    [Header("Teslim etme")]
    [SerializeField] private Transform teslimNoktasi;       // Buraya varınca teslim etmeye çalışır
    [SerializeField] private ItemReceiver teslimAlacakKisi; // Kime teslim edecek
    [SerializeField] private float teslimMesafesi = 3.5f;

    [SerializeField] private Transform tutmaNoktasi;

    private NPCRoutine rutin;
    private CarryableObject tasinanEsya;
    private bool teslimNoktasinda = false;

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

        if (yer == alisNoktasi) EsyaAl();
        else if (yer == teslimNoktasi) teslimNoktasinda = true;
    }

    private void EsyaAl()
    {
        Collider[] yakindakiler = Physics.OverlapSphere(alisNoktasi.position, aramaYaricapi);

        foreach (Collider c in yakindakiler)
        {
            CarryableObject esya = c.GetComponent<CarryableObject>();
            if (esya == null || esya.TutuluyorMu) continue;
            if (!AlabilirMi(esya)) continue;

            tasinanEsya = esya;
            esya.Tut(tutmaNoktasi);
            Debug.Log(rutin.NpcAdi + " aldı: " + esya.EsyaAdi);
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