using UnityEngine;

// Gün 2: sahte kaset (kanıt) DJ'e verilince ne olacağını yönetir.
// Oyuncu girişteki fısıltıyı duymuşsa DJ kuryeyi çağırır, kurye itiraf eder;
// duymamışsa DJ kasetin kimden geldiğini bilemez ve kimseyi suçlayamaz.
public class KostebekYonetici : MonoBehaviour
{
    [SerializeField] private ItemReceiver dj;
    [SerializeField] private SabotajciAI kurye;
    [SerializeField] private string kanitEsyasi = "YanlisCD";
    [SerializeField] private string gerekenIpucu;     // Fısıltı bilgisi
    [SerializeField] private string itirafIpucu;
    [TextArea] [SerializeField] private string[] djSuclama;
    [TextArea] [SerializeField] private string[] kuryeItiraf;
    [TextArea] [SerializeField] private string[] djBilmiyor;
    [SerializeField] private string bilmiyorIpucu;

    private void OnEnable() => GameEvents.OnItemDelivered += Teslim;
    private void OnDisable() => GameEvents.OnItemDelivered -= Teslim;

    private void Teslim(ItemReceiver alici, CarryableObject esya)
    {
        if (alici != dj || esya == null || esya.EsyaAdi != kanitEsyasi) return;
        if (LoopLog.Instance != null) LoopLog.Instance.Ekle("DJ'e etiketsiz kaseti gösterdin.");

        if (IpucuDefteri.Var(gerekenIpucu))
        {
            DialogueUI.Instance.Baslat("DJ", djSuclama, () =>
                DialogueUI.Instance.Baslat("Kurye", kuryeItiraf, Itiraf));
        }
        else
        {
            DialogueUI.Instance.Baslat("DJ", djBilmiyor, () => IpucuDefteri.Ekle(bilmiyorIpucu));
        }
    }

    private void Itiraf()
    {
        if (kurye != null) { kurye.Vazgec(); kurye.GeriVer(); }
        IpucuDefteri.Ekle(itirafIpucu);
        if (LoopLog.Instance != null) LoopLog.Instance.Ekle("Kurye her şeyi itiraf etti.");
        if (TimeLoopManager.Instance != null) TimeLoopManager.Instance.OlayOldu("itiraf");
    }
}
