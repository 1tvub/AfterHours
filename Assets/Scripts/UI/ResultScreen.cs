using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Döngü bittiğinde açılan sonuç ekranı.
// Başlık + sebep + hedeflerin durumu + Döngü Kaydı'ndan son olaylar + butonlar.
// TimeLoopManager.Bitir() tarafından Goster() ile açılır.
public class ResultScreen : MonoBehaviour
{
    [SerializeField] private TimeLoopManager dongu;
    [SerializeField] private GameObject panel;                 // Açılıp kapanan kısım

    [Header("Yazılar")]
    [SerializeField] private TextMeshProUGUI donguText;        // DÖNGÜ 02 / SON KAYIT
    [SerializeField] private TextMeshProUGUI baslikText;       // YAYIN KESİLDİ
    [SerializeField] private TextMeshProUGUI sebepText;
    [SerializeField] private TextMeshProUGUI hedeflerText;
    [SerializeField] private TextMeshProUGUI[] kayitSatirlari; // Döngü Kaydı satırları (yukarıdan aşağı)

    [Header("Butonlar")]
    [SerializeField] private Button tekrarButonu;
    [SerializeField] private TextMeshProUGUI tekrarYazisi;
    [SerializeField] private Button anaMenuButonu;
    [SerializeField] private Button sonrakiButonu;          // Opsiyonel: kazanınca sonraki bölüm

    [Header("Sonuç açılınca gizlenecek eski HUD parçaları")]
    [SerializeField] private GameObject[] gizlenecekler;

    [Header("Renkler")]
    [SerializeField] private Color basariRengi = new Color32(0xE7, 0xD6, 0xB5, 0xFF);
    [SerializeField] private Color hataRengi = new Color32(0xE5, 0xA0, 0x90, 0xFF);

    private bool kayitYenilenecek = false;

    public bool Acik => panel != null && panel.activeSelf;

    // Sebep metni uzarsa altındaki her şeyi (hedefler, kayıt, butonlar) aşağı kaydırmak için
    private readonly Dictionary<RectTransform, Vector2> tabanKonum = new Dictionary<RectTransform, Vector2>();
    private float sebepKutuYuksekligi;

    private void Awake()
    {
        RectTransform sr = sebepText.rectTransform;
        sebepKutuYuksekligi = sr.rect.height;
        foreach (Transform c in sr.parent)
        {
            RectTransform rt = c as RectTransform;
            if (rt == null || rt == sr) continue;
            if (rt.anchoredPosition.y < sr.anchoredPosition.y - 1f) tabanKonum[rt] = rt.anchoredPosition;
        }
        panel.SetActive(false);
        tekrarButonu.onClick.AddListener(() => dongu.DonguyuYenidenBaslat());
        anaMenuButonu.onClick.AddListener(() => dongu.AnaMenuyeDon());
        if (sonrakiButonu != null) sonrakiButonu.onClick.AddListener(() => dongu.SonrakiBolum());
    }

    public void Goster(bool kazandi, string sebep, bool hedef1, string hedef1Yazi, bool hedef2, string hedef2Yazi)
    {
        if (gizlenecekler != null)
        {
            foreach (GameObject g in gizlenecekler)
            {
                if (g != null) g.SetActive(false);
            }
        }

        donguText.text = (string.IsNullOrEmpty(dongu.BolumEtiketi) ? "" : dongu.BolumEtiketi + " · ") + "DÖNGÜ " + TimeLoopManager.DonguSayisi.ToString("00") + " / SON KAYIT";
        baslikText.text = kazandi ? "YAYIN BAŞLADI" : "YAYIN KESİLDİ";
        sebepText.text = sebep;
        sebepText.color = kazandi ? basariRengi : hataRengi;

        hedeflerText.text =
            (hedef1 ? "<color=#A7C5AA>[x]</color> " : "<color=#9F927F>[ ]</color> ") + hedef1Yazi + "\n" +
            (hedef2 ? "<color=#A7C5AA>[x]</color> " : "<color=#9F927F>[ ]</color> ") + hedef2Yazi;

        tekrarYazisi.text = kazandi ? "[R]  Baştan oyna" : "[R]  Yeniden dene";

        KayitlariDoldur();
        kayitYenilenecek = true; // Aynı karede gelen son olay da listeye girsin diye bir kare sonra tekrar doldur

        bool sonraki = kazandi && sonrakiButonu != null && dongu.SonrakiVar;
        if (sonrakiButonu != null) sonrakiButonu.gameObject.SetActive(sonraki);

        panel.SetActive(true);
        Yerlesim();

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(sonraki ? sonrakiButonu.gameObject : tekrarButonu.gameObject);
    }

    private void Yerlesim()
    {
        sebepText.ForceMeshUpdate();
        float fazla = Mathf.Max(0f, sebepText.preferredHeight - sebepKutuYuksekligi + 8f);
        foreach (var kv in tabanKonum)
            if (kv.Key != null) kv.Key.anchoredPosition = kv.Value - new Vector2(0f, fazla);
    }

    private void LateUpdate()
    {
        if (!kayitYenilenecek) return;
        kayitYenilenecek = false;
        KayitlariDoldur();
    }

    private void KayitlariDoldur()
    {
        List<LoopLog.Olay> olaylar = LoopLog.Instance != null
            ? LoopLog.Instance.SonOlaylar(kayitSatirlari.Length)
            : new List<LoopLog.Olay>();

        for (int i = 0; i < kayitSatirlari.Length; i++)
        {
            bool dolu = i < olaylar.Count;
            kayitSatirlari[i].gameObject.SetActive(dolu);
            if (!dolu) continue;

            kayitSatirlari[i].text = "<color=#CB914C>" + LoopLog.ZamanYazisi(olaylar[i].zaman) + "</color>   " +
                                     olaylar[i].metin;
        }
    }
}
