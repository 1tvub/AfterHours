using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Ekranın sol altındaki klavye görünümlü kontrol paneli.
// Tuş kapakları WASD düzeninde; basılan tuş amber renkle aydınlanır ve hafifçe içeri çöker.
// Rehber (alıştırma) Vurgula() ile bir tuşu yanıp söndürebilir.
public class TusPaneli : MonoBehaviour
{
    public static TusPaneli Instance { get; private set; }

    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private Sprite kapakSprite;
    [SerializeField] private float tusBoyu = 52f;

    private static readonly Color Zemin = new Color32(0x1B, 0x16, 0x12, 0xD8);
    private static readonly Color Basili = new Color32(0xD9, 0xA5, 0x5F, 0xFF);
    private static readonly Color Krem = new Color32(0xED, 0xE3, 0xCF, 0xFF);
    private static readonly Color Soluk = new Color32(0xB3, 0xA5, 0x8E, 0xFF);
    private static readonly Color Koyu = new Color32(0x14, 0x10, 0x0C, 0xFF);

    private class Tus
    {
        public Key tus;
        public Image zemin;
        public Image golge;
        public RectTransform kapak;
        public TextMeshProUGUI yazi;
        public float basiklik;
    }

    private readonly List<Tus> tuslar = new List<Tus>();
    private readonly HashSet<Key> vurgulanan = new HashSet<Key>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        RectTransform rt = (RectTransform)transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.zero;
        rt.anchoredPosition = new Vector2(44f, 26f);
        rt.sizeDelta = new Vector2(900f, 190f);
        grup = gameObject.AddComponent<CanvasGroup>();
        grup.interactable = false; grup.blocksRaycasts = false;

        float b = tusBoyu, a = 7f;
        float alt = EtiketAlani + 6f;        // Tuşların alt kenarı (altında etiket şeridi)
        // Hareket kümesi: W üstte, A S D altta; "HAREKET" en altta ortalı
        Ekle("W", Key.W, new Vector2(b + a, alt + b + a), b);
        Ekle("A", Key.A, new Vector2(0f, alt), b);
        Ekle("S", Key.S, new Vector2(b + a, alt), b);
        Ekle("D", Key.D, new Vector2((b + a) * 2, alt), b);
        Etiket("HAREKET", 0f, b * 3 + a * 2);

        float x = (b + a) * 3 + 30f;
        x = Grup("KOŞ", "Shift", Key.LeftShift, x, b * 1.7f, alt);
        x = Grup("KONUŞ", "E", Key.E, x, b, alt);
        x = Grup("AL\nBIRAK", "F", Key.F, x, b, alt);
        x = Grup("DEFTER", "H", Key.H, x, b, alt);
        if (FindAnyObjectByType<AkisPaneli>() != null) x = Grup("AKIŞ", "Q", Key.Q, x, b, alt);
        x = Grup("GERİ\nSAR", "R", Key.R, x, b, alt);
        x = Grup("HARİTA", "Tab", Key.Tab, x, b * 1.4f, alt);

        // Açık zeminde de okunsun: tuşların arkasında koyu şerit
        GameObject z = new GameObject("Zemin", typeof(RectTransform), typeof(Image));
        z.transform.SetParent(transform, false);
        z.transform.SetAsFirstSibling();
        RectTransform zr = (RectTransform)z.transform;
        zr.anchorMin = zr.anchorMax = zr.pivot = Vector2.zero;
        zr.anchoredPosition = new Vector2(-16f, -12f);
        zr.sizeDelta = new Vector2(x + 18f, alt + b * 2f + a + 26f);
        z.GetComponent<Image>().color = new Color(0.075f, 0.062f, 0.058f, 0.66f);
    }

    private const float EtiketAlani = 40f;
    private const float SutunGenisligi = 74f;
    private CanvasGroup grup;

    // Tuş ortada, adı altında; sütun genişliği en az SutunGenisligi
    private float Grup(string etiket, string harf, Key k, float x, float genislik, float alt)
    {
        float sutun = Mathf.Max(genislik, SutunGenisligi);
        Ekle(harf, k, new Vector2(x + (sutun - genislik) * 0.5f, alt), genislik);
        Etiket(etiket, x, sutun);
        return x + sutun + 12f;
    }

    private void Ekle(string harf, Key k, Vector2 konum, float genislik)
    {
        // Gölge (tuşun alt kenarı) + kapak
        GameObject g = new GameObject("Tus_" + harf + "_Golge", typeof(RectTransform), typeof(Image));
        g.transform.SetParent(transform, false);
        RectTransform grt = (RectTransform)g.transform;
        grt.anchorMin = grt.anchorMax = grt.pivot = Vector2.zero;
        grt.anchoredPosition = konum + new Vector2(0f, -4f);
        grt.sizeDelta = new Vector2(genislik, tusBoyu);
        Image gi = g.GetComponent<Image>();
        gi.sprite = kapakSprite; gi.type = kapakSprite != null ? Image.Type.Sliced : Image.Type.Simple;
        gi.color = Koyu;

        GameObject c = new GameObject("Tus_" + harf, typeof(RectTransform), typeof(Image));
        c.transform.SetParent(transform, false);
        RectTransform crt = (RectTransform)c.transform;
        crt.anchorMin = crt.anchorMax = crt.pivot = Vector2.zero;
        crt.anchoredPosition = konum;
        crt.sizeDelta = new Vector2(genislik, tusBoyu);
        Image ci = c.GetComponent<Image>();
        ci.sprite = kapakSprite; ci.type = kapakSprite != null ? Image.Type.Sliced : Image.Type.Simple;
        ci.color = Zemin;
        Outline o = c.AddComponent<Outline>();
        o.effectColor = new Color32(0x5A, 0x4A, 0x38, 0xFF);
        o.effectDistance = new Vector2(1.5f, -1.5f);

        GameObject t = new GameObject("Harf", typeof(RectTransform));
        t.transform.SetParent(c.transform, false);
        RectTransform trt = (RectTransform)t.transform;
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;
        TextMeshProUGUI tm = t.AddComponent<TextMeshProUGUI>();
        tm.text = harf; tm.alignment = TextAlignmentOptions.Center;
        tm.fontSize = harf.Length > 1 ? 19f : 24f; tm.color = Krem;
        if (font != null) tm.font = font;

        tuslar.Add(new Tus { tus = k, zemin = ci, golge = gi, kapak = crt, yazi = tm });
    }

    private void Etiket(string yazi, float x, float genislik)
    {
        GameObject t = new GameObject("Etiket_" + yazi, typeof(RectTransform));
        t.transform.SetParent(transform, false);
        RectTransform rt = (RectTransform)t.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.zero;
        rt.anchoredPosition = new Vector2(x - 8f, 0f);
        rt.sizeDelta = new Vector2(genislik + 16f, EtiketAlani);
        TextMeshProUGUI tm = t.AddComponent<TextMeshProUGUI>();
        tm.text = yazi; tm.fontSize = 14f; tm.color = Color.Lerp(Soluk, Krem, 0.5f); tm.characterSpacing = 4f;
        tm.lineSpacing = -18f;
        tm.alignment = TextAlignmentOptions.Top;
        tm.textWrappingMode = TextWrappingModes.NoWrap;
        if (font != null) tm.font = font;
    }

    // Rehber: bu tuşlar yanıp sönsün (boş çağrı = vurguyu kaldır)
    public void Vurgula(params Key[] tus)
    {
        vurgulanan.Clear();
        foreach (Key k in tus) vurgulanan.Add(k);
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        float dt = Time.unscaledDeltaTime;

        // Konuşma ya da sonuç ekranı açıkken panel yumuşakça gizlenir
        bool gizle = (DialogueUI.Instance != null && DialogueUI.Instance.Acik) || Time.timeScale == 0f;
        if (grup != null) grup.alpha = Mathf.MoveTowards(grup.alpha, gizle ? 0f : 1f, dt * 6f);
        float nabiz = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f);

        foreach (Tus t in tuslar)
        {
            bool basili = kb != null && kb[t.tus].isPressed;
            if (t.tus == Key.LeftShift && kb != null) basili |= kb.rightShiftKey.isPressed;
            t.basiklik = Mathf.MoveTowards(t.basiklik, basili ? 1f : 0f, dt * 14f);

            Color renk = Color.Lerp(Zemin, Basili, t.basiklik);
            if (!basili && vurgulanan.Contains(t.tus)) renk = Color.Lerp(Zemin, Basili, 0.25f + 0.45f * nabiz);
            t.zemin.color = renk;
            t.yazi.color = Color.Lerp(Krem, Koyu, t.basiklik);
            Vector2 p = t.golge.rectTransform.anchoredPosition + new Vector2(0f, 4f);
            t.kapak.anchoredPosition = p + new Vector2(0f, -3f * t.basiklik);
        }
    }
}
