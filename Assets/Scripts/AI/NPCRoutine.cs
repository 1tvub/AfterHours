using UnityEngine;
using UnityEngine.AI;

// NPC'nin zamanlanmış rutinini yürütür.
// Her adım: "Döngünün X. saniyesinde şu noktaya yürü."
[RequireComponent(typeof(NavMeshAgent))]
public class NPCRoutine : MonoBehaviour
{
    // [System.Serializable] sayesinde bu küçük sınıf Inspector'da görünür ve doldurulabilir
    [System.Serializable]
    public class RutinAdimi
    {
        public string aciklama;      // Sadece bizim için not (Console'da görünecek)
        public float baslamaZamani;  // Döngünün kaçıncı saniyesinde yola çıksın
        public Transform hedef;      // Nereye yürüsün
    }

    [SerializeField] private RutinAdimi[] adimlar;

    private NavMeshAgent agent;
    private int siradakiAdim = 0;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        // Bütün adımlar bittiyse yapacak bir şey yok
        if (adimlar == null || siradakiAdim >= adimlar.Length) return;

        // Sahne yükleneli kaç saniye oldu (döngü yeniden başlayınca 0'a döner)
        float zaman = Time.timeSinceLevelLoad;

        RutinAdimi adim = adimlar[siradakiAdim];

        if (zaman >= adim.baslamaZamani)
        {
            agent.SetDestination(adim.hedef.position);
            Debug.Log(name + " → " + adim.aciklama + " (" + zaman.ToString("F1") + " sn)");
            siradakiAdim++;
        }
    }
}