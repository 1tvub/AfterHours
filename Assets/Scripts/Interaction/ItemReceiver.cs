using UnityEngine;

// NPC'nin belirli eşyaları teslim alabilmesini sağlar.
[RequireComponent(typeof(NPCRoutine))]
public class ItemReceiver : MonoBehaviour
{
    [SerializeField] private string[] kabulEdilenEsyalar;   // Örn: "Ekipman"
    [SerializeField] private Transform tutmaNoktasi;        // NPC'nin başının üstü
    [SerializeField] private Transform teslimSonrasiHedef;  // Boşsa NPC yerinde kalır

    private NPCRoutine rutin;
    private CarryableObject elindekiEsya;

    public bool Kapali { get; set; }   // Şu an hiçbir şey kabul etmiyor
    public CarryableObject ElindekiEsya => elindekiEsya;
    public NPCRoutine Rutin => rutin;

    private void Awake()
    {
        rutin = GetComponent<NPCRoutine>();
    }

    // Bu NPC bu eşyayı kabul eder mi?
    public bool KabulEderMi(CarryableObject esya)
    {
        if (Kapali || esya == null || elindekiEsya != null) return false; // Eli doluysa almaz

        foreach (string ad in kabulEdilenEsyalar)
        {
            if (esya.EsyaAdi == ad) return true;
        }
        return false;
    }

    // Olay tetiklemeden eşyayı eline alır (final sahnesi)
    public void Al(CarryableObject esya)
    {
        elindekiEsya = esya;
        esya.Tut(tutmaNoktasi);
    }

    public void TeslimAl(CarryableObject esya)
    {
        elindekiEsya = esya;
        esya.Tut(tutmaNoktasi);

        Debug.Log(rutin.NpcAdi + " teslim aldı: " + esya.EsyaAdi);
        GameEvents.RaiseItemDelivered(this, esya);

        if (teslimSonrasiHedef != null)
        {
            rutin.RutiniDurdur(); // Yeni görevi var, eski rutine dönmesin
            rutin.HedefeGit(teslimSonrasiHedef);
        }
    }
}