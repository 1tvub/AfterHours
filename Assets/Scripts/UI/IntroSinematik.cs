using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Açılış sinematiği (2026): tezgâh → kaset → kasetçalar → Play → VHS bozulması → 13 Aralık 2004.
// Oyuncu her adımda E (veya Enter/Space) ile ilerler. Esc ile geçilebilir.
public class IntroSinematik : MonoBehaviour
{
    [System.Serializable]
    public class Adim
    {
        public Sprite gorsel;
        public Vector2 odak = new Vector2(0.5f, 0.5f);  // Yavaş yaklaşmanın merkezi (0-1)
        [TextArea] public string altyazi;
        public string ipucu;                            // ör. "Kaseti al"
        public string kosul;                            // GecmisEtkisi.Uygun: boş = her zaman
        public Color ton = Color.white;                 // 2026 değiştikçe soğuktan sıcağa
    }

    [SerializeField] private Image goruntu;
    [SerializeField] private CanvasGroup karartma;
    [SerializeField] private TextMeshProUGUI altyaziText;
    [SerializeField] private TextMeshProUGUI ipucuText;
    [SerializeField] private TextMeshProUGUI tarihText;
    [SerializeField] private TextMeshProUGUI tarihAltText;
    [SerializeField] private Adim[] adimlar;
    [SerializeField] private Sprite[] bozulmaKareleri;
    [SerializeField] private float yaklasma = 0.07f;          // Her adımda yüzde kaç yakınlaşsın

    [Header("Ses")]
    [SerializeField] private AudioSource ortam;
    [SerializeField] private AudioSource efekt;
    [SerializeField] private AudioClip tik, cizirti, statik;

    [SerializeField] private string sonrakiSahne = "Level_SonYayin";
    [SerializeField] private string tarihYazisi = "13 ARALIK 2004 · 23:41";
    [SerializeField] private string tarihAltYazisi = "Pasajın son gecesi.";
    [SerializeField] private bool bozulmaVar = true;          // Epilogda kaset bozulmadan biter

    [SerializeField] private bool yeniOyun = false;           // Açılış: önceki oyunun etkilerini sil
    [SerializeField] private bool ozetGoster = false;         // Epilog: bulunan anılar

    private bool gecildi;

    private void Start()
    {
        Time.timeScale = 1f;
        if (yeniOyun) GecmisEtkisi.Sifirla();
        tarihText.text = "";
        tarihAltText.text = "";
        ipucuText.text = "";
        altyaziText.text = "";
        StartCoroutine(Akis());
    }

    private void Update()
    {
        if (!gecildi && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            gecildi = true;
            StopAllCoroutines();
            StartCoroutine(Bitir(false));
        }
    }

    private IEnumerator Akis()
    {
        karartma.alpha = 1f;
        adimlar = System.Array.FindAll(adimlar, x => GecmisEtkisi.Uygun(x.kosul));

        for (int i = 0; i < adimlar.Length; i++)
        {
            Adim a = adimlar[i];
            goruntu.sprite = a.gorsel;
            goruntu.color = a.ton.a < 0.01f ? Color.white : a.ton;
            goruntu.rectTransform.pivot = a.odak;
            goruntu.rectTransform.localScale = Vector3.one;
            altyaziText.text = "";
            ipucuText.text = "";

            yield return Karart(1f, 0f, i == 0 ? 1.4f : 0.45f);
            yield return Daktilo(altyaziText, a.altyazi, 38f);

            ipucuText.text = "<color=#CB914C>[E]</color> " + a.ipucu;
            yield return BasilmasiniBekle();
            ipucuText.text = "";

            if (efekt != null && tik != null) efekt.PlayOneShot(tik, 0.8f);

            if (i < adimlar.Length - 1)
                yield return Karart(0f, 1f, 0.45f);
        }

        // Play: makaralar döner, cızırtı yükselir, görüntü bozulur
        altyaziText.text = "";
        if (!bozulmaVar) { yield return Karart(0f, 1f, 1.2f); yield return Bitir(true); yield break; }
        if (efekt != null && cizirti != null) efekt.PlayOneShot(cizirti, 0.9f);
        yield return Bekle(1.2f);

        if (efekt != null && statik != null) efekt.PlayOneShot(statik, 0.8f);
        for (int k = 0; k < bozulmaKareleri.Length; k++)
        {
            goruntu.sprite = bozulmaKareleri[k];
            goruntu.rectTransform.anchoredPosition = new Vector2(Random.Range(-8f, 8f), Random.Range(-4f, 4f));
            yield return Bekle(0.1f + Random.Range(0f, 0.06f));
        }
        goruntu.rectTransform.anchoredPosition = Vector2.zero;

        yield return Bitir(true);
    }

    private IEnumerator Bitir(bool tarihGoster)
    {
        karartma.alpha = 1f;
        ipucuText.text = "";
        altyaziText.text = "";
        if (ortam != null) ortam.Stop();

        if (tarihGoster)
        {
            yield return Bekle(0.6f);
            yield return Daktilo(tarihText, tarihYazisi, 14f);
            yield return Bekle(0.4f);
            string alt = tarihAltYazisi;
            if (ozetGoster) alt += "\nAnılar " + GecmisEtkisi.AniSayisi + "/" + GecmisEtkisi.ToplamAni + (GecmisEtkisi.Var("selim") ? "  ·  Selim affedildi" : "  ·  Selim'in hikâyesi yarım kaldı");
            yield return Daktilo(tarihAltText, alt, 26f);
            yield return Bekle(bozulmaVar ? 1.8f : 5f);
        }

        SceneManager.LoadScene(sonrakiSahne);
    }

    private IEnumerator Bekle(float s)
    {
        float t = 0f;
        while (t < s)
        {
            t += Time.deltaTime;
            Yakinlas();
            yield return null;
        }
    }

    private IEnumerator Karart(float bas, float son, float sure)
    {
        float t = 0f;
        while (t < sure)
        {
            t += Time.deltaTime;
            karartma.alpha = Mathf.Lerp(bas, son, t / sure);
            Yakinlas();
            yield return null;
        }
        karartma.alpha = son;
    }

    private IEnumerator Daktilo(TextMeshProUGUI hedef, string metin, float harfHizi)
    {
        hedef.text = metin;
        hedef.maxVisibleCharacters = 0;
        float n = 0f;
        while (n < metin.Length)
        {
            n += harfHizi * Time.deltaTime;
            hedef.maxVisibleCharacters = Mathf.FloorToInt(n);
            Yakinlas();
            if (GirdiVar()) break;
            yield return null;
        }
        hedef.maxVisibleCharacters = 99999;
        yield return null;
    }

    private IEnumerator BasilmasiniBekle()
    {
        while (!GirdiVar())
        {
            Yakinlas();
            yield return null;
        }
    }

    // Görsel her karede çok yavaşça odak noktasına doğru büyür
    private void Yakinlas()
    {
        float s = goruntu.rectTransform.localScale.x;
        s = Mathf.Min(1f + yaklasma, s + yaklasma * 0.12f * Time.deltaTime);
        goruntu.rectTransform.localScale = new Vector3(s, s, 1f);
    }

    public static bool DisaridanIlerle; // Editör testleri için

    private static bool GirdiVar()
    {
        if (DisaridanIlerle) { DisaridanIlerle = false; return true; }
        Keyboard k = Keyboard.current;
        return k != null && (k.eKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame);
    }
}
