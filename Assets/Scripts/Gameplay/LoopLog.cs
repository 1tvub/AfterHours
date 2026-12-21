using System.Collections.Generic;
using UnityEngine;

// DÖNGÜ KAYDI
// Bu döngüde olan önemli olayları görev saatiyle (GameClock.Zaman) birlikte not eder.
// Sonuç ekranı bu listeyi gösterir; oyuncu bir sonraki denemesini buna bakarak planlar.
// Hiçbir olayı kendisi tetiklemez, sadece GameEvents'i DİNLER.
public class LoopLog : MonoBehaviour
{
    public static LoopLog Instance { get; private set; }

    // "Şu NPC şu noktaya varınca şunu yaz" kuralı
    [System.Serializable]
    public class VarisKaydi
    {
        public NPCRoutine npc;
        public Transform yer;
        public string metin;        // ör. "Teknisyen ses sistemine ulaştı."
    }

    // Kod adı → oyuncunun göreceği ad (ör. DogruCD → Gece Yarısı Seti · 13.12)
    [System.Serializable]
    public class EsyaAdi
    {
        public string kodAdi;
        public string gorunenAd;
    }

    public struct Olay
    {
        public float zaman;
        public string metin;
    }

    [SerializeField] private VarisKaydi[] varislar;
    [SerializeField] private EsyaAdi[] esyaAdlari;

    private readonly List<Olay> olaylar = new List<Olay>();

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        GameEvents.OnNPCArrived += VarisOldu;
        GameEvents.OnNPCPickedUp += NPCAldi;
        GameEvents.OnItemDelivered += TeslimOldu;
    }

    private void OnDisable()
    {
        GameEvents.OnNPCArrived -= VarisOldu;
        GameEvents.OnNPCPickedUp -= NPCAldi;
        GameEvents.OnItemDelivered -= TeslimOldu;
    }

    // Başka scriptler de kayda satır ekleyebilir (ör. TimeLoopManager: "Süre doldu.")
    public void Ekle(string metin)
    {
        float t = GameClock.Instance != null ? GameClock.Instance.Zaman : 0f;
        olaylar.Add(new Olay { zaman = t, metin = metin });
        Debug.Log("[Döngü Kaydı] " + ZamanYazisi(t) + "  " + metin);
    }

    // Son n olayı eskiden yeniye sırayla döndürür
    public List<Olay> SonOlaylar(int n)
    {
        int bas = Mathf.Max(0, olaylar.Count - n);
        return olaylar.GetRange(bas, olaylar.Count - bas);
    }

    public static string ZamanYazisi(float saniye)
    {
        int s = Mathf.FloorToInt(saniye);
        return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
    }

    // ---------- Dinlenen olaylar ----------

    private void VarisOldu(NPCRoutine npc, Transform yer)
    {
        if (varislar == null) return;

        foreach (VarisKaydi k in varislar)
        {
            if (k.npc == npc && k.yer == yer) Ekle(k.metin);
        }
    }

    private void NPCAldi(NPCRoutine npc, CarryableObject esya)
    {
        Ekle(npc.NpcAdi + " aldı: " + GorunenAd(esya));
    }

    private void TeslimOldu(ItemReceiver alici, CarryableObject esya)
    {
        Ekle(alici.Rutin.NpcAdi + " teslim aldı: " + GorunenAd(esya));
    }

    private string GorunenAd(CarryableObject esya)
    {
        if (esyaAdlari != null)
        {
            foreach (EsyaAdi e in esyaAdlari)
            {
                if (e.kodAdi == esya.EsyaAdi) return e.gorunenAd;
            }
        }
        return esya.EsyaAdi;
    }
}
