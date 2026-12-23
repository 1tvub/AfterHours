using TMPro;
using UnityEngine;

// Oyuncunun elindeki veya yakınındaki nesnenin etiketini ve tuş ipucunu ekranda gösterir.
[RequireComponent(typeof(PlayerInteraction))]
public class InteractionPrompt : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI ipucuText;
    [SerializeField] private float mesafe = 1.8f;

    private PlayerInteraction etkilesim;

    private void Awake()
    {
        etkilesim = GetComponent<PlayerInteraction>();
    }

    private RectTransform zemin;

    private void Start()
    {
        // Yazının arkasına, uzunluğuna göre ayarlanan koyu bir şerit
        GameObject g = new GameObject("IpucuZemin", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        g.transform.SetParent(ipucuText.transform.parent, false);
        g.transform.SetSiblingIndex(ipucuText.transform.GetSiblingIndex());
        zemin = (RectTransform)g.transform;
        zemin.anchorMin = ipucuText.rectTransform.anchorMin;
        zemin.anchorMax = ipucuText.rectTransform.anchorMax;
        zemin.pivot = ipucuText.rectTransform.pivot;
        UnityEngine.UI.Image im = g.GetComponent<UnityEngine.UI.Image>();
        im.color = new Color(0.06f, 0.043f, 0.035f, 0.78f);
        im.raycastTarget = false;
    }

    private void LateUpdate()
    {
        bool var = !string.IsNullOrEmpty(ipucuText.text) && Time.timeScale > 0f;
        zemin.gameObject.SetActive(var);
        if (!var) return;
        Vector2 b = ipucuText.GetPreferredValues(ipucuText.text, ipucuText.rectTransform.rect.width, 0f);
        zemin.sizeDelta = b + new Vector2(52f, 24f);
        zemin.anchoredPosition = ipucuText.rectTransform.anchoredPosition - new Vector2(0f, 12f);
    }

    private void Update()
    {
        // Konuşma kutusu açıkken ipucu gösterme
        if (DialogueUI.Instance != null && DialogueUI.Instance.Acik)
        {
            ipucuText.text = "";
            return;
        }

        // 1) Elinde bir şey varsa onun etiketini göster
        if (etkilesim.TasinanEsya != null)
        {
            Inspectable elindeki = etkilesim.TasinanEsya.GetComponent<Inspectable>();
            string etiket = elindeki != null ? elindeki.Etiket : etkilesim.TasinanEsya.EsyaAdi;

            PlacementSlot slot = PlacementSlot.EnYakinBos(transform.position, 1.8f);
            string fTusu = slot != null ? "<color=#CB914C>[F]</color> Yerleştir: " + slot.Etiket : "<color=#CB914C>[F]</color> Bırak";

            // [E] sadece yakındaki biri bu eşyayı gerçekten kabul ediyorsa görünsün
            ItemReceiver alici = EnYakinAlici(etkilesim.TasinanEsya);
            string eTusu = alici != null ? "    <color=#CB914C>[E]</color> Teslim et: " + alici.Rutin.NpcAdi : "";

            ipucuText.text = "Elinde: " + etiket + "\n<size=85%>" + fTusu + eTusu + "</size>";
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
        bool konusulabilir = enYakin.GetComponent<NPCDialogue>() != null;

        string tuslar = "";
        bool gorevAktif = GameClock.Instance == null || GameClock.Instance.Calisiyor;
        if (tasinabilir) tuslar = gorevAktif ? "<color=#CB914C>[F]</color> Al" : "<color=#8A7A68>Görev başlamadan alınamaz</color>";
        else if (konusulabilir) tuslar = "<color=#CB914C>[E]</color> Konuş";
        else if (enYakin.GetComponent<Ani>() != null) tuslar = "<color=#CB914C>[E]</color> İncele";

        ipucuText.text = enYakin.Etiket + (tuslar != "" ? "\n<size=85%>" + tuslar + "</size>" : "");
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
    private ItemReceiver EnYakinAlici(CarryableObject esya)
    {
        foreach (Collider c in Physics.OverlapSphere(transform.position, mesafe))
        {
            ItemReceiver a = c.GetComponent<ItemReceiver>();
            if (a != null && a.KabulEderMi(esya)) return a;
        }
        return null;
    }

}