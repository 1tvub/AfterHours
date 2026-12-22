using UnityEngine;
using UnityEngine.AI;

// NPC'nin zamanlanmış rutinini yürütür ve hedefe vardığını duyurur.
[RequireComponent(typeof(NavMeshAgent))]
public class NPCRoutine : MonoBehaviour
{
    [System.Serializable]
    public class RutinAdimi
    {
        public string aciklama;      // Sadece bizim için not
        public float baslamaZamani;  // Görev saatinin kaçıncı saniyesinde yola çıksın
        public Transform hedef;      // Nereye yürüsün
    }

    [SerializeField] private string npcAdi = "NPC";
    [SerializeField] private RutinAdimi[] adimlar;
    [SerializeField] private float varisMesafesi = 0.75f;

    private NavMeshAgent agent;
    private int siradakiAdim = 0;
    private Transform mevcutHedef;
    private bool yolda = false;

    // Diğer scriptlerin okuyabileceği bilgiler
    public string NpcAdi => npcAdi;
    public Transform MevcutHedef => mevcutHedef;
    public bool Yolda => yolda;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        // Köşelerde yan yan kaymasın: hızlı dön, yumuşak hızlan
        agent.angularSpeed = 720f;
        agent.acceleration = 10f;
    }

    private bool konusmaIcinDurdu = false;

    private void Update()
    {
        RutinKontrol();
        KonusmaKontrol();
        VarisKontrol();
    }

    // Oyuncu bu NPC ile konuşurken NPC yolda durur (oyuncu NPC'yi "oyalayabilir")
    private void KonusmaKontrol()
    {
        bool konusuyor = DialogueUI.Instance != null && DialogueUI.Instance.Acik && DialogueUI.Instance.Konusan == npcAdi;
        if (konusuyor && yolda && !agent.isStopped)
        {
            agent.isStopped = true;
            konusmaIcinDurdu = true;
        }
        else if (!konusuyor && konusmaIcinDurdu)
        {
            agent.isStopped = false;
            konusmaIcinDurdu = false;
        }
    }

    // Sıradaki adımın saati geldi mi?
    private void RutinKontrol()
    {
        if (GameClock.Instance == null || !GameClock.Instance.Calisiyor) return;
        if (adimlar == null || siradakiAdim >= adimlar.Length) return;

        RutinAdimi adim = adimlar[siradakiAdim];

        if (GameClock.Instance.Zaman >= adim.baslamaZamani)
        {
            Debug.Log(npcAdi + " → " + adim.aciklama + " (" + GameClock.Instance.Zaman.ToString("F1") + " sn)");
            HedefeGit(adim.hedef);
            siradakiAdim++;
        }
    }

    // Rutini bitirir: kalan adımlar artık çalışmaz (ör. NPC'ye yeni bir görev verildiğinde)
    public void RutiniDurdur()
    {
        if (adimlar != null) siradakiAdim = adimlar.Length;
    }

    // NPC'yi bir noktaya gönderir. Başka scriptler de çağırabilir.
    public void HedefeGit(Transform hedef)
    {

        if (hedef == null) return;

        mevcutHedef = hedef;
        agent.isStopped = false;
        agent.SetDestination(hedef.position);
        yolda = true;
    }

    // Hedefe vardık mı?
    private float takilmaSuresi;

    private void VarisKontrol()
    {
        if (!yolda) return;
        if (agent.pathPending) return; // Yol hâlâ hesaplanıyor

        // Yükseklik farkını yok sayarak hedefe olan yatay mesafe
        Vector3 fark = mevcutHedef.position - transform.position;
        fark.y = 0f;

        // Hedefte başka bir karakter duruyorsa ajan tam noktaya basamaz: yakındaysa ve takıldıysa varmış say
        if (fark.magnitude <= 1.8f && agent.velocity.sqrMagnitude < 0.04f) takilmaSuresi += Time.deltaTime;
        else takilmaSuresi = 0f;
        bool yakinVeTakildi = takilmaSuresi > 0.6f;

        if ((agent.remainingDistance <= agent.stoppingDistance + 0.1f && fark.magnitude <= varisMesafesi) || yakinVeTakildi)
        {
            takilmaSuresi = 0f;
            yolda = false;
            Debug.Log(npcAdi + " VARDI: " + mevcutHedef.name);
            GameEvents.RaiseNPCArrived(this, mevcutHedef);
        }
    }
}