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
        rt.anchoredPosition = new Vector2(44f, 34f);
        rt.sizeDelta = new Vector2(900f, 170f);

        float b = tusBoyu, a = 7f;
        // Hareket kümesi
        Etiket("HAREKET", new Vector2(0f, b * 2 + a + 10f));
        Ekle("W", Key.W, new Vector2(b + a, b + a), b);
        Ekle("A", Key.A, new Vector2(0f, 0f), b);
        Ekle("S", Key.S, new Vector2(b + a, 0f), b);
        Ekle("D", Key.D, new Vector2((b + a) * 2, 0f), b);

        float x = (b + a) * 3 + 34f;
        x = Grup("KOŞ", "Shift", Key.LeftShift, x, b * 1.9f);
        x = Grup("KONUŞ", "E", Key.E, x, b);
        x = Grup("AL · BIRAK", "F", Key.F, x, b);
        x = Grup("DEFTER", "H", Key.H, x, b);
        x = Grup("GERİ SAR", "R", Key.R, x, b);
        Grup("HARİTA", "Tab", Key.Tab, x, b * 1.5f);
    }

    private float Grup(string etiket, string harf, Key k, float x, float genislik)
    {
        Etiket(etiket, new Vector2(x, tusBoyu + 10f));
        Ekle(harf, k, new Vector2(x, 0f), genislik);
        return x + Mathf.Max(genislik, etiket.Length * 10.5f) + 22f;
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

    private void Etiket(string yazi, Vector2 konum)
    {
        GameObject t = new GameObject("Etiket_" + yazi, typeof(RectTransform));
        t.transform.SetParent(transform, false);
        RectTransform rt = (RectTransform)t.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.zero;
        rt.anchoredPosition = konum;
        rt.sizeDelta = new Vector2(160f, 22f);
        TextMeshProUGUI tm = t.AddComponent<TextMeshProUGUI>();
        tm.text = yazi; tm.fontSize = 16f; tm.color = Soluk; tm.characterSpacing = 6f;
        tm.alignment = TextAlignmentOptions.BottomLeft;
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
