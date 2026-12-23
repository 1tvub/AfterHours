using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Sağ üstte "GECE AKIŞI": gecenin olay döngüsü, saat saat.
// Oyuncunun gördüğü/öğrendiği olaylar açılır, bilinmeyenler "??:?? · ???" kalır.
// [Q] ile açılıp kapanır; kapalıyken yalnızca küçük bir başlık kalır.
// Geçmiş satırlar soluklaşır, sıradaki olay amber renkle vurgulanır.
public class AkisPaneli : MonoBehaviour
{
    [System.Serializable]
    public class Satir
    {
        public float saniye;            // Döngünün kaçıncı saniyesi
        public string metin;
        public string gerekenIpucu;     // Boşsa baştan görünür
    }

    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private Satir[] satirlar;
    [SerializeField] private float toplamSure = 80f;   // HUD saati gibi yayına kalan süreyi göster

    private TextMeshProUGUI baslik;
    private TextMeshProUGUI liste;
    private CanvasGroup grup;
    private RectTransform kutu;
    private Image zemin, cizgi;
    private float acilma;              // 0 kapalı, 1 açık (yumuşak geçiş)
    private static bool acik = false;  // Tercih döngüler arasında kalır

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Sifirla() => acik = false;

    private void Start()
    {
        RectTransform rt = gameObject.GetComponent<RectTransform>() ?? gameObject.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-44f, -44f);
        rt.sizeDelta = new Vector2(640f, 70f + 30f * (satirlar != null ? satirlar.Length : 0));
        grup = gameObject.AddComponent<CanvasGroup>();
        grup.blocksRaycasts = false;
        kutu = rt;
        zemin = gameObject.AddComponent<Image>();
        zemin.color = new Color32(0x14, 0x10, 0x0C, 0xC8);

        GameObject c = new GameObject("Cizgi", typeof(RectTransform), typeof(Image));
        c.transform.SetParent(transform, false);
        RectTransform crt = (RectTransform)c.transform;
        crt.anchorMin = new Vector2(0, 0); crt.anchorMax = new Vector2(0, 1); crt.pivot = new Vector2(0, 0.5f);
        crt.sizeDelta = new Vector2(4f, 0f);
        cizgi = c.GetComponent<Image>();
        cizgi.color = new Color32(0xD9, 0xA5, 0x5F, 0xFF);

        baslik = Yazi("Baslik", new Vector2(24f, -16f), new Vector2(600f, 26f), 17f);
        baslik.text = "GECE AKIŞI  <size=80%><color=#9A8C76>(yayına kalan)</color>";
        baslik.color = new Color32(0xD9, 0xA5, 0x5F, 0xFF);
        baslik.characterSpacing = 8f;
        liste = Yazi("Liste", new Vector2(24f, -50f), new Vector2(600f, 30f * (satirlar != null ? satirlar.Length : 0)), 20f);
        liste.lineSpacing = 8f;
        acilma = acik ? 1f : 0f;
    }

    private TextMeshProUGUI Yazi(string ad, Vector2 pos, Vector2 boyut, float punto)
    {
        GameObject g = new GameObject(ad, typeof(RectTransform));
        g.transform.SetParent(transform, false);
        RectTransform r = (RectTransform)g.transform;
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, 1f);
        r.anchoredPosition = pos; r.sizeDelta = boyut;
        TextMeshProUGUI t = g.AddComponent<TextMeshProUGUI>();
        t.fontSize = punto; t.color = new Color32(0xED, 0xE3, 0xCF, 0xFF);
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.overflowMode = TextOverflowModes.Ellipsis;
        if (font != null) t.font = font;
        return t;
    }

    private void Update()
    {
        if (liste == null || satirlar == null) return;
        bool diyalog = DialogueUI.Instance != null && DialogueUI.Instance.Acik;
        grup.alpha = Mathf.MoveTowards(grup.alpha, diyalog || Time.timeScale == 0f ? 0f : 1f, Time.unscaledDeltaTime * 6f);

        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame && !diyalog) acik = !acik;
        acilma = Mathf.MoveTowards(acilma, acik ? 1f : 0f, Time.unscaledDeltaTime * 7f);
        float k = acilma * acilma * (3f - 2f * acilma);
        kutu.sizeDelta = new Vector2(Mathf.Lerp(270f, 600f, k), Mathf.Lerp(50f, 66f + 28f * satirlar.Length, k));
        zemin.color = new Color(0.08f, 0.063f, 0.047f, Mathf.Lerp(0.74f, 0.86f, k));
        cizgi.color = new Color(0.85f, 0.65f, 0.37f, Mathf.Lerp(0.5f, 1f, k));
        baslik.text = acik ? "GECE AKIŞI  <size=80%><color=#9A8C76>yayına kalan · [Q] kapat</color></size>"
                           : "<color=#9A8C76>[Q]</color> GECE AKIŞI";
        liste.alpha = Mathf.Clamp01(k * 2f - 1f);
        if (acilma <= 0f) return;

        float t = GameClock.Instance != null ? GameClock.Instance.Zaman : 0f;
        bool sonrakiBulundu = false;
        string s = "";
        foreach (Satir r in satirlar)
        {
            bool acik = string.IsNullOrEmpty(r.gerekenIpucu);
            if (!acik) foreach (string ip in r.gerekenIpucu.Split('|')) if (IpucuDefteri.Var(ip.Trim())) { acik = true; break; }
            string saat = LoopLog.ZamanYazisi(Mathf.Max(0f, toplamSure - r.saniye));
            string satir = acik ? saat + "  " + r.metin : "<color=#8C7F6C>??:??  ???</color>";
            if (t > r.saniye + 2f) satir = "<color=#8C7F6C>" + (acik ? saat + "  " + r.metin : "??:??  ???") + "</color>";
            else if (!sonrakiBulundu)
            {
                sonrakiBulundu = true;
                satir = "<color=#D9A55F>› " + (acik ? saat + "  " + r.metin : "??:??  ???") + "</color>";
            }
            s += satir + "\n";
        }
        liste.text = s;
    }
}
