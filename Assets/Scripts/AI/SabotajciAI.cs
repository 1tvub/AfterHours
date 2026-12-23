using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Selim: yıkım şirketinin adamı. Son yayını engellemek için o gece sırayla üç plan dener.
// Her plan bir saatte başlar; hedefe varınca koşullara bakar:
//  - Yanında tanık varsa (oyuncu ya da başka biri) vazgeçer.
//  - Pano kilitliyse / kaset yerinde değilse / yolu kapalıysa plan boşa çıkar.
//  - Aksi halde sabotaj başarılı olur ve döngü kaybedilir.
// Oyuncu yalnızca GÖRDÜĞÜ şeyleri Döngü Kaydı'nda ve İpucu Defteri'nde açık haliyle bulur.
[RequireComponent(typeof(NavMeshAgent))]
public class SabotajciAI : MonoBehaviour
{
    public enum PlanTuru { Pano, Kablo, Kaset, Bulusma, Degistir, Birak }

    [Serializable]
    public class Plan
    {
        public string ad = "Pano";
        public PlanTuru tur;
        public float baslamaZamani = 10f;
        public float sonZaman = 40f;            // Bu saate kadar varamazsa planı bırakır
        public Transform hedef;
        public Transform korunanNesne;          // Tanık kontrolü bu noktanın çevresinde yapılır
        public PlacementSlot slot;              // Pano: kilit yuvası / Kaset: kasetin durduğu yuva
        public string gerekenEsya = "Kilit";    // Pano: bu eşya yuvadaysa kilitli
        public string kasetEsyasi = "DogruCD";  // Kaset: çalınacak eşya
        public bool oyuncuTanik = false;        // Oyuncu yakındaysa da vazgeçsin mi
        public CarryableObject sahteEsya;       // Degistir/Birak: sahte kaset
        public PlacementSlot sahteKaynakSlot;   // Degistir: sahte kaset önce burada beklemeli (oyuncu alırsa plan bozulur)
        public string fisiltiKonusan = "Selim";  // Bulusma: oyuncu yakındaysa duyduğu konuşma
        [TextArea] public string[] fisiltiSatirlari;

        [TextArea] public string basariMesaji;     // Sonuç ekranı
        public string basariKaydiGoruldu;          // Döngü Kaydı (oyuncu gördüyse)
        public string basariKaydiGorulmedi;        // Döngü Kaydı (görmediyse)
        public string ipucuGoruldu;                // Gördüyse deftere
        public string ipucuGorulmedi;              // Görmese de çıkarılabilecek bilgi
        public string engelKaydi;                  // Plan boşa çıkınca (görüldüyse)
        public string engelIpucu;
    }

    [SerializeField] private string ad = "Selim";
    [SerializeField] private Plan[] planlar;
    [SerializeField] private Transform cikis;
    [SerializeField] private float tanikMesafesi = 3.2f;
    [SerializeField] private float gorusMesafesi = 7.5f;
    [SerializeField] private float yolaCikinciGorus = 9f;
    [SerializeField] private AudioClip sabotajSesi;

    public static SabotajciAI Instance { get; private set; }
    public int EngellenenSayisi { get; private set; }
    public int PlanSayisi => planlar != null ? planlar.Length : 0;
    public bool HepsiEngellendi => EngellenenSayisi >= PlanSayisi;
    public bool Basarili { get; private set; }
    public bool Tamamlandi => (planlar == null || sira >= planlar.Length || vazgecti) && !Basarili;
    public bool KasetDegisti { get; private set; }
    private bool vazgecti = false;
    private CarryableObject degisenGercek, degisenSahte;
    private PlacementSlot degisenSlot;

    // İtiraftan sonra: değiştirilen kaseti yerine koy
    public void GeriVer()
    {
        if (!KasetDegisti || degisenGercek == null || degisenSlot == null) return;
        if (degisenSahte != null) degisenSahte.gameObject.SetActive(false);
        degisenGercek.gameObject.SetActive(true);
        degisenSlot.Yerlestir(degisenGercek);
        KasetDegisti = false;
        if (LoopLog.Instance != null) LoopLog.Instance.Ekle(ad + " gerçek kaseti masaya geri koydu.");
        if (TimeLoopManager.Instance != null) TimeLoopManager.Instance.HedefleriYenile();
    }

    // Oyuncu ikna edince / itiraf edince: bütün planlarından vazgeçer
    public void Vazgec()
    {
        if (bitti) return;
        vazgecti = true;
        bitti = true;
        yolda = false;
        if (agent != null && agent.isOnNavMesh) agent.ResetPath();
        if (TimeLoopManager.Instance != null) TimeLoopManager.Instance.HedefleriYenile();
    }

    private NavMeshAgent agent;
    private Transform oyuncu;
    private int sira = 0;
    private bool yolda = false;
    private bool bitti = false;
    private float takilma;

    private void Awake()
    {
        Instance = this;
        agent = GetComponent<NavMeshAgent>();
        agent.angularSpeed = 720f;
        agent.acceleration = 10f;
    }

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p == null) p = GameObject.Find("Player");
        if (p != null) oyuncu = p.transform;
    }

    private bool OyuncuGoruyor(Vector3 nokta, float mesafe)
    {
        if (oyuncu == null) return false;
        Vector3 f = oyuncu.position - nokta; f.y = 0f;
        return f.magnitude <= mesafe;
    }

    public bool IlkPlanBitti => !fisilti && sira > 0;
    private bool fisilti;

    private void Update()
    {
        if (bitti || planlar == null || GameClock.Instance == null || !GameClock.Instance.Calisiyor) return;
        float t = GameClock.Instance.Zaman;

        // Fısıltı sürerken iki taraf da yerinde kalır
        if (fisilti)
        {
            if (DialogueUI.Instance == null || !DialogueUI.Instance.Acik) { fisilti = false; Debug.Log("[Sabotajcı] fısıltı bitti t=" + t); }
            else { if (agent != null && agent.isOnNavMesh) agent.isStopped = true; return; }
            if (agent != null && agent.isOnNavMesh) agent.isStopped = false;
        }

        if (sira >= planlar.Length) return;
        Plan p = planlar[sira];

        if (!yolda)
        {
            if (t < p.baslamaZamani) return;
            PlanaBasla(p);
            return;
        }

        // Konuşurken bekler (oyuncu onu oyalayabilir)
        bool konusuyor = DialogueUI.Instance != null && DialogueUI.Instance.Acik && DialogueUI.Instance.Konusan == ad;
        agent.isStopped = konusuyor;
        if (konusuyor) return;

        if (t > p.sonZaman)
        {
            bool g1 = OyuncuGoruyor(transform.position, gorusMesafesi);
            Kaydet(g1, ad + " " + p.ad.ToLower() + " için geç kaldı, vazgeçti.", null);
            Engellendi(p, g1 ? ad + " geç kalırsa planından vazgeçiyor." : null);
            return;
        }

        Vector3 fark = p.hedef.position - transform.position; fark.y = 0f;
        if (fark.magnitude <= 2.4f && agent.velocity.sqrMagnitude < 0.04f) takilma += Time.deltaTime; else takilma = 0f;
        bool vardi = (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.15f && fark.magnitude <= 1.0f) || takilma > 0.6f;
        if (vardi) Dene(p);
    }

    private void PlanaBasla(Plan p)
    {
        Debug.Log("[Sabotajcı] " + ad + " plana başladı: " + p.ad + " t=" + GameClock.Instance.Zaman);
        if (p.tur == PlanTuru.Degistir && p.sahteKaynakSlot != null && p.sahteEsya != null)
        {
            CarryableObject bekleyen = p.sahteKaynakSlot.Icerik;
            if (bekleyen != p.sahteEsya)
            {
                if (LoopLog.Instance != null) LoopLog.Instance.Ekle(p.engelKaydi);
                Engellendi(p, p.engelIpucu);
                return;
            }
            p.sahteEsya.Tut(transform);                 // cebine koydu
            p.sahteEsya.gameObject.SetActive(false);
        }

        NavMeshPath yol = new NavMeshPath();
        // Hedefte biri duruyorsa NavMesh orada oyulur: en yakın yürünebilir noktayı hedefle
        Vector3 hedefNokta = p.hedef.position;
        if (NavMesh.SamplePosition(p.hedef.position, out NavMeshHit yakinNokta, 2.2f, NavMesh.AllAreas)) hedefNokta = yakinNokta.position;
        bool bulundu = agent.CalculatePath(hedefNokta, yol);
        // Oyuncu (ya da başka biri) tam hedef noktada duruyorsa yol "eksik" görünür: hedefin dibine kadar
        // gidilebiliyorsa bu bir engel değildir, yanına gelip işine bakar.
        if (bulundu && yol.status == NavMeshPathStatus.PathPartial && yol.corners.Length > 0)
        {
            Vector3 son = yol.corners[yol.corners.Length - 1] - p.hedef.position; son.y = 0f;
            if (son.magnitude > 2.2f) bulundu = false;
        }
        else if (yol.status != NavMeshPathStatus.PathComplete) bulundu = false;
        if (!bulundu)
        {
            bool g2 = OyuncuGoruyor(transform.position, gorusMesafesi);
            Kaydet(g2, ad + " yolu kapalı buldu, " + p.ad.ToLower() + " planından vazgeçti.", null);
            Engellendi(p, g2 ? ad + " yolu tamamen kapalıysa planını bırakıyor." : null);
            return;
        }

        agent.isStopped = false;
        agent.SetPath(yol);
        yolda = true;
        takilma = 0f;
        Debug.Log(ad + " → " + p.ad + " (" + GameClock.Instance.Zaman.ToString("0.0") + " sn)");
        if (OyuncuGoruyor(transform.position, yolaCikinciGorus))
            IpucuDefteri.Ekle(ad + " " + LoopLog.ZamanYazisi(GameClock.Instance.Zaman) + " civarı " + HedefAdi(p) + " doğru yürüyor.");
    }

    private static string HedefAdi(Plan p)
    {
        switch (p.tur)
        {
            case PlanTuru.Pano: return "elektrik panosuna";
            case PlanTuru.Kablo: return "sahnenin ses kablosuna";
            case PlanTuru.Bulusma: return "pasaj girişine";
            case PlanTuru.Birak: return "banka";
            case PlanTuru.Degistir: return "DJ'in masasındaki kasete";
            default: return "müzik dükkânındaki kasete";
        }
    }

    private void Dene(Plan p)
    {
        yolda = false;
        Vector3 merkez = p.korunanNesne != null ? p.korunanNesne.position : p.hedef.position;
        bool goruldu = OyuncuGoruyor(merkez, gorusMesafesi);

        // Buluşma: zararsız görünür ama görülürse ipucu bırakır
        if (p.tur == PlanTuru.Bulusma)
        {
            Kaydet(goruldu, p.basariKaydiGoruldu, null, null);
            if (goruldu)
            {
                if (p.fisiltiSatirlari != null && p.fisiltiSatirlari.Length > 0 && DialogueUI.Instance != null && !DialogueUI.Instance.Acik)
                {
                    string ip = p.ipucuGoruldu;
                    fisilti = true;
                    Debug.Log("[Sabotajcı] fısıltı başladı acik=" + DialogueUI.Instance.Acik);
                    DialogueUI.Instance.Baslat(p.fisiltiKonusan, p.fisiltiSatirlari, () => IpucuDefteri.Ekle(ip));
                }
                else IpucuDefteri.Ekle(p.ipucuGoruldu);
            }
            SiradakiPlan();
            return;
        }

        if (p.tur == PlanTuru.Birak)
        {
            Debug.Log("[Sabotajcı] " + ad + " bıraktı t=" + GameClock.Instance.Zaman + " görüldü=" + goruldu);
            if (p.sahteEsya != null && p.slot != null)
            {
                p.sahteEsya.gameObject.SetActive(true);
                p.slot.Yerlestir(p.sahteEsya);
            }
            Kaydet(goruldu, p.basariKaydiGoruldu, null, null);
            if (goruldu) IpucuDefteri.Ekle(p.ipucuGoruldu);
            SiradakiPlan();
            return;
        }

        // 1) Tanık var mı?
        string tanik = TanikBul(merkez, p.oyuncuTanik);
        if (tanik != null)
        {
            Kaydet(goruldu, ad + " " + p.ad.ToLower() + " için geldi ama " + tanik + " oradaydı; geri çekildi.", null);
            Engellendi(p, goruldu ? ad + " yanında biri varken iş yapmıyor." : null);
            return;
        }

        // 2) Plana özel koşul
        switch (p.tur)
        {
            case PlanTuru.Pano:
                if (p.slot != null && p.slot.Icerik != null && p.slot.Icerik.EsyaAdi == p.gerekenEsya)
                {
                    Kaydet(goruldu, p.engelKaydi, null);
                    Engellendi(p, goruldu ? p.engelIpucu : null);
                    return;
                }
                break;

            case PlanTuru.Degistir:
                if (p.slot == null || p.slot.Icerik == null || p.slot.Icerik.EsyaAdi != p.kasetEsyasi)
                {
                    Kaydet(goruldu, p.engelKaydi, null);
                    Engellendi(p, goruldu ? p.engelIpucu : null);
                    return;
                }
                {
                    CarryableObject gercek = p.slot.Icerik;
                    degisenGercek = gercek; degisenSahte = p.sahteEsya; degisenSlot = p.slot;
                    gercek.gameObject.SetActive(false);
                    if (p.sahteEsya != null)
                    {
                        p.sahteEsya.gameObject.SetActive(true);
                        p.sahteEsya.transform.SetParent(null);
                        p.slot.Yerlestir(p.sahteEsya);
                    }
                    KasetDegisti = true;
                    Kaydet(goruldu, p.basariKaydiGoruldu, null, p.basariKaydiGorulmedi);
                    IpucuDefteri.Ekle(goruldu ? p.ipucuGoruldu : p.ipucuGorulmedi);
                    SiradakiPlan();
                }
                return;

            case PlanTuru.Kaset:
                if (p.slot == null || p.slot.Icerik == null || p.slot.Icerik.EsyaAdi != p.kasetEsyasi)
                {
                    Kaydet(goruldu, p.engelKaydi, null);
                    Engellendi(p, goruldu ? p.engelIpucu : null);
                    return;
                }
                break;
        }

        // 3) Sabotaj başarılı
        Basarili = true;
        Kaydet(goruldu, p.basariKaydiGoruldu, null, p.basariKaydiGorulmedi);
        IpucuDefteri.Ekle(goruldu ? p.ipucuGoruldu : p.ipucuGorulmedi);
        if (p.tur == PlanTuru.Kaset && p.slot != null && p.slot.Icerik != null)
            p.slot.Icerik.gameObject.SetActive(false);   // Kaseti cebine attı
        StartCoroutine(SabotajSonu(p, goruldu));
    }

    private string TanikBul(Vector3 merkez, bool oyuncuDahil = false)
    {
        if (oyuncuDahil && OyuncuGoruyor(merkez, tanikMesafesi)) return "sen";
        // Oyuncu tanık sayılmaz: Selim pasajın esnafından çekinir, yabancı bir gençten değil.
        foreach (NPCRoutine npc in FindObjectsByType<NPCRoutine>(FindObjectsSortMode.None))
        {
            if (npc.gameObject == gameObject) continue;
            Vector3 f = npc.transform.position - merkez; f.y = 0f;
            if (f.magnitude <= tanikMesafesi) return npc.NpcAdi;
        }
        return null;
    }

    private IEnumerator SabotajSonu(Plan p, bool goruldu)
    {
        bitti = true;
        if (sabotajSesi != null) AudioSource.PlayClipAtPoint(sabotajSesi, transform.position, 0.9f);

        if (p.tur == PlanTuru.Pano)
        {
            // Işıklar söner
            foreach (Light l in FindObjectsByType<Light>(FindObjectsSortMode.None))
                l.intensity *= l.type == LightType.Directional ? 0.25f : 0.05f;
            RenderSettings.ambientIntensity *= 0.3f;
        }

        yield return new WaitForSeconds(1.6f);
        if (TimeLoopManager.Instance != null)
            TimeLoopManager.Instance.Sabotaj(p.basariMesaji, goruldu ? p.basariKaydiGoruldu : p.basariKaydiGorulmedi);
    }

    private void Engellendi(Plan p, string ipucu)
    {
        EngellenenSayisi++;
        IpucuDefteri.Ekle(ipucu);
        SiradakiPlan();
    }

    private void SiradakiPlan()
    {
        yolda = false;
        sira++;
        if (TimeLoopManager.Instance != null) TimeLoopManager.Instance.HedefleriYenile();
        if (sira >= planlar.Length)
        {
            bitti = true;
            if (LoopLog.Instance != null && !KasetDegisti) LoopLog.Instance.Ekle(ad + " eli boş kaldı.");
            if (cikis != null) { agent.isStopped = false; agent.SetDestination(cikis.position); }
        }
    }

    private void Kaydet(bool goruldu, string metin, string ipucu, string gizli = "Pasajın bir köşesinde bir şeyler oldu.")
    {
        if (string.IsNullOrEmpty(metin) || LoopLog.Instance == null) return;
        string yaz = goruldu ? metin : gizli;
        if (!string.IsNullOrEmpty(yaz)) LoopLog.Instance.Ekle(yaz);
        if (!string.IsNullOrEmpty(ipucu)) IpucuDefteri.Ekle(ipucu);
    }
}
