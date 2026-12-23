using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Editör aracı: oyunun hikâye yapısı.
//  Başlangıç (alıştırma)  → Level_SonYayin   : rehber, şaşırma diyalogları
//  Gün 1 · Sabotaj         → Level_Sabotaj    : (AfterHoursSabotaj.Kur) + etiket, sonraki gün
//  Gün 2 · Köstebek        → Level_Kostebek   : kurye Selim'e çalışıyor
//  Epilog 2026             → 02_Epilog_2026   : kaset sonuna kadar çalar
public static partial class AfterHoursHikaye
{
    const string Baslangic = "Assets/Scenes/Level_SonYayin.unity";
    const string Gun1 = "Assets/Scenes/Level_Sabotaj.unity";
    const string Gun2 = "Assets/Scenes/Level_Kostebek.unity";
    const string Intro = "Assets/Scenes/01_Intro_2026.unity";
    const string Epilog = "Assets/Scenes/02_Epilog_2026.unity";

    // Bilgiye bağlı diyaloglarda kullanılan ipuçları (metinler birebir aynı olmalı)
    public const string IpZarf = "Girişte Selim, kuryeye etiketsiz bir kaset verdi: ‘DJ kalkınca değiştir.’";
    public const string IpBirak = "Kurye etiketsiz kaseti bir süre bankın üstünde bırakıyor.";
    public const string IpDegistirme = "Kurye, DJ masadan ayrılınca kaseti değiştiriyor.";
    public const string IpYaklasma = "Kurye DJ'in masasındaki kasete yaklaşıyor, biri görünce geri çekiliyor.";
    public const string IpItiraf = "Kurye itiraf etti: Selim ona para teklif etmiş.";

    // ---------- Ortak: kamera yönetmeni + klavye paneli ----------
    public static void Arayuz()
    {
        GameObject rig = AfterHoursIcerik.Bul("CameraRig");
        if (rig != null && rig.GetComponent<KameraYonetmeni>() == null) rig.AddComponent<KameraYonetmeni>();

        GameObject hud = AfterHoursIcerik.Bul("UI_v3_HUD");
        Canvas c = hud != null ? (hud.GetComponentInChildren<Canvas>(true) ?? hud.GetComponentInParent<Canvas>(true)) : null;
        if (c == null) { ClaudeKopru.Yaz("HUD bulunamadı"); return; }

        foreach (TusPaneli eski in Object.FindObjectsByType<TusPaneli>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(eski.gameObject);
        foreach (TextMeshProUGUI t in c.GetComponentsInChildren<TextMeshProUGUI>(true))
            if (t.text.Contains("WASD")) t.gameObject.SetActive(false);

        GameObject p = new GameObject("TusPaneli", typeof(RectTransform));
        p.transform.SetParent(c.transform, false);
        TusPaneli tp = p.AddComponent<TusPaneli>();
        SerializedObject so = new SerializedObject(tp);
        so.FindProperty("font").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/IBMPlexMono-Regular SDF.asset");
        so.FindProperty("kapakSprite").objectReferenceValue = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        so.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    // ---------- Başlangıç (alıştırma) ----------
    public static void BaslangicKur()
    {
        EditorSceneManager.OpenScene(Baslangic, OpenSceneMode.Single);
        Arayuz();

        GameObject hud = AfterHoursIcerik.Bul("UI_v3_HUD");
        Canvas c = hud.GetComponentInChildren<Canvas>(true) ?? hud.GetComponentInParent<Canvas>(true);
        foreach (Rehber eski in Object.FindObjectsByType<Rehber>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(eski.gameObject);
        GameObject rg = new GameObject("Rehber", typeof(RectTransform));
        rg.transform.SetParent(c.transform, false);
        Rehber r = rg.AddComponent<Rehber>();
        SerializedObject so = new SerializedObject(r);
        so.FindProperty("baslikFont").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/IBMPlexMono-Regular SDF.asset");
        so.FindProperty("metinFont").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/IBMPlexMono-Regular SDF.asset");
        so.FindProperty("afis").objectReferenceValue = AfterHoursIcerik.Bul("Afis_Etkinlik").transform;
        so.FindProperty("teslimatSlotu").objectReferenceValue = AfterHoursIcerik.Bul("Slot_Teslimat").GetComponent<PlacementSlot>();
        so.ApplyModifiedProperties();

        Diyalog("NPC_DJ", new[]
        {
            "Çırak? Sen… nereden çıktın bu saatte? Usta seni eve yollamamış mıydı?",
            "Yüzün bembeyaz olmuş. Hayalet görmüş gibisin.",
            "Neyse, gelmişken işe yara. Bu gece pasajın son gecesi; gece yarısı son yayını yapacağız.",
            "Kurye, dükkânın tezgâhındaki kaydı sahneye getirecek. Hangisi olduğu afişte yazıyor.",
            "Usta'nın da ses sistemi için kablosu lazım. Hadi, saat işliyor."
        }, new[] { "Afişe baktın mı? Kurye tezgâhta ne bulursa onu getirir." }, "", null, "", false);
        Diyalog("NPC_Teknisyen", new[]
        {
            "Evlat? Seni yarın sabaha kadar görmeyecektim…",
            "Gözlerin bir tuhaf. Neyse. Kablo tezgâhta, bana getirir misin?"
        }, new[] { "Kabloyu getirdin mi? Elin boşsa tezgâha bak." }, "", null, "", false);
        Diyalog("NPC_Kurye", new[]
        {
            "Sen kimsin? Ha, Usta'nın çırağı.",
            "Tezgâhta ne varsa onu sahneye götürürüm. Bana karışma, yeter."
        }, new[] { "Tezgâhta ne varsa onu götürürüm." }, "", null, "", false);

        TimeLoopManager t = Object.FindAnyObjectByType<TimeLoopManager>(FindObjectsInactive.Include);
        Ayarla(t, "bolumEtiketi", "BAŞLANGIÇ");
        Ayarla(t, "gorevBasligi", "Son yayını hazırla");
        Ayarla(t, "hedef1Yazi", "Afişteki kayıt DJ'e ulaşsın");
        Ayarla(t, "hedef2Yazi", "Usta kablosunu alsın");
        Ayarla(t, "ipucu1", "Afişteki tarihe bak. Kurye, tezgâhtaki teslimat noktasında ne varsa onu götürür.");
        Ayarla(t, "ipucu2", "Kablo, Usta'nın tezgâhında. Kabloyu Usta'ya sen götür.");
        Ayarla(t, "sonrakiSahne", "Level_Sabotaj");
        Ayarla(t, "kazanmaMesaji", "Son yayın başladı. Pasajda doğru kayıt çalıyor.\nAma sahnenin arkasında, şapkalı bir adam saatine bakıyordu…");

        DJSahneUstu();
        Kaydet();
        ClaudeKopru.Yaz("Başlangıç bölümü hazır");
    }

    // ---------- Gün 1: Sabotaj (AfterHoursSabotaj.Kur'dan sonra) ----------
    public static void Gun1Duzenle()
    {
        EditorSceneManager.OpenScene(Gun1, OpenSceneMode.Single);
        foreach (Rehber eski in Object.FindObjectsByType<Rehber>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(eski.gameObject);
        TimeLoopManager t = Object.FindAnyObjectByType<TimeLoopManager>(FindObjectsInactive.Include);
        AfterHoursEsya.Kasetler();
        Ayarla(t, "bolumEtiketi", "GÜN 1");
        DJSahneUstu();
        Akis((14f, "Selim elektrik panosuna yürüyor", "Selim gecenin başında elektrik panosuna gidip şalteri indiriyor.|Işıklar döngünün başında sönüyor. Pano sağ duvarda, servisin önünde.|Pano kilitliyken Selim bir sonraki planına geçiyor."),
             (26f, "Selim sahnedeki ses kablosuna yürüyor", "Selim sahnedeki ses kablosunu kesmeye gidiyor. Usta oradaysa yaklaşamaz.|Ses sahnede kesildi. Ses sisteminin başında kimse yoktu.|Selim yanında biri varken iş yapmıyor."),
             (30f, "DJ sahneye çıkıyor", ""),
             (40f, "Selim müzik dükkânındaki kasete yürüyor", "Selim, kurye gelmeden kaseti tezgâhtan çalmaya gidiyor.|Kaset, kurye almadan önce tezgâhtan kayboluyor.|Kaset tezgâhta değilse Selim eli boş kalıyor."),
             (44f, "Usta ses sistemine gidiyor", ""),
             (48f, "Kurye kaseti almaya dükkâna gidiyor", ""),
             (58f, "Kurye kaseti sahneye götürüyor", ""),
             (80f, "Gece yarısı · yayın", ""));
        Ayarla(t, "sonrakiSahne", "Level_Kostebek");
        Ayarla(t, "kazanmaMesaji", "Gece yarısı. İlk notalar hoparlörlerden yükseldi.\nSelim eli boş çıktı. Ama kapıdan çıkarken birine göz kırptı…");
        Kaydet();
        ClaudeKopru.Yaz("Gün 1 düzenlendi");
    }

    // ---------- Gün 2: Köstebek ----------
    public static void Gun2Kur()
    {
        AssetDatabase.DeleteAsset(Gun2);
        AssetDatabase.CopyAsset(Gun1, Gun2);
        EditorSceneManager.OpenScene(Gun2, OpenSceneMode.Single);

        Transform wp = GameObject.Find("Waypoints").transform;
        GameObject selim = AfterHoursIcerik.Bul("NPC_Sabotajci");
        GameObject kurye = AfterHoursIcerik.Bul("NPC_Kurye");
        GameObject dogru = AfterHoursIcerik.Bul("CD_Dogru");
        GameObject sahte = AfterHoursIcerik.Bul("CD_Yanlis");
        GameObject kilit = AfterHoursIcerik.Bul("Kilit");
        PlacementSlot teslimat = AfterHoursIcerik.Bul("Slot_Teslimat").GetComponent<PlacementSlot>();
        PlacementSlot panoSlot = AfterHoursIcerik.Bul("Slot_PanoKilidi").GetComponent<PlacementSlot>();

        // Selim dışarıda: plan yok, girişte bekler
        foreach (var ai in selim.GetComponents<SabotajciAI>()) Object.DestroyImmediate(ai);
        Diyalog("NPC_Sabotajci", new[]
        {
            "Bana öyle bakma evlat. İçeri girmem yasak, görüyorsun. Buradan izliyorum.",
            "Ama bir pasajın yıkılması için içeriden tek bir kişi yeter."
        }, new[] { "Ben buradayım, bir yere gitmiyorum. Sen kendi adamlarına bak." }, "", null, "", false);
        Kosullu("NPC_Sabotajci", new[]
        {
            K("İtiraftan sonra", new[] { IpItiraf }, new[] { "Demek kızı konuşturdun.", "Bu pasaj yine de yıkılacak evlat… ama bu gece sizin." }, "", "", false, null, false, true)
        });

        // Usta panoyu kendisi kilitledi
        Ayarla(panoSlot, "baslangicEsyasi", kilit.GetComponent<CarryableObject>());
        kilit.transform.position = panoSlot.transform.position + Vector3.up * 0.2f;

        // Kaset sahnede, DJ'in masasında
        GameObject masa = AfterHoursIcerik.Bul("DJ_Masasi");
        GameObject ms = new GameObject("Slot_DJMasasi");
        ms.transform.position = new Vector3(masa.transform.position.x + 0.35f, masa.transform.position.y + 0.6f, masa.transform.position.z);
        PlacementSlot masaSlot = ms.AddComponent<PlacementSlot>();
        Ayarla(masaSlot, "etiket", "DJ masası");
        Ayarla(masaSlot, "baslangicEsyasi", dogru.GetComponent<CarryableObject>());
        Ayarla(teslimat, "baslangicEsyasi", (Object)null);
        dogru.transform.position = ms.transform.position + Vector3.up * 0.2f;
        sahte.SetActive(false);
        Inspectable si = sahte.GetComponent<Inspectable>();
        if (si != null) Ayarla(si, "etiket", "Boş kaset — etiketi aceleyle yazılmış");

        // Noktalar
        Transform wpSahneUstu = AfterHoursIcerik.Bul("WP_SahneUstu").transform;
        Transform wpDukkan = AfterHoursIcerik.Bul("WP_MuzikDukkani").transform;
        Transform wpSes = AfterHoursIcerik.Bul("WP_SesSistemi").transform;
        Transform wpPano = AfterHoursIcerik.Bul("WP_Selim_Pano").transform;
        Transform wpBulusma = Nokta("WP_Kurye_Bulusma", wp, new Vector3(9.0f, 0f, -5.4f));
        Transform wpKuryeMasa = Nokta("WP_Kurye_Masa", wp, new Vector3(0.9f, 0f, -4.4f));
        Transform wpKuryeDinlen = Nokta("WP_Kurye_Dinlen", wp, new Vector3(-5.0f, 0f, -6.2f));

        // Rutinler: DJ sahnede, sonra plaklar için dükkâna gider (kaset yalnız kalır), geri döner
        Rutin("NPC_DJ", ("Sahneye çıkıyor", 0f, wpSahneUstu), ("Plakları almaya dükkâna gidiyor", 24f, wpDukkan), ("Sahneye dönüyor", 50f, wpSahneUstu));
        // Usta: kırmızı ringa — panoyu kurcalıyor gibi görünür, sonra sesi bağlar
        Rutin("NPC_Teknisyen", ("Panonun kilidini kontrol ediyor", 12f, wpPano), ("Ses sistemine gidiyor", 36f, wpSes));
        Rutin("NPC_Kurye");

        // Kurye: köstebek — girişte Selim'den sahte kaseti alır, bankta bırakır, DJ gidince masadaki kaseti değiştirir
        foreach (var c in kurye.GetComponents<NPCCourier>()) Object.DestroyImmediate(c);
        Transform wpKuryeBank = Nokta("WP_Kurye_Bank", wp, new Vector3(-5.2f, 0f, -6.1f));
        GameObject bs = new GameObject("Slot_Bank");
        bs.transform.position = new Vector3(-5.6f, 0.8f, -7.0f);
        PlacementSlot bankSlot = bs.AddComponent<PlacementSlot>();
        Ayarla(bankSlot, "etiket", "Bank");
        foreach (Inspectable ki in kurye.GetComponentsInChildren<Inspectable>(true)) Ayarla(ki, "etiket", "Kurye — Bu gece tuhaf. Gözünü ondan ayırma.");
        if (sahte.GetComponent<Inspectable>() != null) Ayarla(sahte.GetComponent<Inspectable>(), "etiket", "Etiketsiz kaset — ‘Son Yayın’ etiketi aceleyle yapıştırılmış");

        SabotajciAI kai = kurye.AddComponent<SabotajciAI>();
        SerializedObject so = new SerializedObject(kai);
        so.FindProperty("ad").stringValue = "Kurye";
        so.FindProperty("cikis").objectReferenceValue = wpKuryeDinlen;
        so.FindProperty("tanikMesafesi").floatValue = 3.2f;
        so.FindProperty("gorusMesafesi").floatValue = 7f;
        SerializedProperty pl = so.FindProperty("planlar");
        pl.arraySize = 3;
        Plan(pl.GetArrayElementAtIndex(0), "Buluşma", SabotajciAI.PlanTuru.Bulusma, 6f, 30f, wpBulusma, selim.transform, null, null, false,
            "", "Girişte Selim kuryeye etiketsiz bir kaset verdi.", "",
            IpZarf, "", "", "");
        SerializedProperty f = pl.GetArrayElementAtIndex(0).FindPropertyRelative("fisiltiSatirlari");
        Dizi(f, new[]
        {
            "(fısıldayarak) Al bunu. Görünüşü aynı, içi boş.",
            "DJ masadan kalkınca gerçeğiyle değiştir. Borcunu ben kapatırım, söz.",
            "(Kurye) …Tamam. Ama kimse görmeyecek."
        });
        pl.GetArrayElementAtIndex(0).FindPropertyRelative("fisiltiKonusan").stringValue = "Selim";
        Plan(pl.GetArrayElementAtIndex(1), "Bekleme", SabotajciAI.PlanTuru.Birak, 13f, 40f, wpKuryeBank, bs.transform, bankSlot, sahte.GetComponent<CarryableObject>(), false,
            "", "Kurye bankın üstüne etiketsiz bir kaset bırakıp oturdu.", "",
            IpBirak, "", "", "");
        Plan(pl.GetArrayElementAtIndex(2), "Kaset", SabotajciAI.PlanTuru.Degistir, 32f, 62f, wpKuryeMasa, ms.transform, masaSlot, sahte.GetComponent<CarryableObject>(), true,
            "", "Kurye DJ'in masasındaki kaseti cebindekiyle değiştirdi!", "",
            IpDegistirme, "Gece yarısı kaset boş çıktı: biri masadaki kaseti değiştirmiş.",
            "Kurye bankta kaseti bulamadı; telaşla etrafına bakıp uzaklaştı.", "Sahte kaset olmadan kurye eli boş kalıyor. Ama onu kimin gönderdiğini kanıtlamak için girişteki konuşmayı duymalısın.");
        pl.GetArrayElementAtIndex(2).FindPropertyRelative("sahteKaynakSlot").objectReferenceValue = bankSlot;
        so.ApplyModifiedProperties();

        Diyalog("NPC_Kurye", new[]
        {
            "Bu gece işim yok. Kaset zaten sahnede.",
            "Biraz dolaşacağım, sonra eve."
        }, new[] { "Ne var? İşim yok dedim ya. Biraz dolaşıyorum." }, "", null, "", false);
        string[] itiraf =
        {
            "…Duydun demek. Girişteki konuşmayı da, kaseti de.",
            "Selim annemin hastane borcunu kapatacaktı. Tek istediği o kasetti. Bir kaset, dedim, ne olacak ki…",
            "Ama yanılmışım. Bu pasaj benim de evimdi.",
            "Gerçek kaset masada kalacak. Yayını sen kurtar, çırak."
        };
        Kosullu("NPC_Kurye", new[]
        {
            K("İtiraf (değiştirme)", new[] { IpZarf, IpDegistirme }, itiraf, IpItiraf, "itiraf", false, null, true, true),
            K("İtiraf (bank)", new[] { IpZarf, IpBirak }, itiraf, IpItiraf, "itiraf", false, null, true, true),
            K("Sadece fısıltı", new[] { IpZarf }, new[] { "Selim'le mi? Hal hatır sordu, o kadar.", "Kanıtın yoksa beni rahat bırak." }, "", "", false, null, false, false),
            K("Sadece kaset", new[] { IpBirak }, new[] { "O kaset mi? Bir arkadaşın, emanet.", "Bana ne soruyorsun?" }, "", "", false, null, false, false)
        });

        // Kanıt: sahte kaset DJ'e verilince
        GameObject ky = new GameObject("KostebekYonetici");
        KostebekYonetici kyo = ky.AddComponent<KostebekYonetici>();
        SerializedObject kso = new SerializedObject(kyo);
        ItemReceiver djAlici = AfterHoursIcerik.Bul("NPC_DJ").GetComponent<ItemReceiver>();
        kso.FindProperty("dj").objectReferenceValue = djAlici;
        kso.FindProperty("kurye").objectReferenceValue = kai;
        kso.FindProperty("gerekenIpucu").stringValue = IpZarf;
        kso.FindProperty("itirafIpucu").stringValue = IpItiraf;
        kso.FindProperty("bilmiyorIpucu").stringValue = "DJ, sahte kasetin kimden geldiğini bilmeden kimseyi suçlayamaz. Girişte neler konuşuluyor?";
        Dizi(kso.FindProperty("djSuclama"), new[] { "Etiketsiz… içi boş bir kaset. Girişte Selim'in verdiği bu muydu?", "KURYE! Buraya gel. Hemen." });
        Dizi(kso.FindProperty("kuryeItiraf"), itiraf);
        Dizi(kso.FindProperty("djBilmiyor"), new[] { "Etiketsiz, boş bir kaset? Kimin bu?", "Kimden geldiğini bilmeden kimseyi suçlayamam, çırak." });
        kso.ApplyModifiedProperties();
        SerializedObject dso = new SerializedObject(djAlici);
        Dizi(dso.FindProperty("kabulEdilenEsyalar"), new[] { "DogruCD", "YanlisCD" });
        dso.ApplyModifiedProperties();

        // DJ: başta yön verir; uyarılırsa masadan ayrılmaz
        Diyalog("NPC_DJ", new[]
        {
            "Dün gece anlattıklarını herkese söyledim, çırak.",
            "Usta panoyu kendi eliyle kilitledi. Selim'i de pasaja sokmuyoruz; girişte dikiliyor.",
            "Kaset sahnede, masamda. Ama içim rahat değil. Selim hâlâ gülümsüyor…",
            "Bir de kurye bu gece tuhaf. Birazdan girişe çıkacak; gözünü ondan ayırma."
        }, new[] { "Kurye girişe çıktı mı? Peşini bırakma, çırak." },
        "DJ: Kurye bu gece tuhaf, birazdan girişe çıkacak.", null, "", false);
        Kosullu("NPC_DJ", new[]
        {
            K("Uyarı", new[] { IpDegistirme }, new[] { "Kaset mi değiştiriliyor? Kim?", "Tamam. Bu gece masadan bir adım ayrılmam." },
                "DJ masadan ayrılmayacak.", "", true, wpSahneUstu, false, true)
        });
        Diyalog("NPC_Teknisyen", new[]
        {
            "Panoyu kilitledim, anahtar cebimde. Bu gece kimse şalter indiremez.",
            "Biraz sonra sesi bağlamaya geçerim."
        }, new[] { "Panoya bir daha bakacağım; içim rahat etsin." }, "", null, "", false);

        // Döngü Kaydı: Usta'nın pano ziyareti görünür olsun (kırmızı ringa)
        LoopLog ll = Object.FindAnyObjectByType<LoopLog>(FindObjectsInactive.Include);
        SerializedObject lso = new SerializedObject(ll);
        SerializedProperty v = lso.FindProperty("varislar");
        int n = v.arraySize; v.arraySize = n + 2;
        v.GetArrayElementAtIndex(n).FindPropertyRelative("npc").objectReferenceValue = AfterHoursIcerik.Bul("NPC_Teknisyen").GetComponent<NPCRoutine>();
        v.GetArrayElementAtIndex(n).FindPropertyRelative("yer").objectReferenceValue = wpPano;
        v.GetArrayElementAtIndex(n).FindPropertyRelative("metin").stringValue = "Usta panonun başında bir şeyler kurcaladı.";
        v.GetArrayElementAtIndex(n + 1).FindPropertyRelative("npc").objectReferenceValue = AfterHoursIcerik.Bul("NPC_DJ").GetComponent<NPCRoutine>();
        v.GetArrayElementAtIndex(n + 1).FindPropertyRelative("yer").objectReferenceValue = wpDukkan;
        v.GetArrayElementAtIndex(n + 1).FindPropertyRelative("metin").stringValue = "DJ kaseti masada bırakıp dükkâna gitti.";
        lso.ApplyModifiedProperties();

        TimeLoopManager t = Object.FindAnyObjectByType<TimeLoopManager>(FindObjectsInactive.Include);
        Ayarla(t, "bolumEtiketi", "GÜN 2");
        Ayarla(t, "gorevBasligi", "Aradaki köstebeği bul");
        Ayarla(t, "hedef1Yazi", "Kaset gece yarısına kadar güvende kalsın");
        Ayarla(t, "hedef2Yazi", "Ses sistemi bağlansın");
        Ayarla(t, "hedef3Yazi", "Selim'e kim çalışıyor? Ortaya çıkar");
        Ayarla(t, "hedef3Olay", "itiraf");
        Ayarla(t, "ipucu1", "Herkes tetikte ama yayın yine bozuluyor. Kimin nereye gittiğini izle; bir kanıtı tek başına söylersen inkâr ederler.");
        Ayarla(t, "ipucu2", "İki kanıtın olduğunda şüphelinle konuş.");
        Ayarla(t, "kasetYokMesaji", "Gece yarısı. DJ kaseti taktı; hoparlörlerden yalnızca cızırtı yükseldi.\nGerçek kaset değiştirilmişti.");
        Ayarla(t, "hedef3EksikMesaji", "Yayın başladı, ama Selim girişte gülümsemeye devam etti.\nİçerideki adamı bulmadan bu gece bitmez.");
        Ayarla(t, "kazanmaMesaji", "Gece yarısı. Gerçek kaset döndü, ilk notalar pasajı doldurdu.\nKurye ağlayarak DJ'e sarıldı. Selim girişten sessizce uzaklaştı.");
        Ayarla(t, "sonrakiSahne", "02_Epilog_2026");
        Ayarla(t, "kasetSlotu", masaSlot);
        Ayarla(t, "kanitEsyasi", "YanlisCD");
        Akis((6f, "Kurye pasaj girişine çıkıyor", ""),
             (10f, "Girişte Selim kuryeye bir şey veriyor", IpZarf),
             (16f, "Kurye bankta bir kaset bırakıp oturuyor", IpBirak),
             (24f, "DJ plaklar için dükkâna gidiyor", ""),
             (32f, "Kurye DJ'in masasına yürüyor", IpDegistirme + "|Kurye bankta kaseti bulamadı; telaşla etrafına bakıp uzaklaştı."),
             (40f, "Usta ses sistemine gidiyor", ""),
             (80f, "Gece yarısı · yayın", ""));
        SerializedObject ts = new SerializedObject(t);
        ts.FindProperty("donguSuresi").floatValue = 80f;
        ts.ApplyModifiedProperties();

        Kaydet();
        SahneEkle(Gun2, Gun1);
        ClaudeKopru.Yaz("Gün 2 kuruldu");
    }

    // ---------- Epilog ----------
    public static void EpilogKur()
    {
        AssetDatabase.DeleteAsset(Epilog);
        AssetDatabase.CopyAsset(Intro, Epilog);
        EditorSceneManager.OpenScene(Epilog, OpenSceneMode.Single);
        IntroSinematik s = Object.FindAnyObjectByType<IntroSinematik>(FindObjectsInactive.Include);
        SerializedObject so = new SerializedObject(s);
        SerializedProperty a = so.FindProperty("adimlar");
        Sprite tezgah = a.GetArrayElementAtIndex(0).FindPropertyRelative("gorsel").objectReferenceValue as Sprite;
        Sprite kaset = a.GetArrayElementAtIndex(1).FindPropertyRelative("gorsel").objectReferenceValue as Sprite;
        Sprite calar = a.arraySize > 2 ? a.GetArrayElementAtIndex(2).FindPropertyRelative("gorsel").objectReferenceValue as Sprite : kaset;
        var adimlar = new (Sprite g, string yazi, string ipucu)[]
        {
            (calar, "2026. Kasetçalar hâlâ dönüyor. Bu kez cızırtı yok.\nSon yayın, kayıt sonuna kadar akıyor.", "Dinle"),
            (kaset, "Son şarkının ardından bir hışırtı… sonra Usta'nın sesi:\n“Çırak, bu kaseti dinliyorsan pasaj artık yok.”", "Dinle"),
            (kaset, "“Ama o gece müzik susmadı, değil mi? Ben senin orada olduğunu biliyordum.”", "Dinle"),
            (tezgah, "Tezgâh yirmi iki yıl sonra yine sessiz.\nAma bu kez, sessizlik eksik değil.", "Kaseti çıkar")
        };
        a.arraySize = adimlar.Length;
        for (int i = 0; i < adimlar.Length; i++)
        {
            SerializedProperty e = a.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("gorsel").objectReferenceValue = adimlar[i].g;
            e.FindPropertyRelative("altyazi").stringValue = adimlar[i].yazi;
            e.FindPropertyRelative("ipucu").stringValue = adimlar[i].ipucu;
        }
        so.FindProperty("sonrakiSahne").stringValue = "00_MainMenu";
        so.FindProperty("tarihYazisi").stringValue = "AFTER HOURS";
        so.FindProperty("tarihAltYazisi").stringValue = "Pasaj yıkıldı. Müzik susmadı.";
        so.FindProperty("bozulmaVar").boolValue = false;
        so.ApplyModifiedProperties();
        Kaydet();
        SahneEkle(Epilog, Gun2);
        ClaudeKopru.Yaz("Epilog kuruldu");
    }

    // Intro'daki metin düzeltmesi
    public static void IntroDuzelt()
    {
        EditorSceneManager.OpenScene(Intro, OpenSceneMode.Single);
        IntroSinematik s = Object.FindAnyObjectByType<IntroSinematik>(FindObjectsInactive.Include);
        SerializedObject so = new SerializedObject(s);
        SerializedProperty a = so.FindProperty("adimlar");
        for (int i = 0; i < a.arraySize; i++)
        {
            SerializedProperty y = a.GetArrayElementAtIndex(i).FindPropertyRelative("altyazi");
            y.stringValue = y.stringValue.Replace("Ustamın", "Usta'nın").Replace("ustamın", "Usta'nın");
        }
        so.ApplyModifiedProperties();
        Kaydet();
        ClaudeKopru.Yaz("Intro metni düzeltildi");
    }

    // ---------- GECE AKIŞI paneli ----------
    static void Akis(params (float sn, string metin, string ipucu)[] satirlar)
    {
        foreach (AkisPaneli eski in Object.FindObjectsByType<AkisPaneli>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(eski.gameObject);
        GameObject hud = AfterHoursIcerik.Bul("UI_v3_HUD");
        Canvas c = hud.GetComponentInChildren<Canvas>(true) ?? hud.GetComponentInParent<Canvas>(true);
        GameObject g = new GameObject("AkisPaneli", typeof(RectTransform));
        g.transform.SetParent(c.transform, false);
        AkisPaneli ap = g.AddComponent<AkisPaneli>();
        SerializedObject so = new SerializedObject(ap);
        so.FindProperty("font").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/IBMPlexMono-Regular SDF.asset");
        SerializedProperty p = so.FindProperty("satirlar");
        p.arraySize = satirlar.Length;
        for (int i = 0; i < satirlar.Length; i++)
        {
            p.GetArrayElementAtIndex(i).FindPropertyRelative("saniye").floatValue = satirlar[i].sn;
            p.GetArrayElementAtIndex(i).FindPropertyRelative("metin").stringValue = satirlar[i].metin;
            p.GetArrayElementAtIndex(i).FindPropertyRelative("gerekenIpucu").stringValue = satirlar[i].ipucu;
        }
        so.ApplyModifiedProperties();
    }

    public static void DJRota()
    {
        SerializedObject so = new SerializedObject(AfterHoursIcerik.Bul("NPC_DJ").GetComponent<NPCRoutine>());
        SerializedProperty a = so.FindProperty("adimlar");
        string r = "DJ rota:";
        for (int i = 0; i < a.arraySize; i++)
        {
            Object h = a.GetArrayElementAtIndex(i).FindPropertyRelative("hedef").objectReferenceValue;
            r += " " + (h != null ? h.name : "null");
        }
        ClaudeKopru.Yaz(r);
    }

    // DJ sahnenin önünde değil, üstünde dursun
    public static void DJSahneUstu()
    {
        GameObject sahne = AfterHoursIcerik.Bul("WP_Sahne");
        GameObject ust = AfterHoursIcerik.Bul("WP_SahneUstu");
        NPCRoutine dj = AfterHoursIcerik.Bul("NPC_DJ").GetComponent<NPCRoutine>();
        SerializedObject so = new SerializedObject(dj);
        SerializedProperty a = so.FindProperty("adimlar");
        for (int i = 0; i < a.arraySize; i++)
        {
            SerializedProperty h = a.GetArrayElementAtIndex(i).FindPropertyRelative("hedef");
            if (h.objectReferenceValue == sahne.transform) h.objectReferenceValue = ust.transform;
        }
        so.ApplyModifiedProperties();
        LoopLog ll = Object.FindAnyObjectByType<LoopLog>(FindObjectsInactive.Include);
        SerializedObject lso = new SerializedObject(ll);
        SerializedProperty v = lso.FindProperty("varislar");
        for (int i = 0; i < v.arraySize; i++)
        {
            SerializedProperty e = v.GetArrayElementAtIndex(i);
            if (e.FindPropertyRelative("npc").objectReferenceValue == dj && e.FindPropertyRelative("yer").objectReferenceValue == sahne.transform)
                e.FindPropertyRelative("yer").objectReferenceValue = ust.transform;
        }
        lso.ApplyModifiedProperties();
    }

    // ---------- yardımcılar ----------
    static NPCDialogue.KosulluKonusma K(string not, string[] gerek, string[] satir, string ipucu, string olay, bool rutiniBirak, Transform git, bool vazgec, bool birKez)
    {
        return new NPCDialogue.KosulluKonusma { not = not, gerekenIpuclari = gerek, satirlar = satir, verilenIpucu = ipucu, olay = olay, rutiniBirak = rutiniBirak, gidilecekYer = git, sabotajdanVazgec = vazgec, birKezlik = birKez };
    }

    static void Kosullu(string npc, NPCDialogue.KosulluKonusma[] liste)
    {
        NPCDialogue d = AfterHoursIcerik.Bul(npc).GetComponent<NPCDialogue>();
        SerializedObject so = new SerializedObject(d);
        SerializedProperty p = so.FindProperty("kosulluKonusmalar");
        p.arraySize = liste.Length;
        for (int i = 0; i < liste.Length; i++)
        {
            var k = liste[i];
            SerializedProperty e = p.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("not").stringValue = k.not;
            Dizi(e.FindPropertyRelative("gerekenIpuclari"), k.gerekenIpuclari);
            Dizi(e.FindPropertyRelative("satirlar"), k.satirlar);
            e.FindPropertyRelative("verilenIpucu").stringValue = k.verilenIpucu ?? "";
            e.FindPropertyRelative("olay").stringValue = k.olay ?? "";
            e.FindPropertyRelative("rutiniBirak").boolValue = k.rutiniBirak;
            e.FindPropertyRelative("gidilecekYer").objectReferenceValue = k.gidilecekYer;
            e.FindPropertyRelative("sabotajdanVazgec").boolValue = k.sabotajdanVazgec;
            e.FindPropertyRelative("birKezlik").boolValue = k.birKezlik;
        }
        so.ApplyModifiedProperties();
    }

    static void Dizi(SerializedProperty p, string[] d)
    {
        p.arraySize = d.Length;
        for (int i = 0; i < d.Length; i++) p.GetArrayElementAtIndex(i).stringValue = d[i];
    }

    static void Diyalog(string npc, string[] satirlar, string[] gorevde, string ipucu, Transform gidilecek, string gorevdeIpucu, bool rutiniBirak)
    {
        NPCDialogue d = AfterHoursIcerik.Bul(npc).GetComponent<NPCDialogue>();
        SerializedObject so = new SerializedObject(d);
        Dizi(so.FindProperty("satirlar"), satirlar);
        Dizi(so.FindProperty("gorevSirasindaSatirlar"), gorevde);
        so.FindProperty("gorevSirasindaSatir").stringValue = gorevde.Length > 0 ? gorevde[0] : "";
        so.FindProperty("verilenIpucu").stringValue = ipucu ?? "";
        so.FindProperty("gorevdeGidilecekYer").objectReferenceValue = gidilecek;
        so.FindProperty("gorevdeVerilenIpucu").stringValue = gorevdeIpucu ?? "";
        so.FindProperty("gidinceRutiniBirak").boolValue = rutiniBirak;
        so.ApplyModifiedProperties();
    }

    static void Plan(SerializedProperty e, string ad, SabotajciAI.PlanTuru tur, float bas, float son, Transform hedef, Transform korunan, PlacementSlot slot, CarryableObject sahte, bool oyuncuTanik,
        string basariMesaji, string kayitGoruldu, string kayitGorulmedi, string ipucuGoruldu, string ipucuGorulmedi, string engelKaydi, string engelIpucu)
    {
        e.FindPropertyRelative("ad").stringValue = ad;
        e.FindPropertyRelative("tur").enumValueIndex = (int)tur;
        e.FindPropertyRelative("baslamaZamani").floatValue = bas;
        e.FindPropertyRelative("sonZaman").floatValue = son;
        e.FindPropertyRelative("hedef").objectReferenceValue = hedef;
        e.FindPropertyRelative("korunanNesne").objectReferenceValue = korunan;
        e.FindPropertyRelative("slot").objectReferenceValue = slot;
        e.FindPropertyRelative("kasetEsyasi").stringValue = "DogruCD";
        e.FindPropertyRelative("sahteEsya").objectReferenceValue = sahte;
        e.FindPropertyRelative("oyuncuTanik").boolValue = oyuncuTanik;
        e.FindPropertyRelative("basariMesaji").stringValue = basariMesaji;
        e.FindPropertyRelative("basariKaydiGoruldu").stringValue = kayitGoruldu;
        e.FindPropertyRelative("basariKaydiGorulmedi").stringValue = kayitGorulmedi;
        e.FindPropertyRelative("ipucuGoruldu").stringValue = ipucuGoruldu;
        e.FindPropertyRelative("ipucuGorulmedi").stringValue = ipucuGorulmedi;
        e.FindPropertyRelative("engelKaydi").stringValue = engelKaydi;
        e.FindPropertyRelative("engelIpucu").stringValue = engelIpucu;
    }

    static void Rutin(string npc, params (string aciklama, float zaman, Transform hedef)[] adimlar)
    {
        NPCRoutine r = AfterHoursIcerik.Bul(npc).GetComponent<NPCRoutine>();
        SerializedObject so = new SerializedObject(r);
        SerializedProperty a = so.FindProperty("adimlar");
        a.arraySize = adimlar.Length;
        for (int i = 0; i < adimlar.Length; i++)
        {
            SerializedProperty e = a.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("aciklama").stringValue = adimlar[i].aciklama;
            e.FindPropertyRelative("baslamaZamani").floatValue = adimlar[i].zaman;
            e.FindPropertyRelative("hedef").objectReferenceValue = adimlar[i].hedef;
        }
        so.ApplyModifiedProperties();
    }

    static Transform Nokta(string ad, Transform parent, Vector3 pos)
    {
        GameObject g = new GameObject(ad);
        g.transform.SetParent(parent, true);
        g.transform.position = pos;
        return g.transform;
    }

    static void Ayarla(Object o, string alan, string deger)
    {
        SerializedObject so = new SerializedObject(o);
        so.FindProperty(alan).stringValue = deger;
        so.ApplyModifiedProperties();
    }

    static void Ayarla(Object o, string alan, Object deger)
    {
        SerializedObject so = new SerializedObject(o);
        so.FindProperty(alan).objectReferenceValue = deger;
        so.ApplyModifiedProperties();
    }

    static void Kaydet()
    {
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
    }

    static void SahneEkle(string yol, string sonrasina)
    {
        var liste = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        liste.RemoveAll(x => x.path == yol);
        int i = liste.FindIndex(x => x.path == sonrasina);
        liste.Insert(i < 0 ? liste.Count : i + 1, new EditorBuildSettingsScene(yol, true));
        EditorBuildSettings.scenes = liste.ToArray();
    }
}
