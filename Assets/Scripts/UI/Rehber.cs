using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Başlangıç (alıştırma) bölümünün adım adım rehberi.
// Sağ üstte "REHBER" kutusu: o an yapılacak tek şeyi söyler, ilgili tuşu klavye panelinde yanıp söndürür.
// Hareket/koşma/konuşma adımları döngüler arasında hatırlanır; eşya adımları sahnenin durumuna bakar.
public class Rehber : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset baslikFont;
    [SerializeField] private TMP_FontAsset metinFont;
    [SerializeField] private Transform afis;
    [SerializeField] private PlacementSlot teslimatSlotu;
    [TextArea] [SerializeField] private string[] acilisSatirlari =
    {
        "…Burası pasaj. Yıkılmamış. Işıklar yanıyor.",
        "Kaset… beni gerçekten 2004'e getirdi. Pasajın son gecesine."
    };

    private static int ogrenilen = 0;   // 0 yürü, 1 koş, 2 DJ ile konuş (döngüler arasında kalır)
    private static bool acilisGosterildi = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Sifirla() { ogrenilen = 0; acilisGosterildi = false; }

    // Test/video: kalıcı adımları ilerlet
    public static void Ilerlet(int seviye) { ogrenilen = Mathf.Max(ogrenilen, seviye); }

    private Transform oyuncu;
    private PlayerInteraction etkilesim;
    private Vector3 baslangic;
    private float kosmaSuresi;
    private bool kabloTeslim;
    private TextMeshProUGUI metin;
    private TextMeshProUGUI adimNo;
    private CanvasGroup grup;
    private string sonMetin;
    private float gecis;

    private bool cdTamam;   // Doğru CD teslimat noktasına kondu / kurye aldı / DJ'e ulaştı

    private void OnEnable()
    {
        GameEvents.OnItemDelivered += Teslim;
        GameEvents.OnNPCPickedUp += Alindi;
    }

    private void OnDisable()
    {
        GameEvents.OnItemDelivered -= Teslim;
        GameEvents.OnNPCPickedUp -= Alindi;
    }

    private void Teslim(ItemReceiver alici, CarryableObject esya)
    {
        if (esya == null) return;
        if (esya.EsyaAdi == "Ekipman") kabloTeslim = true;
        if (esya.EsyaAdi == "DogruCD") cdTamam = true;
    }

    private void Alindi(NPCRoutine npc, CarryableObject esya)
    {
        if (esya != null && esya.EsyaAdi == "DogruCD") cdTamam = true;
    }

    private void Start()
    {
        GameObject p = GameObject.Find("Player");
        oyuncu = p.transform;
        etkilesim = p.GetComponent<PlayerInteraction>();
        baslangic = oyuncu.position;
        KutuKur();

        if (!acilisGosterildi && TimeLoopManager.DonguSayisi == 1 && DialogueUI.Instance != null)
        {
            acilisGosterildi = true;
            Invoke(nameof(AcilisKonusmasi), 1.2f);
        }
    }

    private void AcilisKonusmasi()
    {
        if (DialogueUI.Instance != null && !DialogueUI.Instance.Acik)
            DialogueUI.Instance.Baslat("Sen", acilisSatirlari, null);
    }

    private void KutuKur()
    {
        Canvas c = GetComponentInParent<Canvas>();
        RectTransform rt = gameObject.GetComponent<RectTransform>();
        if (rt == null) rt = gameObject.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-44f, -44f);
        rt.sizeDelta = new Vector2(520f, 150f);
        grup = gameObject.AddComponent<CanvasGroup>();

        Image zemin = gameObject.AddComponent<Image>();
        zemin.color = new Color32(0x14, 0x10, 0x0C, 0xC8);

        GameObject cizgi = new GameObject("Cizgi", typeof(RectTransform), typeof(Image));
        cizgi.transform.SetParent(transform, false);
        RectTransform crt = (RectTransform)cizgi.transform;
        crt.anchorMin = new Vector2(0, 0); crt.anchorMax = new Vector2(0, 1); crt.pivot = new Vector2(0, 0.5f);
        crt.sizeDelta = new Vector2(4f, 0f); crt.anchoredPosition = Vector2.zero;
        cizgi.GetComponent<Image>().color = new Color32(0xD9, 0xA5, 0x5F, 0xFF);

        adimNo = Yazi("Baslik", new Vector2(26f, -18f), new Vector2(470f, 26f), 17f, new Color32(0xD9, 0xA5, 0x5F, 0xFF), baslikFont);
        adimNo.characterSpacing = 8f;
        metin = Yazi("Metin", new Vector2(26f, -50f), new Vector2(470f, 90f), 24f, new Color32(0xED, 0xE3, 0xCF, 0xFF), metinFont);
    }

    private TextMeshProUGUI Yazi(string ad, Vector2 pos, Vector2 boyut, float punto, Color renk, TMP_FontAsset f)
    {
        GameObject g = new GameObject(ad, typeof(RectTransform));
        g.transform.SetParent(transform, false);
        RectTransform r = (RectTransform)g.transform;
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, 1f);
        r.anchoredPosition = pos; r.sizeDelta = boyut;
        TextMeshProUGUI t = g.AddComponent<TextMeshProUGUI>();
        t.fontSize = punto; t.color = renk; t.textWrappingMode = TextWrappingModes.Normal;
        if (f != null) t.font = f;
        return t;
    }

    private void Update()
    {
        if (oyuncu == null) return;
        Keyboard kb = Keyboard.current;
        bool diyalog = DialogueUI.Instance != null && DialogueUI.Instance.Acik;
        bool saat = GameClock.Instance != null && GameClock.Instance.Calisiyor;

        // Kalıcı adımlar
        if (ogrenilen == 0 && Vector3.Distance(oyuncu.position, baslangic) > 1.5f) ogrenilen = 1;
        if (ogrenilen == 1 && kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed) &&
            (kb.wKey.isPressed || kb.aKey.isPressed || kb.sKey.isPressed || kb.dKey.isPressed))
        {
            kosmaSuresi += Time.deltaTime;
            if (kosmaSuresi > 0.5f) ogrenilen = 2;
        }
        if (ogrenilen == 2 && saat) ogrenilen = 3;

        string yazi; int no; Key[] tus;
        string slotEsya = teslimatSlotu != null && teslimatSlotu.Icerik != null ? teslimatSlotu.Icerik.EsyaAdi : "";
        string elde = etkilesim != null && etkilesim.TasinanEsya != null ? etkilesim.TasinanEsya.EsyaAdi : "";
        if (slotEsya == "DogruCD") cdTamam = true;
        bool afisGoruldu = afis != null && Vector3.Distance(oyuncu.position, afis.position) < 3.2f;

        if (diyalog) { yazi = "Konuşmayı E ile ilerlet."; no = Mathf.Max(1, ogrenilen + 1); tus = new[] { Key.E }; }
        else if (ogrenilen == 0) { yazi = "WASD ile yürü. Pasajı tanı."; no = 1; tus = new[] { Key.W, Key.A, Key.S, Key.D }; }
        else if (ogrenilen == 1) { yazi = "Shift'e basılı tutarak koş."; no = 2; tus = new[] { Key.LeftShift }; }
        else if (ogrenilen == 2) { yazi = "DJ müzik dükkânında (başında <color=#D9A55F>!</color> var). Yanına git, E ile konuş."; no = 3; tus = new[] { Key.E }; }
        else if (cdTamam && !kabloTeslim && elde != "Ekipman")
        { yazi = "Doğru kayıt yolda. Şimdi Usta'nın kablosu: elektronik servisin tezgâhında, F ile al."; no = 7; tus = new[] { Key.F }; }
        else if (cdTamam && !kabloTeslim)
        { yazi = "Kabloyu Usta'ya götür, yanındayken E ile teslim et."; no = 7; tus = new[] { Key.E }; }
        else if (cdTamam)
        { yazi = "Hazırsın. Gerisini izle: <color=#D9A55F>Tab</color> basılıyken bütün pasajı görürsün. Bir şey ters giderse <color=#D9A55F>R</color> ile geri sar."; no = 8; tus = new[] { Key.Tab, Key.R }; }
        else if (slotEsya == "YanlisCD" && elde != "YanlisCD" && !afisGoruldu && elde != "DogruCD")
        { yazi = "Hangi kayıt çalınacak? Dükkânların arasındaki afişe yaklaş, tarihi oku."; no = 4; tus = new[] { Key.W, Key.A, Key.S, Key.D }; }
        else if (slotEsya == "YanlisCD" && elde == "")
        { yazi = "Tezgâhtaki CD dünkü kayıt (12.12). Yanına git, F ile al."; no = 5; tus = new[] { Key.F }; }
        else if (elde == "YanlisCD")
        { yazi = "Yanlış CD'yi bir kenara F ile bırak."; no = 5; tus = new[] { Key.F }; }
        else if (slotEsya != "DogruCD" && elde != "DogruCD")
        { yazi = "Doğru kayıt (13.12) dükkânın rafında. F ile al."; no = 6; tus = new[] { Key.F }; }
        else if (elde == "DogruCD")
        { yazi = "Tezgâhtaki teslimat noktasına F ile koy. Kurye oradan alacak."; no = 6; tus = new[] { Key.F }; }
        else if (!kabloTeslim && elde != "Ekipman")
        { yazi = "Usta'nın kablosu elektronik servisin tezgâhında. F ile al."; no = 7; tus = new[] { Key.F }; }
        else if (!kabloTeslim)
        { yazi = "Kabloyu Usta'ya götür, yanındayken E ile teslim et."; no = 7; tus = new[] { Key.E }; }
        else
        { yazi = "Hazırsın. Gerisini izle: <color=#D9A55F>Tab</color> basılıyken bütün pasajı görürsün. Bir şey ters giderse <color=#D9A55F>R</color> ile geri sar."; no = 8; tus = new[] { Key.Tab, Key.R }; }

        if (yazi != sonMetin)
        {
            sonMetin = yazi;
            metin.text = yazi;
            adimNo.text = "REHBER · " + no + "/8";
            gecis = 0f;
        }
        gecis = Mathf.MoveTowards(gecis, 1f, Time.unscaledDeltaTime * 3f);
        grup.alpha = gecis;
        if (TusPaneli.Instance != null) TusPaneli.Instance.Vurgula(tus);
    }
}
