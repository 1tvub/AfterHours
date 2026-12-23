using UnityEngine;

// NPC'nin konuşma satırları. İsteğe bağlı olarak konuşma bitince görevi başlatır
// ve oyuncunun İpucu Defteri'ne bir bilgi yazar.
[RequireComponent(typeof(NPCRoutine))]
public class NPCDialogue : MonoBehaviour
{
    [TextArea(2, 4)]
    [SerializeField] private string[] satirlar;
    [SerializeField] private bool gorevBaslatir = false;

    [TextArea(1, 3)]
    [SerializeField] private string gorevSirasindaSatir; // Görev başladıktan sonra konuşulunca söylenecek tek cümle

    [TextArea(2, 4)]
    [SerializeField] private string[] gorevSirasindaSatirlar; // Doluysa tek cümle yerine bunlar söylenir

    [SerializeField] private Sprite sinematikGorsel;     // Varsa ana konuşma tam ekran bu görselle gösterilir

    [Tooltip("Konuşma bitince İpucu Defteri'ne yazılacak bilgi (boş olabilir)")]
    [SerializeField] private string verilenIpucu;

    [Tooltip("Görev sırasında konuşulunca NPC hemen buraya yola çıkar (ör. Usta'yı sahneye erken göndermek)")]
    [SerializeField] private Transform gorevdeGidilecekYer;
    [SerializeField] private bool gidinceRutiniBirak = false;    // Erken gönderilince eski programını unutsun
    [SerializeField] private string gorevdeVerilenIpucu;          // Görev sırasında konuşunca ayrıca yazılacak bilgi
    private bool gonderildi = false;

    // Oyuncunun defterinde belli bilgiler varsa açılan konuşmalar (sırayla ilk uyan seçilir)
    [System.Serializable]
    public class KosulluKonusma
    {
        public string not;                       // Sadece bizim için
        public string[] gerekenIpuclari;         // Hepsi defterde olmalı
        [TextArea(2, 4)] public string[] satirlar;
        public string verilenIpucu;
        public string olay;                      // TimeLoopManager.OlayOldu (ör. "itiraf")
        public bool rutiniBirak;                 // Eski programını unutsun (ör. DJ masadan ayrılmasın)
        public Transform gidilecekYer;
        public bool sabotajdanVazgec;            // Üzerindeki SabotajciAI bütün planlarından vazgeçer
        public bool birKezlik = true;
    }

    [SerializeField] private KosulluKonusma[] kosulluKonusmalar;
    private readonly System.Collections.Generic.HashSet<int> kullanilan = new System.Collections.Generic.HashSet<int>();

    private NPCRoutine rutin;

    private void Awake()
    {
        rutin = GetComponent<NPCRoutine>();
    }

    public void Konus()
    {
        bool gorevSuruyor = GameClock.Instance != null && GameClock.Instance.Calisiyor;

        if (kosulluKonusmalar != null)
        {
            for (int i = 0; i < kosulluKonusmalar.Length; i++)
            {
                KosulluKonusma k = kosulluKonusmalar[i];
                if (k.birKezlik && kullanilan.Contains(i)) continue;
                bool uygun = true;
                if (k.gerekenIpuclari != null)
                    foreach (string ip in k.gerekenIpuclari)
                        if (!string.IsNullOrEmpty(ip) && !IpucuDefteri.Var(ip)) { uygun = false; break; }
                if (!uygun) continue;

                int no = i;
                DialogueUI.Instance.Baslat(rutin.NpcAdi, k.satirlar, () => KosulluBitti(no));
                return;
            }
        }

        if (gorevSuruyor && gorevSirasindaSatirlar != null && gorevSirasindaSatirlar.Length > 0)
        {
            DialogueUI.Instance.Baslat(rutin.NpcAdi, gorevSirasindaSatirlar, GorevdeKonusmaBitti);
            return;
        }

        // Görev zaten başladıysa başlangıç konuşmasını tekrarlama, kısa bir hatırlatma yap
        if (gorevBaslatir && gorevSuruyor)
        {
            if (!string.IsNullOrEmpty(gorevSirasindaSatir))
                DialogueUI.Instance.Baslat(rutin.NpcAdi, new string[] { gorevSirasindaSatir }, IpucuVer);
            return;
        }

        DialogueUI.Instance.Baslat(rutin.NpcAdi, satirlar, KonusmaBitti, sinematikGorsel);
    }

    private void KosulluBitti(int no)
    {
        KosulluKonusma k = kosulluKonusmalar[no];
        kullanilan.Add(no);
        if (!string.IsNullOrEmpty(k.verilenIpucu)) IpucuDefteri.Ekle(k.verilenIpucu);
        if (k.rutiniBirak) rutin.RutiniDurdur();
        if (k.gidilecekYer != null) rutin.HedefeGit(k.gidilecekYer);
        if (k.sabotajdanVazgec)
        {
            SabotajciAI ai = GetComponent<SabotajciAI>();
            if (ai != null) { ai.Vazgec(); ai.GeriVer(); }
        }
        if (!string.IsNullOrEmpty(k.olay) && TimeLoopManager.Instance != null) TimeLoopManager.Instance.OlayOldu(k.olay);
        if (GameClock.Instance != null && !GameClock.Instance.Calisiyor && gorevBaslatir)
            GameClock.Instance.Baslat();
    }

    private void GorevdeKonusmaBitti()
    {
        IpucuVer();
        if (!string.IsNullOrEmpty(gorevdeVerilenIpucu)) IpucuDefteri.Ekle(gorevdeVerilenIpucu);
        if (gorevdeGidilecekYer != null && !gonderildi)
        {
            gonderildi = true;
            if (gidinceRutiniBirak) rutin.RutiniDurdur();
            rutin.HedefeGit(gorevdeGidilecekYer);
            if (LoopLog.Instance != null) LoopLog.Instance.Ekle(rutin.NpcAdi + " senin sözünle erkenden yola çıktı.");
        }
    }

    private void IpucuVer()
    {
        if (!string.IsNullOrEmpty(verilenIpucu)) IpucuDefteri.Ekle(verilenIpucu);
    }

    private void KonusmaBitti()
    {
        IpucuVer();
        if (gorevBaslatir && GameClock.Instance != null && !GameClock.Instance.Calisiyor)
        {
            GameClock.Instance.Baslat();
            Debug.Log("Görev başladı!");
        }
    }
}
