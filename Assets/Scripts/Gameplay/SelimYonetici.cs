using UnityEngine;

// Gün 2, isteğe bağlı ikinci çözüm: Selim'in 1994'teki demo kasetini bulup ona götür.
// Selim buluşmayı bitirene kadar kaseti almaz. Alınca kuryeyi geri çağırır; etkisi 2026'da görünür.
public class SelimYonetici : MonoBehaviour
{
    [SerializeField] private ItemReceiver selim;
    [SerializeField] private SabotajciAI kurye;
    [SerializeField] private string esya = "SelimDemo";
    [SerializeField] private string etki = "selim";
    [SerializeField] private string ipucu;
    [TextArea] [SerializeField] private string[] selimIlk;
    [TextArea] [SerializeField] private string[] senSoz;
    [TextArea] [SerializeField] private string[] selimSon;
    [TextArea] [SerializeField] private string[] kuryeSoz;

    private void OnEnable() => GameEvents.OnItemDelivered += Teslim;
    private void OnDisable() => GameEvents.OnItemDelivered -= Teslim;

    private void Update()
    {
        if (selim != null) selim.Kapali = kurye != null && !kurye.IlkPlanBitti;
    }

    private void Teslim(ItemReceiver alici, CarryableObject e)
    {
        if (alici != selim || e == null || e.EsyaAdi != esya) return;
        if (kurye != null) { kurye.Vazgec(); kurye.GeriVer(); }
        DialogueUI d = DialogueUI.Instance;
        d.Baslat("Selim", selimIlk, () =>
            d.Baslat("Sen", senSoz, () =>
                d.Baslat("Selim", selimSon, () =>
                    d.Baslat("Kurye", kuryeSoz, Bitti))));
    }

    private void Bitti()
    {
        GecmisEtkisi.Ekle(etki);
        IpucuDefteri.Ekle(ipucu);
        if (LoopLog.Instance != null) LoopLog.Instance.Ekle("Selim kuryeyi geri çağırdı.");
        if (TimeLoopManager.Instance != null) TimeLoopManager.Instance.OlayOldu("itiraf");
    }
}
