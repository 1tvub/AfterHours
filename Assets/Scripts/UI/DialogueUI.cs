using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Ekranın altındaki konuşma (altyazı) paneli. Satırları sırayla, daktilo efektiyle gösterir.
// v3: konuşanın portresi; önemli konuşmalarda tam ekran sinematik görsel.
public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    [System.Serializable]
    public class Portre
    {
        public string konusan;   // NPC adı (NPCRoutine.NpcAdi)
        public Sprite gorsel;
    }

    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI isimText;
    [SerializeField] private TextMeshProUGUI satirText;

    [Header("v3 (opsiyonel)")]
    [SerializeField] private Image portreImage;
    [SerializeField] private Portre[] portreler;
    [SerializeField] private Image sinematikImage;            // Tam ekran görsel (ör. DJ)
    [SerializeField] private RectTransform metinAlani;        // İsim + çizgi + satır grubu
    [SerializeField] private float portreliMetinX = 470f;     // Portre varken metin grubunun soldan konumu
    [SerializeField] private float sadeMetinX = 90f;
    [SerializeField] private float harfHizi = 55f;            // Saniyedeki harf

    private string[] satirlar;
    private int index;
    private Action bitinceYapilacak; // Konuşma bitince çağrılacak fonksiyon
    private float gorunenHarf;
    private bool yaziliyor;

    public bool Acik => panel.activeSelf;
    public string Konusan { get; private set; }   // Şu an konuşan NPC (konuşurken NPC yürümez)

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void Baslat(string konusan, string[] yeniSatirlar, Action bitince)
    {
        Baslat(konusan, yeniSatirlar, bitince, null);
    }

    public void Baslat(string konusan, string[] yeniSatirlar, Action bitince, Sprite sinematik)
    {
        if (yeniSatirlar == null || yeniSatirlar.Length == 0)
        {
            bitince?.Invoke();
            return;
        }

        satirlar = yeniSatirlar;
        index = 0;
        bitinceYapilacak = bitince;
        isimText.text = konusan;
        Konusan = konusan;

        // Sinematik görsel varsa tam ekran göster, portreyi gizle
        bool sinematikVar = sinematik != null && sinematikImage != null;
        if (sinematikImage != null)
        {
            sinematikImage.gameObject.SetActive(sinematikVar);
            if (sinematikVar) sinematikImage.sprite = sinematik;
        }

        Sprite p = sinematikVar ? null : PortreBul(konusan);
        if (portreImage != null)
        {
            portreImage.gameObject.SetActive(p != null);
            if (p != null) portreImage.sprite = p;
        }

        if (metinAlani != null)
        {
            Vector2 a = metinAlani.anchoredPosition;
            a.x = p != null ? portreliMetinX : sadeMetinX;
            metinAlani.anchoredPosition = a;
        }

        panel.SetActive(true);
        SatiriBaslat();
    }

    private Sprite PortreBul(string konusan)
    {
        if (portreler == null) return null;
        foreach (Portre p in portreler)
            if (p != null && p.konusan == konusan) return p.gorsel;
        return null;
    }

    private void SatiriBaslat()
    {
        satirText.text = satirlar[index];
        satirText.maxVisibleCharacters = 0;
        gorunenHarf = 0f;
        yaziliyor = true;
    }

    private void Update()
    {
        if (!yaziliyor || !panel.activeSelf) return;

        gorunenHarf += harfHizi * Time.unscaledDeltaTime;
        int toplam = satirText.textInfo != null ? satirText.textInfo.characterCount : satirlar[index].Length;
        if (toplam == 0) toplam = satirlar[index].Length;
        satirText.maxVisibleCharacters = Mathf.FloorToInt(gorunenHarf);
        if (gorunenHarf >= toplam) { satirText.maxVisibleCharacters = 99999; yaziliyor = false; }
    }

    public void Ilerle()
    {
        if (!Acik || satirlar == null) return;
        // Satır hâlâ yazılıyorsa önce tamamını göster
        if (yaziliyor)
        {
            satirText.maxVisibleCharacters = 99999;
            yaziliyor = false;
            return;
        }

        index++;

        if (index < satirlar.Length)
        {
            SatiriBaslat();
            return;
        }

        // Satırlar bitti: paneli kapat ve "bitince" fonksiyonunu çağır
        panel.SetActive(false);
        if (sinematikImage != null) sinematikImage.gameObject.SetActive(false);
        Action yapilacak = bitinceYapilacak;
        bitinceYapilacak = null;
        yapilacak?.Invoke();
    }
}
