using TMPro;
using UnityEngine;

// Oyuncunun elindeki veya yakınındaki nesnenin etiketini ve tuş ipucunu ekranda gösterir.
[RequireComponent(typeof(PlayerInteraction))]
public class InteractionPrompt : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI ipucuText;
    [SerializeField] private float mesafe = 1.6f;

    private PlayerInteraction etkilesim;

    private void Awake()
    {
        etkilesim = GetComponent<PlayerInteraction>();
    }

    private void Update()
    {
        // 1) Elinde bir şey varsa onun etiketini göster
        if (etkilesim.TasinanEsya != null)
        {
            Inspectable elindeki = etkilesim.TasinanEsya.GetComponent<Inspectable>();
            string etiket = elindeki != null ? elindeki.Etiket : etkilesim.TasinanEsya.EsyaAdi;

            ipucuText.text = "Elinde: " + etiket + "\n<size=70%>[F] Bırak    [E] Teslim et</size>";
            return;
        }

        // 2) Değilse yakındaki en yakın incelenebilir nesneyi göster
        Inspectable enYakin = EnYakinIncelenebilir();

        if (enYakin == null)
        {
            ipucuText.text = "";
            return;
        }

        bool tasinabilir = enYakin.GetComponent<CarryableObject>() != null;
        ipucuText.text = enYakin.Etiket + (tasinabilir ? "\n<size=70%>[F] Al</size>" : "");
    }

    private Inspectable EnYakinIncelenebilir()
    {
        Collider[] yakindakiler = Physics.OverlapSphere(transform.position, mesafe);

        Inspectable enYakin = null;
        float enKisaMesafe = Mathf.Infinity;

        foreach (Collider c in yakindakiler)
        {
            Inspectable ins = c.GetComponent<Inspectable>();
            if (ins == null) continue;

            float m = Vector3.Distance(transform.position, ins.transform.position);
            if (m < enKisaMesafe)
            {
                enKisaMesafe = m;
                enYakin = ins;
            }
        }

        return enYakin;
    }
}