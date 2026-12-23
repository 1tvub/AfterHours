using UnityEngine;
using UnityEngine.InputSystem;

// E: Yakındaki NPC ile konuş / konuşmayı ilerlet.
// Elinde eşya varken E teslim için kullanılır (PlayerInteraction).
[RequireComponent(typeof(PlayerInteraction))]
public class PlayerTalk : MonoBehaviour
{
    [SerializeField] private float mesafe = 1.8f;

    private PlayerInteraction etkilesim;

    private void Awake()
    {
        etkilesim = GetComponent<PlayerInteraction>();
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;
        if (DialogueUI.Instance == null) return;

        // Konuşma açıksa E sonraki satıra geçer
        if (DialogueUI.Instance.Acik)
        {
            DialogueUI.Instance.Ilerle();
            return;
        }

        if (Time.frameCount == etkilesim.SonTeslimKaresi) return; // Bu E basışı teslim için kullanıldı
        if (etkilesim.TasinanEsya != null) return; // Elinde eşya varken E teslim içindir

        NPCDialogue npc = EnYakinKonusulabilir();
        Ani ani = EnYakinAni();
        if (ani != null && (npc == null || Uzaklik(ani) < Uzaklik(npc))) ani.Incele();
        else if (npc != null) npc.Konus();
    }

    private float Uzaklik(Component c) => Vector3.Distance(transform.position, c.transform.position);

    private Ani EnYakinAni()
    {
        Ani enYakin = null;
        foreach (Collider c in Physics.OverlapSphere(transform.position, mesafe))
        {
            Ani a = c.GetComponent<Ani>();
            if (a != null && (enYakin == null || Uzaklik(a) < Uzaklik(enYakin))) enYakin = a;
        }
        return enYakin;
    }

    private NPCDialogue EnYakinKonusulabilir()
    {
        Collider[] yakindakiler = Physics.OverlapSphere(transform.position, mesafe);

        NPCDialogue enYakin = null;
        float enKisaMesafe = Mathf.Infinity;

        foreach (Collider c in yakindakiler)
        {
            NPCDialogue d = c.GetComponent<NPCDialogue>();
            if (d == null) continue;

            float m = Vector3.Distance(transform.position, d.transform.position);
            if (m < enKisaMesafe)
            {
                enKisaMesafe = m;
                enYakin = d;
            }
        }

        return enYakin;
    }
}