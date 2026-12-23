using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Döngünün süresini, görev panelini, kazanma/kaybetme koşullarını ve yeniden başlatmayı yönetir.
public class TimeLoopManager : MonoBehaviour
{
    // static: sahne yeniden yüklense de silinmez
    public static int DonguSayisi = 1;
    public static TimeLoopManager Instance { get; private set; }

    // Editörde Domain Reload kapalı olduğu için her Play başında sıfırla
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void StaticSifirla()
    {
        DonguSayisi = 1;
    }

    [Header("Süre")]
    [SerializeField] private float donguSuresi = 90f;

    [Header("Koşullar")]
    [SerializeField] private ItemReceiver dj;
    [SerializeField] private NPCRoutine teknisyen;
    [SerializeField] private Transform sesSistemiNoktasi;

    [Header("Arayüz")]
    [SerializeField] private TextMeshProUGUI sureText;
    [SerializeField] private TextMeshProUGUI hedefText;
    [SerializeField] private GameObject sonucPaneli;
    [SerializeField] private TextMeshProUGUI sonucText;
    [SerializeField] private TextMeshProUGUI bildirimText;   // "GÖREV BAŞLADI" gibi kısa mesajlar
    [SerializeField] private GameObject djGorevIsareti;      // DJ'in başındaki "!"
    [SerializeField] private ResultScreen sonucEkrani;       // Yeni sonuç ekranı (boşsa eski SonucPaneli kullanılır)
    [SerializeField] private TextMeshProUGUI donguBaslikText;  // Yeni HUD: "DÖNGÜ 02" (boşsa eski görev başlığı kullanılır)
    [SerializeField] private RectTransform sureCubugu;          // Yeni HUD: sayacın altındaki ince çubuk

    [Header("Bölüm ayarları")]
    [SerializeField] private string gorevBasligi = "Son yayını zamanında başlat";
    [SerializeField] private string hedef1Yazi = "Afişteki kayıt DJ'e ulaşsın";
    [SerializeField] private string hedef2Yazi = "Usta kablosunu alsın";
    [TextArea] [SerializeField] private string ipucu1 = "Afişteki tarihe bak. Kurye, tezgâhtaki teslimat noktasında ne varsa onu götürür.";
    [TextArea] [SerializeField] private string ipucu2 = "Kablo, Usta'nın tezgâhında. Usta sahne ile dükkânı arasında gidip geliyor; kabloyu ona sen götür.";
    [TextArea] [SerializeField] private string kazanmaMesaji = "Son yayın başladı. Pasajda doğru kayıt çalıyor.\nDJ afişe bakıp bir an duraksadı...";
    [SerializeField] private bool sesDJdenOnceHazirOlmali = false;  // Bölüm 2: DJ sahneye çıktığında ses hazır olmalı
    [SerializeField] private NPCRoutine djRutin;
    [SerializeField] private Transform sahneNoktasi;
    [SerializeField] private string sonrakiSahne = "";            // Kazanınca "Sonraki bölüm" ile açılacak sahne
    [SerializeField] private bool yayinSaatindeKontrol = false;   // Sabotaj bölümü: sonuç süre bitince (yayın saatinde) belli olur
    [SerializeField] private string hedef3Yazi = "";              // Örn. "Selim'in planlarını boz"
    [SerializeField] private AudioClip ipucuSesi;
    [SerializeField] private string bolumEtiketi = "";             // Örn. "GÜN 1" (HUD ve sonuç ekranı)
    [SerializeField] private string istegeBagliYazi;                // Gün 2: "Selim'in demosunu ona götür"
    [SerializeField] private string istegeBagliEtki;
    [TextArea] [SerializeField] private string kazanmaMesajiEtkili;  // İsteğe bağlı görev yapıldıysa
    [SerializeField] private PlacementSlot kasetSlotu;            // Gün 2: kaset bu yuvada durursa "DJ'de" sayılır
    [SerializeField] private string hedef3Olay = "";
    [SerializeField] private string kanitEsyasi = "";              // Gün 2: DJ'e verilince kaybettirmez (KostebekYonetici işler)              // Doluysa 3. hedef bu olayla tamamlanır (ör. "itiraf")
    [TextArea] [SerializeField] private string kasetYokMesaji = "Saat 00:00. DJ sahnede ama elinde kaset yok.\nYayın hiç başlamadı.";
    [TextArea] [SerializeField] private string hedef3EksikMesaji = "";

    public string BolumEtiketi => bolumEtiketi;
    private readonly System.Collections.Generic.HashSet<string> olaylar = new System.Collections.Generic.HashSet<string>();

    public bool OlayVar(string ad) => olaylar.Contains(ad);

    public void OlayOldu(string ad)
    {
        if (string.IsNullOrEmpty(ad) || !olaylar.Add(ad)) return;
        HedefleriGuncelle();
        KazanmaKontrol();
    }

    private bool KasetHazir
    {
        get
        {
            if (dogruKayitDJde) return true;
            return kasetSlotu != null && kasetSlotu.Icerik != null && kasetSlotu.Icerik.EsyaAdi == "DogruCD";
        }
    }

    private bool Hedef3Tamam
    {
        get
        {
            if (!string.IsNullOrEmpty(hedef3Olay)) return olaylar.Contains(hedef3Olay);
            return SabotajciAI.Instance == null || SabotajciAI.Instance.Tamamlandi;
        }
    }

    public bool SonrakiVar => !string.IsNullOrEmpty(sonrakiSahne) && Application.CanStreamedLevelBeLoaded(sonrakiSahne);

    public void SonrakiBolum()
    {
        DonguSayisi = 1;
        IpucuDefteri.Temizle();
        Time.timeScale = 1f;
        SceneManager.LoadScene(sonrakiSahne);
    }

    private bool dogruKayitDJde = false;
    private bool sesSistemiHazir = false;
    private bool oyunBitti = false;
    private bool gorevBasladi = false;
    private bool ipucuAcik = false;
    private float bildirimSayaci = 0f;

    private void Awake()
    {
        Instance = this;
    }

    public void HedefleriYenile()
    {
        HedefleriGuncelle();
        KazanmaKontrol();
    }

    public void IpucuAcKapa()
    {
        ipucuAcik = !ipucuAcik;
        HedefleriGuncelle();
    }

    public void Sabotaj(string mesaj, string kayit)
    {
        Bitir(false, mesaj, "Yayın sabote edildi.");
    }

    private void IpucuGeldi(string ipucu)
    {
        Bildir("YENİ İPUCU\n<size=72%>" + ipucu + "</size>");
        if (ipucuSesi != null && Camera.main != null) AudioSource.PlayClipAtPoint(ipucuSesi, Camera.main.transform.position, 0.6f);
        HedefleriGuncelle();
    }

    private void OnEnable()
    {
        IpucuDefteri.OnYeniIpucu += IpucuGeldi;
        GameEvents.OnItemDelivered += TeslimOldu;
        GameEvents.OnNPCArrived += VarisOldu;
    }

    private void OnDisable()
    {
        IpucuDefteri.OnYeniIpucu -= IpucuGeldi;
        GameEvents.OnItemDelivered -= TeslimOldu;
        GameEvents.OnNPCArrived -= VarisOldu;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        IpucuDefteri.DonguBasladi(); GecmisEtkisi.DonguBasladi();
        if (sonucPaneli != null) sonucPaneli.SetActive(false);
        if (bildirimText != null) bildirimText.text = "";
        YaziZemini.Ekle(new Vector2(22f, 18f), 0.74f, hedefText, donguBaslikText);
        YaziZemini.Ekle(new Vector2(26f, 14f), 0.78f, bildirimText);
        YaziZemini.Ekle(new Vector2(24f, 8f), 0.62f, sureText);
        HedefleriGuncelle();
    }

    private void Update()
    {
        if (Keyboard.current != null)
        {
            // R: Döngüyü her an yeniden başlat
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                DonguyuYenidenBaslat();
                return;
            }

            // H: İpucunu aç / kapat
            if (Keyboard.current.hKey.wasPressedThisFrame) IpucuAcKapa();
        }

        BildirimGuncelle();

        if (oyunBitti || GameClock.Instance == null) return;

        // Serbest keşif: saat durmuş
        if (!GameClock.Instance.Calisiyor)
        {
            sureText.text = "—:—";
            sureText.color = new Color(0.906f, 0.839f, 0.71f, 0.5f);
            CubuguAyarla(1f, false);

            if (GameClock.Instance.GeriSayim > 0f)
            {
                // R sonrası döngü başı geri sayımı
                if (djGorevIsareti != null) djGorevIsareti.SetActive(false);
                if (bildirimText != null)
                {
                    bildirimText.text = "KASET BAŞA SARILDI · DÖNGÜ " + DonguSayisi +
                                        "\n<size=220%>" + Mathf.CeilToInt(GameClock.Instance.GeriSayim) + "</size>";
                }
            }
            else
            {
                if (djGorevIsareti != null) djGorevIsareti.SetActive(true);
            }
            return;
        }

        // Saat ilk kez çalışmaya başladı: görev başladı
        if (!gorevBasladi)
        {
            gorevBasladi = true;
            if (djGorevIsareti != null) djGorevIsareti.SetActive(false);

            if (DonguSayisi == 1) Bildir("GÖREV BAŞLADI · " + donguSuresi + " saniye");
            else Bildir("DÖNGÜ " + DonguSayisi + " · Görev başladı");

            HedefleriGuncelle();
        }

        float kalan = Mathf.Max(0f, donguSuresi - GameClock.Instance.Zaman);

        int dakika = Mathf.FloorToInt(kalan / 60f);
        int saniye = Mathf.FloorToInt(kalan % 60f);
        sureText.text = dakika.ToString("00") + ":" + saniye.ToString("00");
        bool sonSaniyeler = kalan <= 10f;
        sureText.color = sonSaniyeler ? SOMON : KREM; // Son 10 saniye somon
        CubuguAyarla(kalan / donguSuresi, sonSaniyeler);

        if (kalan <= 0f && yayinSaatindeKontrol)
        {
            if (KasetHazir && sesSistemiHazir && Hedef3Tamam)
                Kazan();
            else if (!KasetHazir)
                Bitir(false, kasetYokMesaji, "Yayın başlamadı.");
            else if (!Hedef3Tamam && !string.IsNullOrEmpty(hedef3EksikMesaji))
                Bitir(false, hedef3EksikMesaji, "Gece yarısı geldi.");
            else
                Bitir(false, "Saat 00:00. Kaset hazır ama hoparlörler sessiz.\nUsta ses sistemine ulaşamadı.", "Ses sistemi bağlanmadı.");
            return;
        }

        if (kalan <= 0f)
        {
            Bitir(false, "Gece yarısı geldi, sahne sessiz kaldı.\nKaseti geri sar ve tekrar dene.", "Süre doldu.");
        }
    }

    // Bir NPC eşya teslim aldığında
    private void TeslimOldu(ItemReceiver alici, CarryableObject esya)
    {
        if (alici != dj) return; // Sadece DJ'e yapılan teslimler bizi ilgilendiriyor
        if (!string.IsNullOrEmpty(kanitEsyasi) && esya.EsyaAdi == kanitEsyasi) return;

        if (esya.EsyaAdi == "DogruCD")
        {
            dogruKayitDJde = true;
            HedefleriGuncelle();
            KazanmaKontrol();
        }
        else
        {
            Bitir(false, "Hoparlörlerden dünkü prova yükseldi.\nKimse fark etmedi. Ama sen ettin.");
        }
    }

    // Bir NPC bir yere vardığında
    private void VarisOldu(NPCRoutine npc, Transform yer)
    {
        // Bölüm 2: DJ sahneye çıktığında ses hazır değilse yayın sessiz başlar
        if (sesDJdenOnceHazirOlmali && npc == djRutin && yer == sahneNoktasi && !sesSistemiHazir)
        {
            Bitir(false, "Yayın sessiz başladı.\nUsta yetişemedi; ses sistemi bağlı değildi.", "Yayın sessiz başladı.");
            return;
        }

        if (npc == teknisyen && yer == sesSistemiNoktasi)
        {
            sesSistemiHazir = true;
            HedefleriGuncelle();
            KazanmaKontrol();
        }
    }

    // Güvenlik ağı: Oyuncu haritanın dışına düşerse
    public void OyuncuDustu()
    {
        Bitir(false, "Pasajın dışına düştün.\nKaseti geri sar ve tekrar dene.", "Pasajın dışına düştün.");
    }

    private void KazanmaKontrol()
    {
        if (yayinSaatindeKontrol)
        {
            // Bütün tehlikeler savuşturulduysa gece yarısını bekletme: yayın hemen başlasın
            bool sabotajciBitti = SabotajciAI.Instance == null || SabotajciAI.Instance.Tamamlandi;
            if (!oyunBitti && KasetHazir && sesSistemiHazir && Hedef3Tamam && sabotajciBitti &&
                GameClock.Instance != null && GameClock.Instance.Calisiyor)
                Kazan();
            return;
        }
        if (dogruKayitDJde && sesSistemiHazir)
        {
            Kazan();
        }
    }

    private static readonly Color KREM = new Color32(0xE7, 0xD6, 0xB5, 0xFF);
    private static readonly Color AMBER = new Color32(0xCB, 0x91, 0x4C, 0xFF);
    private static readonly Color SOMON = new Color32(0xE5, 0xA0, 0x90, 0xFF);

    // Sayaç çubuğu: oran 1 = dolu, 0 = boş. Çubuğun sağ kenarını orana göre çeker.
    private void CubuguAyarla(float oran, bool sonSaniyeler)
    {
        if (sureCubugu == null) return;
        sureCubugu.anchorMax = new Vector2(Mathf.Clamp01(oran), 1f);
        UnityEngine.UI.Image img = sureCubugu.GetComponent<UnityEngine.UI.Image>();
        if (img != null) img.color = sonSaniyeler ? SOMON : AMBER;
    }

    private static string HedefSatiri(bool tamam, string yazi)
    {
        return (tamam ? "<color=#A7C5AA>[x]</color> " : "[ ] ") + yazi;
    }

    // Sol üstteki görev paneli
    private void HedefleriGuncelle()
    {
        bool saatCalisiyor = GameClock.Instance != null && GameClock.Instance.Calisiyor;

        // Yeni HUD bağlıysa sade görünüm
        if (donguBaslikText != null)
        {
            donguBaslikText.text = (string.IsNullOrEmpty(bolumEtiketi) ? "" : bolumEtiketi + " · ") + "DÖNGÜ " + DonguSayisi.ToString("00");

            string yeni;
            string yeniIpucu;
            if (!gorevBasladi && !saatCalisiyor && DonguSayisi == 1)
            {
                yeni = "<size=110%>DJ ile konuş</size>\n<color=#9F927F>Gecenin hazırlıklarını öğren.</color>";
                yeniIpucu = "DJ müzik dükkânında, başının üstünde ! işareti var.";
            }
            else
            {
                yeni = "<size=110%>" + gorevBasligi + "</size>\n\n" +
                       HedefSatiri(KasetHazir, hedef1Yazi) + "\n" +
                       HedefSatiri(sesSistemiHazir, hedef2Yazi);
                if (!string.IsNullOrEmpty(hedef3Yazi) && !string.IsNullOrEmpty(hedef3Olay))
                    yeni += "\n" + HedefSatiri(olaylar.Contains(hedef3Olay), hedef3Yazi);
                else if (!string.IsNullOrEmpty(hedef3Yazi) && SabotajciAI.Instance != null)
                    yeni += "\n" + HedefSatiri(SabotajciAI.Instance.HepsiEngellendi,
                        hedef3Yazi + " <color=#9F927F>(" + SabotajciAI.Instance.EngellenenSayisi + "/" + SabotajciAI.Instance.PlanSayisi + ")</color>");
                if (!string.IsNullOrEmpty(istegeBagliYazi))
                    yeni += "\n<color=#D9C49A>" + (GecmisEtkisi.Var(istegeBagliEtki) ? "<color=#A7C5AA>[x]</color> " : "[ ] ") + istegeBagliYazi + "</color>";
                yeniIpucu = !dogruKayitDJde ? ipucu1 : ipucu2;
                if (IpucuDefteri.Liste.Count > 0)
                {
                    int bas = Mathf.Max(0, IpucuDefteri.Liste.Count - 6);
                    yeniIpucu = "<color=#D9A55F>DEFTER</color>";
                    for (int i = bas; i < IpucuDefteri.Liste.Count; i++) yeniIpucu += "\n• " + IpucuDefteri.Liste[i];
                }
            }

            yeni += "\n\n<size=85%><color=#9F927F>Anılar " + GecmisEtkisi.AniSayisi + "/" + GecmisEtkisi.ToplamAni + "</color></size>";
            yeni += ipucuAcik
                ? "\n<color=#A7C5AA>[H]</color> <color=#9F927F>" + yeniIpucu + "</color>"
                : "\n<color=#A7C5AA>[H] Defter</color>";

            hedefText.text = yeni;
            return;
        }

        string metin = "<size=70%><color=#CB914C>DÖNGÜ " + DonguSayisi + " · MEVCUT GÖREV</color></size>\n";
        string ipucu;

        if (!gorevBasladi && !saatCalisiyor && DonguSayisi == 1)
        {
            metin += "<b>DJ ile konuş</b>\n<size=80%>Gecenin hazırlıklarını öğren.</size>";
            ipucu = "DJ müzik dükkânında, başının üstünde ! işareti var.";
        }
        else
        {
            metin += "<b>Etkinliği zamanında başlat</b>\n<size=85%>" +
                (dogruKayitDJde ? "<color=#7CFF9E>[x]</color> " : "[  ] ") + "Afişteki kayıt DJ'e ulaşsın\n" +
                (sesSistemiHazir ? "<color=#7CFF9E>[x]</color> " : "[  ] ") + "Usta kablosunu alsın</size>";

            if (!dogruKayitDJde)
                ipucu = "Afişteki tarihe bak. Kurye, tezgâhtaki teslimat noktasında ne varsa onu götürür.";
            else
                ipucu = "Kablo, Usta'nın tezgâhında. Usta sahne ile dükkânı arasında gidip geliyor; kabloyu ona sen götür.";
        }

        if (ipucuAcik)
            metin += "\n\n<size=75%><color=#E7C98A>İpucu: " + ipucu + "</color></size>";
        else
            metin += "\n\n<size=65%><color=#8A7A68>[H] İpucu</color></size>";

        hedefText.text = metin;
    }

    // Ekranın üstünde kısa süreli mesaj
    private void Bildir(string mesaj)
    {
        if (bildirimText == null) return;
        bildirimText.text = mesaj;
        bildirimSayaci = 2.5f;
    }

    private void BildirimGuncelle()
    {
        if (bildirimText == null || bildirimSayaci <= 0f) return;

        bildirimSayaci -= Time.unscaledDeltaTime;
        if (bildirimSayaci <= 0f) bildirimText.text = "";
    }

    // ---------- Final: DJ sahneye çıkar, kaseti alır, yayın başlar ----------
    private bool finalde;

    // Bir anı bulununca
    public void AniBulundu()
    {
        Bildir("ANI " + GecmisEtkisi.AniSayisi + "/" + GecmisEtkisi.ToplamAni + "\n<size=72%>Bunu 2026'ya da taşıyacaksın.</size>");
        HedefleriGuncelle();
    }

    private void Kazan()
    {
        if (oyunBitti || finalde) return;
        finalde = true;
        StartCoroutine(Final());
    }

    private IEnumerator Final()
    {
        if (GameClock.Instance != null) GameClock.Instance.Durdur();
        NPCRoutine r = djRutin != null ? djRutin : (dj != null ? dj.Rutin : null);
        if (r == null) { Bitir(true, kazanmaMesaji, "Son yayın başladı."); yield break; }

        CarryableObject cd = dj != null && dj.ElindekiEsya != null && dj.ElindekiEsya.EsyaAdi == "DogruCD" ? dj.ElindekiEsya : null;
        if (cd == null)
            foreach (CarryableObject c in FindObjectsByType<CarryableObject>(FindObjectsSortMode.None))
                if (c.EsyaAdi == "DogruCD") { cd = c; break; }

        GameObject su = GameObject.Find("WP_SahneUstu");
        Transform sahne = su != null ? su.transform : sahneNoktasi;
        r.RutiniDurdur();
        KameraYonetmeni.GeciciHedef = r.transform;
        Bildir("Her şey hazır. DJ sahneye çıkıyor…");

        if (sahne != null)
        {
            r.HedefeGit(sahne);
            float sure = 0f;
            while (sure < 15f)
            {
                Vector3 d = r.transform.position - sahne.position; d.y = 0f;
                if (d.magnitude < 0.9f) break;
                sure += Time.deltaTime;
                yield return null;
            }
        }

        yield return new WaitForSeconds(0.4f);
        if (cd != null && dj != null && dj.ElindekiEsya != cd)
        {
            if (dj.ElindekiEsya != null) dj.ElindekiEsya.gameObject.SetActive(false);
            dj.Al(cd);
            dogruKayitDJde = true;
            if (LoopLog.Instance != null) LoopLog.Instance.Ekle("DJ kaseti aldı.");
        }
        Bildir("YAYINDAYIZ");
        YayinTabelasi.HepsiniYak();
        yield return new WaitForSeconds(1.6f);
        KameraYonetmeni.GeciciHedef = null;
        string mesaj = !string.IsNullOrEmpty(kazanmaMesajiEtkili) && GecmisEtkisi.Var(istegeBagliEtki) ? kazanmaMesajiEtkili : kazanmaMesaji;
        GecmisEtkisi.Kaydet();
        Bitir(true, mesaj, "Son yayın başladı.");
    }

    private void Bitir(bool kazandi, string mesaj, string kayitSatiri = null)
    {
        if (oyunBitti) return;
        if (finalde && !kazandi) return;
        oyunBitti = true;

        GameClock.Instance.Durdur();
        Time.timeScale = 0f; // Her şeyi dondur

        // Döngü Kaydı'na son satırı ekle (ör. "Süre doldu.")
        if (kayitSatiri != null && LoopLog.Instance != null) LoopLog.Instance.BitisEkle(kayitSatiri);

        // Bu döngüde öğrenilen son bilgi sonuç ekranında da görünsün
        if (!kazandi && IpucuDefteri.BuDongudeYeni.Count > 0)
            mesaj += "\n<size=85%><color=#D9A55F>Öğrendin: " + IpucuDefteri.BuDongudeYeni[IpucuDefteri.BuDongudeYeni.Count - 1] + "</color></size>";

        // Yeni sonuç ekranı bağlıysa onu kullan
        if (sonucEkrani != null)
        {
            sonucEkrani.Goster(kazandi, mesaj,
                KasetHazir, hedef1Yazi,
                sesSistemiHazir, hedef2Yazi);
            Debug.Log((kazandi ? "KAZANDIN: " : "KAYBETTİN: ") + mesaj);
            return;
        }

        string baslik = kazandi
            ? "<color=#E7C98A>GÜN 1 TAMAMLANDI</color>"
            : "<color=#FF7C7C>OLMADI</color>";

        string altSatir = kazandi
            ? "<size=60%><color=#CB914C>GÜN 2 — Bir Şeyler Ters Gidiyor · Kilidi açıldı</color></size>"
            : "<size=70%>R — Zamanı geri sar ve tekrar dene</size>";

        sonucText.text = baslik + "\n\n" + mesaj + "\n\n" + altSatir;
        sonucPaneli.SetActive(true);

        Debug.Log((kazandi ? "KAZANDIN: " : "KAYBETTİN: ") + mesaj);
    }

    // Ana menüye dön: döngü sayacını sıfırla. Menü sahnesi build listesinde yoksa bu sahneyi baştan yükle.
    public void AnaMenuyeDon()
    {
        DonguSayisi = 1;
        IpucuDefteri.Temizle();
        Time.timeScale = 1f;
        if (Application.CanStreamedLevelBeLoaded("00_MainMenu"))
            SceneManager.LoadScene("00_MainMenu");
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void DonguyuYenidenBaslat()
    {
        DonguSayisi++;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}