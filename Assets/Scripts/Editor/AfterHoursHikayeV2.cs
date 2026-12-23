using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Hikâye bağları: neden buradayız, o gece neredeydik, Selim kim, değiştirdiklerimiz 2026'yı nasıl etkiliyor.
// Var olan bölümlerin üstüne eklenir; tekrar çalıştırılabilir.
public static partial class AfterHoursHikaye
{
    const string Ara1 = "Assets/Scenes/01b_2026_Ara1.unity";
    const string Ara2 = "Assets/Scenes/01c_2026_Ara2.unity";
    const string IpGrup = "Selim 1994'te bu pasajda “Gece Treni” grubunda söylüyormuş.";
    const string IpDefter = "Selim, Usta'nın ilk çırağıymış. Hırsız sanılıp haksız yere kovulmuş.";
    const string IpSelimDert = "Selim'in derdi pasaj değil: Usta'nın ondan hiç özür dilememesi.";
    const string IpSelimSoz = "Selim, kuryeyi kendi eliyle geri çağırdı.";

    static readonly Color Soguk = new Color(0.66f, 0.74f, 0.86f), Ilik = new Color(0.84f, 0.86f, 0.88f), Sicak = new Color(1f, 0.97f, 0.9f);

    public static void HikayeV2Kur()
    {
        SinematikleriKur();
        BaslangicV2();
        Gun1V2();
        Gun2V2();
        ClaudeKopru.Yaz("Hikâye V2 kuruldu");
    }

    // ---------- 2026 sahneleri ----------
    static void SinematikleriKur()
    {
        EditorSceneManager.OpenScene(Intro, OpenSceneMode.Single);
        IntroSinematik s = Object.FindAnyObjectByType<IntroSinematik>(FindObjectsInactive.Include);
        SerializedProperty a = new SerializedObject(s).FindProperty("adimlar");
        Sprite tezgah = a.GetArrayElementAtIndex(0).FindPropertyRelative("gorsel").objectReferenceValue as Sprite;
        Sprite kaset = a.GetArrayElementAtIndex(1).FindPropertyRelative("gorsel").objectReferenceValue as Sprite;
        Sprite calar = a.GetArrayElementAtIndex(2).FindPropertyRelative("gorsel").objectReferenceValue as Sprite;
        Sprite dukkan = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ArtUI/01_MainMenu_Background.png");
        if (dukkan == null) dukkan = tezgah;

        Sinematik(s, "Level_SonYayin", "13 ARALIK 2004 · 23:41", "Bu kez oradasın.", true, true, false,
            (tezgah, "2026. Işık Pasajı yarın yıkılıyor. Kapısı yirmi iki yıldır mühürlü.\nBir zamanlar bu tezgâhta çıraktım.", "Kaseti al", "", Soguk),
            (kaset, "13.12.2004, Son Yayın. Canlı yayını şehir duysaydı pasaj kurtulabilirdi.\nMüzik yarıda kesildi. Kimse duymadı.", "Oynatıcıya tak", "", Soguk),
            (calar, "O gece burada değildim. Usta beni erkenden eve yollamıştı.\nNe olduğunu hiç öğrenemedim.", "Play", "", Soguk));
        Kaydet();

        Kopyala(Ara1);
        Sinematik(Bul(), "Level_Sabotaj", "13 ARALIK 2004", "Aynı gece. Bu kez kimi izleyeceğini biliyorsun.", true, false, false,
            (calar, "2026. Kasette ilk kez bir şarkı duyuluyor.\nDemek o gece değişebiliyor.", "Dinle", "", Soguk),
            (kaset, "Şarkının ortasında bir şalter sesi, sonra yine sessizlik.\nYayını biri bilerek kesmiş. Şapkalı adam.", "Bekle", "", Soguk),
            (tezgah, "Kapıdaki yıkım ilanı hâlâ duruyor: yarın sabah.\nBir şarkı yetmedi.", "Geri sar", "", Soguk));
        Kaydet();

        Kopyala(Ara2);
        Sinematik(Bul(), "Level_Kostebek", "13 ARALIK 2004", "Aynı gece. İçeriden biri.", true, false, false,
            (tezgah, "2026. İlandaki tarih değişti: yarın değil, gelecek ay.\nKurtardığım her dakika buraya zaman kazandırıyor.", "Kaseti al", "", Ilik),
            (calar, "Bu kez yayın hiç başlamıyor. Kaset boş.\nSelim kapıdan içeri girmedi; öyleyse kaseti kim değiştirdi?", "Geri sar", "", Ilik));
        Kaydet();

        // Kurtulan 2026: pencerede yıkım şeridi yok, pasajın ışıkları yanıyor
        Sprite tezgah2 = AfterHoursKonusma.SpriteAyarla("Assets/Art/Intro/INTRO_01_Tezgah_Kurtuldu.png", 2048);
        Sprite kaset2 = AfterHoursKonusma.SpriteAyarla("Assets/Art/Intro/INTRO_02_Kaset_Kurtuldu.png", 2048);
        Sprite calar2 = AfterHoursKonusma.SpriteAyarla("Assets/Art/Intro/INTRO_03_Kasetcalar_Kurtuldu.png", 2048);
        Kopyala(Epilog);
        Sinematik(Bul(), "00_MainMenu", "AFTER HOURS", "Müzik susmadı. Pasaj da.", false, false, true,
            (calar2, "2026. Kaset sonuna kadar çalıyor. O gece yayını bütün şehir duydu;\nsabah mühür memurları geldiğinde kapıda dört yüz kişi vardı.", "Dinle", "", Sicak),
            (dukkan, "Tahliye durduruldu. Kapıda artık yıkım ilanı yok:\n“Işık Pasajı Ses Arşivi. Her gün 10.00 - 22.00.”", "İçeri gir", "", Sicak),
            (kaset2, "Kurye borcunu saklamayı bıraktı, pasaj ona sahip çıktı.\nMüzik dükkânını bugün o açıyor.", "Dinle", "", Sicak),
            (kaset2, "Selim müteahhidin işini o gece bıraktı. “Gece Treni” bu akşam yine sahnede.\nAfişin altında Usta'nın el yazısı: “Haklıydın.”", "Dinle", "selim", Sicak),
            (kaset2, "Selim'i o geceden sonra gören olmadı.\nUsta'nın çekmecesinde sahibine hiç ulaşmamış bir demo kaseti duruyor.", "Dinle", "!selim", Ilik),
            (tezgah2, "Duvarda, 1999 fotoğrafının yanında yeni bir çerçeve: 13 Aralık 2004.\nKalabalığın ortasında ben de varım.", "Yaklaş", "", Sicak),
            (kaset2, "Kasetin sonunda Usta'nın sesi:\n“Müzik susmadı, değil mi? Senin orada olduğunu biliyordum.”", "Dinle", "!anilar", Sicak),
            (kaset2, "Kasetin sonunda Usta'nın sesi: “Seni o gece eve yolladım, buranın bittiğini görme diye.\nDöndüğünü görünce anladım: bu pasaj sende yaşayacak.”", "Dinle", "anilar", Sicak),
            (tezgah2, "Tezgâh yine benim. Kepengi açma vakti.", "Kepengi aç", "", Sicak));
        Kaydet();

        SahneEkle(Ara1, Baslangic);
        SahneEkle(Ara2, Gun1);
        SahneEkle(Epilog, Gun2);
    }

    static IntroSinematik Bul() => Object.FindAnyObjectByType<IntroSinematik>(FindObjectsInactive.Include);

    static void Kopyala(string yol)
    {
        AssetDatabase.DeleteAsset(yol);
        AssetDatabase.CopyAsset(Intro, yol);
        EditorSceneManager.OpenScene(yol, OpenSceneMode.Single);
    }

    static void Sinematik(IntroSinematik s, string sonraki, string tarih, string alt, bool bozulma, bool yeniOyun, bool ozet,
        params (Sprite g, string yazi, string ipucu, string kosul, Color ton)[] adimlar)
    {
        SerializedObject so = new SerializedObject(s);
        SerializedProperty a = so.FindProperty("adimlar");
        a.arraySize = adimlar.Length;
        for (int i = 0; i < adimlar.Length; i++)
        {
            SerializedProperty e = a.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("gorsel").objectReferenceValue = adimlar[i].g;
            e.FindPropertyRelative("altyazi").stringValue = adimlar[i].yazi;
            e.FindPropertyRelative("ipucu").stringValue = adimlar[i].ipucu;
            e.FindPropertyRelative("kosul").stringValue = adimlar[i].kosul;
            e.FindPropertyRelative("ton").colorValue = adimlar[i].ton;
        }
        so.FindProperty("sonrakiSahne").stringValue = sonraki;
        so.FindProperty("tarihYazisi").stringValue = tarih;
        so.FindProperty("tarihAltYazisi").stringValue = alt;
        so.FindProperty("bozulmaVar").boolValue = bozulma;
        so.FindProperty("yeniOyun").boolValue = yeniOyun;
        so.FindProperty("ozetGoster").boolValue = ozet;
        so.ApplyModifiedProperties();
    }

    // ---------- Bölümler ----------
    static void BaslangicV2()
    {
        EditorSceneManager.OpenScene(Baslangic, OpenSceneMode.Single);
        TimeLoopManager t = Object.FindAnyObjectByType<TimeLoopManager>(FindObjectsInactive.Include);
        Ayarla(t, "sonrakiSahne", "01b_2026_Ara1");
        SerializedObject r = new SerializedObject(Object.FindAnyObjectByType<Rehber>(FindObjectsInactive.Include));
        Dizi(r.FindProperty("acilisSatirlari"), new[]
        {
            "…Burası pasaj. Mühür yok. Işıklar yanıyor.",
            "Kaset beni o geceye getirdi. Hiç göremediğim geceye.",
            "Yayın bu kez kesilmezse… belki yarın orası yıkılmaz."
        });
        r.ApplyModifiedProperties();
        Diyalog("NPC_DJ", new[]
        {
            "Çırak? Sen… nereden çıktın bu saatte? Usta seni eve yollamamış mıydı?",
            "Neyse, gelmişken işe yara. Gece yarısı canlı yayına giriyoruz: 98.6, bütün şehir dinleyecek.",
            "Yeterince insan gelirse sabah o mührü vuramazlar. Son şansımız bu.",
            "Kurye, dükkânın tezgâhındaki kaydı sahneye getirecek. Hangisi olduğu afişte yazıyor.",
            "Usta'nın da ses sistemi için kablosu lazım. Hadi, saat işliyor."
        }, new[] { "Afişe baktın mı? Kurye tezgâhta ne bulursa onu getirir." }, "", null, "", false);

        Transform k = AniKok();
        AniKur(k, "foto1999", new Vector3(7.1f, 1.0f, 3.85f), Bicim.Cerceve, "1999", "Çerçeveli bir fotoğraf, 1999", "",
            "1999. Usta'nın yanında ben. On dört yaşındayım, elimde tamir ettiğim ilk walkman.",
            "Benim zamanımda bu fotoğraf yoktu. Usta dükkânı kapatırken her şeyi atmıştı.");
        AniKur(k, "tahliye", new Vector3(-1.9f, 1.25f, 7.75f), Bicim.Yok, "", "Tahliye kararı", "",
            "“14.12.2004 itibarıyla pasaj boşaltılacaktır.” Birkaç saat sonra yani.",
            "Benim geldiğim yerde bu kapı mühürlendi, yirmi iki yıl açılmadı. Yarın da iş makineleri giriyor.");
        Kaydet();
    }

    static void Gun1V2()
    {
        EditorSceneManager.OpenScene(Gun1, OpenSceneMode.Single);
        TimeLoopManager t = Object.FindAnyObjectByType<TimeLoopManager>(FindObjectsInactive.Include);
        Ayarla(t, "sonrakiSahne", "01c_2026_Ara2");
        Monolog("Aynı gece. Kaset beni yine geri getirdi.",
                "2026'da duydum: yayın bir şalter sesiyle kesiliyor. Şapkalı adam bu gece burada.",
                "Kim olduğunu öğrenmeden onu durduramam. Etrafa iyi bakmalıyım.");
        Diyalog("NPC_Sabotajci", new[]
        {
            "Ne bakıyorsun evlat? Pasajın son gecesi, hatıra olsun diye geldim.",
            "Usta sana da “çırak” diyor demek. Eskiden başkasına derdi."
        }, new[] { "Acelem var, çekil önümden.", "Müteahhit bana tek şey söyledi: bu gece müzik sussun. Ben zaten on yıldır susuyorum." },
        "Selim yıkım şirketi için çalışıyor. Onunla konuşurken yerinden kıpırdamıyor.", null, "", false);
        Kosullu("NPC_Sabotajci", new[]
        {
            K("Defteri okuduysa", new[] { IpDefter }, new[]
            {
                "…Parayı bulmuş mu? Rafın arkasında mı?",
                "On yıl. On yıldır herkes beni hırsız biliyor, o da susuyor.",
                "Bana bunu bu gece söyleme çırak. Bu gece işim var."
            }, IpSelimDert, "", false, null, false, true),
            K("Afişi gördüyse", new[] { IpGrup }, new[]
            {
                "O afiş hâlâ duruyor mu? …Evet, solisttim. Bu sahnede söylerdim.",
                "Usta'nın ilk çırağıydım. Kasadan para eksildi, beni kovdu. Dinlemedi bile.",
                "Şarkım da o gün bitti. Şimdi pasaj da bitecek."
            }, "Selim bir zamanlar Usta'nın çırağıymış. Hırsızlıkla suçlanıp kovulmuş.", "", false, null, false, true)
        });
        Transform k = AniKok();
        AniKur(k, "gecetreni", new Vector3(3.25f, 1.95f, 7.93f), Bicim.Afis, "GECE\nTRENİ\n<size=55%>canlı · 1994\nvokal: Selim A.</size>", "Sararmış bir konser afişi, 1994", IpGrup,
            "“Gece Treni, 1994. Vokal: Selim A.” Şapkalı adam bir zamanlar bu sahnede şarkı söylemiş.",
            "Bunu ona sormalıyım.");
        AniKur(k, "defter", new Vector3(7.1f, 1.0f, 3.8f), Bicim.Defter, "", "Usta'nın eski kasa defteri", IpDefter,
            "Kasa defteri, 1994. “Para eksik. Selim'i kovdum.”",
            "Altında başka bir mürekkep: “Parayı rafın arkasında buldum. Selim almamış. Ona söyleyemedim.”");
        Kaydet();
    }

    static void Gun2V2()
    {
        EditorSceneManager.OpenScene(Gun2, OpenSceneMode.Single);
        TimeLoopManager t = Object.FindAnyObjectByType<TimeLoopManager>(FindObjectsInactive.Include);
        Monolog("Aynı gece, üçüncü kez. Selim artık içeri giremiyor.",
                "Ama 2026'da kaset boştu. İçeriden biri onu değiştiriyor.");
        Diyalog("NPC_Teknisyen", new[]
        {
            "Panoyu kilitledim, anahtar cebimde. Bu gece kimse şalter indiremez.",
            "Kapıdaki Selim… benim ilk çırağımdı. Ona büyük bir haksızlık ettim.",
            "Demo kaseti hâlâ ön tezgâhta durur. Götürüp vermeye yüzüm olmadı."
        }, new[] { "Selim benim ilk çırağımdı. Demo kaseti ön tezgâhta; vermeye yüzüm olmadı.", "Belki sen verirsin. Benden iyi konuşursun." },
        "Selim'in 1994 demosu Usta'nın ön tezgâhında duruyor.", null, "", false);
        Diyalog("NPC_Sabotajci", new[]
        {
            "Bana öyle bakma evlat. İçeri girmem yasak, görüyorsun.",
            "Bir pasajın yıkılması için içeriden tek bir kişi yeter."
        }, new[] { "Birini bekliyorum evlat. İşim bitince konuşuruz… belki." }, "", null, "", false);
        Kosullu("NPC_Sabotajci", new[]
        {
            K("İtiraftan sonra", new[] { IpItiraf }, new[] { "Demek kızı konuşturdun.", "Bu gece sizin olsun evlat. Zaten hep sizindi." }, "", "", false, null, false, true)
        });

        // Selim'in demosu (isteğe bağlı görev)
        foreach (string ad in new[] { "Selim_Demo", "SelimYonetici" }) { GameObject e = AfterHoursIcerik.Bul(ad); if (e != null) Object.DestroyImmediate(e); }
        GameObject demo = Object.Instantiate(AfterHoursIcerik.Bul("CD_Dogru"));
        demo.name = "Selim_Demo";
        demo.SetActive(true);
        demo.transform.SetParent(null);
        demo.transform.position = new Vector3(8.0f, 1.04f, 3.75f);
        AfterHoursEsya.Kaset(demo, "GECE TRENİ\n1994");
        Ayarla(demo.GetComponent<CarryableObject>(), "esyaAdi", "SelimDemo");
        Ayarla(demo.GetComponent<Inspectable>(), "etiket", "“Gece Treni”, 1994 demosu. Kapağında: Selim A.");

        GameObject selim = AfterHoursIcerik.Bul("NPC_Sabotajci");
        Transform tutma = selim.transform.Find("TutmaNoktasi");
        if (tutma == null) { tutma = new GameObject("TutmaNoktasi").transform; tutma.SetParent(selim.transform, false); tutma.localPosition = new Vector3(0f, 1.35f, 0f); }
        ItemReceiver alici = selim.GetComponent<ItemReceiver>() ?? selim.AddComponent<ItemReceiver>();
        SerializedObject aso = new SerializedObject(alici);
        Dizi(aso.FindProperty("kabulEdilenEsyalar"), new[] { "SelimDemo" });
        aso.FindProperty("tutmaNoktasi").objectReferenceValue = tutma;
        aso.ApplyModifiedProperties();

        SelimYonetici sy = new GameObject("SelimYonetici").AddComponent<SelimYonetici>();
        SerializedObject so = new SerializedObject(sy);
        so.FindProperty("selim").objectReferenceValue = alici;
        so.FindProperty("kurye").objectReferenceValue = AfterHoursIcerik.Bul("NPC_Kurye").GetComponent<SabotajciAI>();
        so.FindProperty("ipucu").stringValue = IpSelimSoz;
        Dizi(so.FindProperty("selimIlk"), new[] { "“Gece Treni, 1994”… Bu benim sesim. Bunu nereden buldun?", "Usta bana hırsız dedi, sonra demomu mu sakladı?" });
        Dizi(so.FindProperty("senSoz"), new[] { "Parayı rafın arkasında bulmuş. Senin almadığını on yıldır biliyor.", "Söylemeye yüzü olmamış. Deftere yazmış." });
        Dizi(so.FindProperty("selimSon"), new[] { "On yıl… Ben bu pasajın yıkılmasını on yıl bekledim.", "KURYE! O kaseti bırak. Borcun da silindi, duydun mu?" });
        Dizi(so.FindProperty("kuryeSoz"), new[] { "Duydum… Selim'e çalışan bendim çırak. Annemin hastane borcu içindi.", "Gerçek kaset masada kalıyor. Yayını kurtar." });
        so.ApplyModifiedProperties();

        LoopLog ll = Object.FindAnyObjectByType<LoopLog>(FindObjectsInactive.Include);
        SerializedObject lso = new SerializedObject(ll);
        SerializedProperty ea = lso.FindProperty("esyaAdlari");
        bool var = false;
        for (int i = 0; i < ea.arraySize; i++) if (ea.GetArrayElementAtIndex(i).FindPropertyRelative("kodAdi").stringValue == "SelimDemo") var = true;
        if (!var)
        {
            ea.arraySize++;
            ea.GetArrayElementAtIndex(ea.arraySize - 1).FindPropertyRelative("kodAdi").stringValue = "SelimDemo";
            ea.GetArrayElementAtIndex(ea.arraySize - 1).FindPropertyRelative("gorunenAd").stringValue = "“Gece Treni” demosu";
        }
        lso.ApplyModifiedProperties();

        Ayarla(t, "istegeBagliYazi", "Ek: Selim'in demosunu ona götür");
        Ayarla(t, "istegeBagliEtki", "selim");
        Ayarla(t, "kazanmaMesajiEtkili", "Gece yarısı. Gerçek kaset döndü, ilk notalar pasajı doldurdu.\nSelim kapıda şapkasını çıkardı ve on yıl sonra ilk kez içeri girdi.");

        Transform k = AniKok();
        AniKur(k, "imza", new Vector3(7.7f, 0.5f, -6.95f), Bicim.Kagit, "", "İmza föyü: “Pasajımıza dokunma”", "",
            "“Pasajımıza dokunma.” Yalnızca on bir imza var.",
            "DJ yayında şehri buraya çağıracaktı. Bu yüzden müziği susturmak istediler.");
        AniKur(k, "nobet", new Vector3(-6.75f, 1.0f, 3.75f), Bicim.Kagit, "", "13 Aralık nöbet kâğıdı", "",
            "“13 Aralık nöbeti: Usta, DJ, Kurye.” Benim adımın üstü çizilmiş.",
            "Yanında Usta'nın yazısı: “Çırak eve gitsin. Buranın bittiğini görmesin.”",
            "O gece burada değildim, çünkü beni korumak istemişti.");
        Kaydet();
    }

    static void Monolog(params string[] satirlar)
    {
        GameObject g = GameObject.Find("AcilisMonologu");
        if (g != null) Object.DestroyImmediate(g);
        SerializedObject so = new SerializedObject(new GameObject("AcilisMonologu").AddComponent<AcilisMonologu>());
        Dizi(so.FindProperty("satirlar"), satirlar);
        so.ApplyModifiedProperties();
    }

    // ---------- Anılar ----------
    enum Bicim { Yok, Cerceve, Afis, Defter, Kagit }

    static Transform AniKok()
    {
        GameObject e = GameObject.Find("Anilar");
        if (e != null) Object.DestroyImmediate(e);
        return new GameObject("Anilar").transform;
    }

    static void AniKur(Transform kok, string kimlik, Vector3 yer, Bicim bicim, string yazi, string etiket, string ipucu, params string[] satirlar)
    {
        GameObject g = new GameObject("Ani_" + kimlik);
        g.transform.SetParent(kok, false);
        g.transform.position = yer;
        SphereCollider c = g.AddComponent<SphereCollider>();
        c.isTrigger = true; c.radius = 0.45f;
        Ayarla(g.AddComponent<Inspectable>(), "etiket", etiket);

        Material kagit = AniMat("Ani_Kagit", new Color32(228, 214, 182, 255), Color.black);
        Material koyu = AniMat("Ani_Koyu", new Color32(74, 44, 28, 255), Color.black);
        Material foto = AniMat("Ani_Foto", new Color32(150, 128, 98, 255), Color.black);
        Material isikli = AniMat("Ani_Isaret", new Color32(255, 196, 96, 255), new Color(1f, 0.62f, 0.2f) * 3.2f);
        Vector3 isaretYeri = new Vector3(0f, 0.62f, 0f);
        switch (bicim)
        {
            case Bicim.Cerceve:
                AniParca(g.transform, new Vector3(0, 0.22f, 0), new Vector3(0.44f, 0.36f, 0.04f), koyu).localRotation = Quaternion.Euler(12f, 25f, 0f);
                AniParca(g.transform, new Vector3(-0.01f, 0.222f, -0.024f), new Vector3(0.36f, 0.28f, 0.02f), foto).localRotation = Quaternion.Euler(12f, 25f, 0f);
                break;
            case Bicim.Defter:
                AniParca(g.transform, new Vector3(0, 0.03f, 0), new Vector3(0.46f, 0.05f, 0.34f), koyu).localRotation = Quaternion.Euler(0f, 18f, 0f);
                AniParca(g.transform, new Vector3(0, 0.06f, 0), new Vector3(0.42f, 0.02f, 0.30f), kagit).localRotation = Quaternion.Euler(0f, 18f, 0f);
                break;
            case Bicim.Kagit:
                AniParca(g.transform, new Vector3(0, 0.015f, 0), new Vector3(0.30f, 0.012f, 0.40f), kagit).localRotation = Quaternion.Euler(0f, -14f, 0f);
                break;
            case Bicim.Afis:
                AniParca(g.transform, Vector3.zero, new Vector3(1.05f, 1.45f, 0.02f), AniMat("Ani_Afis", new Color32(38, 58, 84, 255), Color.black));
                TextMeshPro tm = new GameObject("Yazi").AddComponent<TextMeshPro>();
                tm.transform.SetParent(g.transform, false);
                tm.transform.localPosition = new Vector3(0, 0, -0.02f);
                tm.text = yazi; tm.alignment = TextAlignmentOptions.Center; tm.color = new Color32(240, 214, 160, 255);
                tm.rectTransform.sizeDelta = new Vector2(0.92f, 1.3f);
                tm.enableAutoSizing = true; tm.fontSizeMin = 1f; tm.fontSizeMax = 4f;
                tm.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/BarlowCondensed-Bold SDF.asset");
                c.center = new Vector3(0, -0.7f, -0.25f); c.radius = 0.6f;
                isaretYeri = new Vector3(0f, 0.95f, -0.25f);
                break;
            case Bicim.Yok:
                isaretYeri = new Vector3(0f, 1.95f, -0.2f);
                break;
        }

        Transform isaret = AniParca(g.transform, isaretYeri, Vector3.one * 0.13f, isikli);
        isaret.name = "Isaret";
        isaret.localRotation = Quaternion.Euler(45f, 0f, 35f);
        Light l = new GameObject("Isik").AddComponent<Light>();
        l.transform.SetParent(g.transform, false);
        l.transform.localPosition = isaretYeri + new Vector3(0f, 0f, -0.15f);
        l.type = LightType.Point; l.range = 2.2f; l.intensity = 1.6f; l.color = new Color(1f, 0.72f, 0.36f);

        SerializedObject so = new SerializedObject(g.AddComponent<Ani>());
        so.FindProperty("kimlik").stringValue = kimlik;
        so.FindProperty("verilenIpucu").stringValue = ipucu;
        so.FindProperty("isaret").objectReferenceValue = isaret;
        so.FindProperty("isik").objectReferenceValue = l;
        Dizi(so.FindProperty("satirlar"), satirlar);
        so.ApplyModifiedProperties();
    }

    static Transform AniParca(Transform p, Vector3 yer, Vector3 boy, Material m)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(p, false);
        g.transform.localPosition = yer;
        g.transform.localScale = boy;
        g.GetComponent<MeshRenderer>().sharedMaterial = m;
        return g.transform;
    }

    static Material AniMat(string ad, Color renk, Color isima)
    {
        string yol = "Assets/Art/Karakter/Malzeme/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, yol); }
        m.SetColor("_BaseColor", renk);
        m.SetFloat("_Smoothness", 0.2f);
        if (isima.maxColorComponent > 0f)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", isima);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        }
        EditorUtility.SetDirty(m);
        return m;
    }
}
