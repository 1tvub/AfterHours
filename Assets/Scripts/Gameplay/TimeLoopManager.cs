using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Döngünün süresini, kazanma/kaybetme koşullarını ve yeniden başlatmayı yönetir.
public class TimeLoopManager : MonoBehaviour
{
    // static: sahne yeniden yüklense de silinmez
    public static int DonguSayisi = 1;


    // Editörde Domain Reload kapalı olduğu için static değişkenler Play'ler arasında silinmiyor.
    // Bu fonksiyon her Play başlangıcında otomatik çalışıp sayacı sıfırlar.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void StaticSifirla()
    {
        DonguSayisi = 1;
    }


    [Header("Süre")]
    [SerializeField] private float donguSuresi = 180f;

    [Header("Koşullar")]
    [SerializeField] private ItemReceiver dj;
    [SerializeField] private NPCRoutine teknisyen;
    [SerializeField] private Transform sesSistemiNoktasi;

    [Header("Arayüz")]
    [SerializeField] private TextMeshProUGUI sureText;
    [SerializeField] private TextMeshProUGUI hedefText;
    [SerializeField] private GameObject sonucPaneli;
    [SerializeField] private TextMeshProUGUI sonucText;

    private bool dogruKayitDJde = false;
    private bool sesSistemiHazir = false;
    private bool oyunBitti = false;

    private void OnEnable()
    {
        GameEvents.OnItemDelivered += TeslimOldu;
        GameEvents.OnNPCArrived += VarisOldu;
    }

    private void OnDisable()
    {
        GameEvents.OnItemDelivered -= TeslimOldu;
        GameEvents.OnNPCArrived -= VarisOldu;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        sonucPaneli.SetActive(false);
        HedefleriGuncelle();
    }

    private void Update()
    {
        // R: Döngüyü her an yeniden başlat
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            DonguyuYenidenBaslat();
            return;
        }

        if (oyunBitti || GameClock.Instance == null) return;


        // Görev henüz başlamadıysa (serbest keşif) sayaç yerine yönlendirme göster
        if (!GameClock.Instance.Calisiyor)
        {
            sureText.text = "DJ ile konuş";
            sureText.color = Color.white;
            return;
        }

        float kalan = Mathf.Max(0f, donguSuresi - GameClock.Instance.Zaman);

        int dakika = Mathf.FloorToInt(kalan / 60f);
        int saniye = Mathf.FloorToInt(kalan % 60f);
        sureText.text = dakika.ToString("00") + ":" + saniye.ToString("00");
        sureText.color = kalan <= 30f ? Color.red : Color.white; // Son 30 saniye kırmızı

        if (kalan <= 0f)
        {
            Bitir(false, "Süre doldu.\nHazırlıklar etkinliğe yetişmedi.");
        }
    }

    // Bir NPC eşya teslim aldığında
    private void TeslimOldu(ItemReceiver alici, CarryableObject esya)
    {
        if (alici != dj) return; // Sadece DJ'e yapılan teslimler bizi ilgilendiriyor

        if (esya.EsyaAdi == "DogruCD")
        {
            dogruKayitDJde = true;
            HedefleriGuncelle();
            KazanmaKontrol();
        }
        else
        {
            Bitir(false, "Yanlış kayıt DJ'e ulaştı.\nEtkinlikte yanlış kayıt çalındı.");
        }
    }

    // Bir NPC bir yere vardığında
    private void VarisOldu(NPCRoutine npc, Transform yer)
    {
        if (npc == teknisyen && yer == sesSistemiNoktasi)
        {
            sesSistemiHazir = true;
            HedefleriGuncelle();
            KazanmaKontrol();
        }
    }

    private void KazanmaKontrol()
    {
        if (dogruKayitDJde && sesSistemiHazir)
        {
            Bitir(true, "Yayın başladı!\nDoğru kayıt çalıyor.");
        }
    }

    private void HedefleriGuncelle()
    {
        hedefText.text =
            "DÖNGÜ " + DonguSayisi + "\n" +
                        (dogruKayitDJde ? "[x] " : "[  ] ") + "Afişteki kayıt DJ'e ulaşsın\n" +
            (sesSistemiHazir ? "[x] " : "[  ] ") + "Ses sistemi hazır";
    }

    private void Bitir(bool kazandi, string mesaj)
    {
        if (oyunBitti) return;
        oyunBitti = true;

        GameClock.Instance.Durdur();
        Time.timeScale = 0f; // Her şeyi dondur

        string baslik = kazandi ? "<color=#7CFF9E>BAŞARDIN</color>" : "<color=#FF7C7C>OLMADI</color>";
        sonucText.text = baslik + "\n\n" + mesaj + "\n\n<size=70%>R — Döngüyü yeniden başlat</size>";
        sonucPaneli.SetActive(true);

        Debug.Log((kazandi ? "KAZANDIN: " : "KAYBETTİN: ") + mesaj);
    }

    private void DonguyuYenidenBaslat()
    {
        DonguSayisi++;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}