using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Editör aracı: Bölüm 2 "Sabotaj" — Level_SonYayin'in kopyası üzerine kurulur.
// Yıkım şirketinin adamı Selim, son yayını üç planla engellemeye çalışır (pano, kablo, kaset).
// Oyuncu her döngüde biraz daha fazlasını görür; öğrendikleri İpucu Defteri'ne yazılır.
public static class AfterHoursSabotaj
{
    const string Bolum1 = "Assets/Scenes/Level_SonYayin.unity";
    const string Bolum2 = "Assets/Scenes/Level_Sabotaj.unity";
    const string EskiBolum2 = "Assets/Scenes/Level_Bolum2.unity";

    public static void Konumlar()
    {
        string[] adlar = { "Player", "NPC_DJ", "NPC_Kurye", "NPC_Teknisyen", "Tamirci_Tezgah", "Tamir_Tezgahi", "MuzikDukkani_Tezgah",
            "Sahne", "SesSistemi", "Slot_Teslimat", "CD_Dogru", "Ekipman", "WP_MuzikDukkani", "WP_Sahne", "WP_SesSistemi", "NPC_Sabotajci", "Elektrik_Panosu", "Kilit" };
        var ci = System.Globalization.CultureInfo.InvariantCulture;
        string s = "";
        foreach (string a in adlar)
        {
            GameObject g = AfterHoursIcerik.Bul(a);
            if (g == null) { s += a + ": YOK\n"; continue; }
            Vector3 p = g.transform.position;
            s += a + ": " + p.x.ToString("0.0", ci) + " " + p.y.ToString("0.0", ci) + " " + p.z.ToString("0.0", ci) + "\n";
        }
        ClaudeKopru.Yaz(s);
    }

    // 1) Bölüm 1 açıkken: sonraki bölüm Sabotaj olsun, kazanma metni merak uyandırsın
    public static void Bolum1Bagla()
    {
        TimeLoopManager t = Object.FindAnyObjectByType<TimeLoopManager>(FindObjectsInactive.Include);
        Ayarla(t, "sonrakiSahne", "Level_Sabotaj");
        Ayarla(t, "kazanmaMesaji", "Son yayın başladı. Pasajda doğru kayıt çalıyor.\nAma sahnenin arkasında, şapkalı bir adam saatine bakıyordu...");
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        ClaudeKopru.Yaz("Bölüm 1 → Sabotaj bağlandı");
    }

    // 2) Sabotaj sahnesini kopyalayıp kurar (Bölüm 1 kaydedilmiş olmalı)
    public static void Kur()
    {
        AssetDatabase.DeleteAsset(Bolum2);
        AssetDatabase.CopyAsset(Bolum1, Bolum2);
        EditorSceneManager.OpenScene(Bolum2, OpenSceneMode.Single);

        GameObject items = GameObject.Find("Items");
        Transform wp = GameObject.Find("Waypoints") != null ? GameObject.Find("Waypoints").transform : null;

        // --- Eşyalar: doğru kaset tezgâhta, yanlış kayıt yok
        GameObject yanlis = AfterHoursIcerik.Bul("CD_Yanlis");
        GameObject dogru = AfterHoursIcerik.Bul("CD_Dogru");
        GameObject slot = AfterHoursIcerik.Bul("Slot_Teslimat");
        if (yanlis != null) yanlis.SetActive(false);
        if (dogru != null && slot != null)
        {
            dogru.transform.position = new Vector3(slot.transform.position.x, dogru.transform.position.y + 1.0f, slot.transform.position.z);
            Ayarla(slot.GetComponent<PlacementSlot>(), "baslangicEsyasi", dogru.GetComponent<CarryableObject>());
            Inspectable ins = dogru.GetComponent<Inspectable>();
            if (ins != null) Ayarla(ins, "etiket", "“Son Yayın” kaseti — 13.12.2004");
        }

        // --- Elektrik panosu (sağ duvar, servisin önünde) + kilit yuvası
        Material koyuMetal = Malzeme("Pano_Metal", new Color32(70, 76, 72, 255), 0.45f);
        Material sari = Malzeme("Pano_Uyari", new Color32(214, 170, 60, 255), 0.3f);
        Material pirinc = Malzeme("Kilit_Pirinc", new Color32(196, 150, 70, 255), 0.7f);

        GameObject pano = Kutu("Elektrik_Panosu", null, new Vector3(11.7f, 1.45f, 0.4f), new Vector3(0.22f, 1.25f, 0.95f), koyuMetal, true);
        Kutu("Pano_Kapak", pano.transform, new Vector3(11.57f, 1.45f, 0.4f), new Vector3(0.04f, 1.15f, 0.85f), koyuMetal, false);
        Kutu("Pano_Uyari", pano.transform, new Vector3(11.54f, 1.8f, 0.4f), new Vector3(0.02f, 0.2f, 0.3f), sari, false);
        Kutu("Pano_Rafi", pano.transform, new Vector3(11.45f, 0.75f, 0.4f), new Vector3(0.6f, 0.08f, 0.8f), koyuMetal, true);
        Inspectable panoIns = pano.AddComponent<Inspectable>();
        Ayarla(panoIns, "etiket", "Elektrik panosu — kilit takılabilir");

        GameObject kilitYuva = new GameObject("Slot_PanoKilidi");
        kilitYuva.transform.position = new Vector3(11.45f, 1.0f, 0.4f);
        PlacementSlot ps = kilitYuva.AddComponent<PlacementSlot>();
        Ayarla(ps, "etiket", "Pano kilidi");

        // Kilit: Usta'nın tezgâhında
        GameObject kilit = Kutu("Kilit", items != null ? items.transform : null, new Vector3(9.6f, 1.2f, 7.3f), new Vector3(0.22f, 0.26f, 0.12f), pirinc, true);
        CarryableObject kc = kilit.AddComponent<CarryableObject>();
        Ayarla(kc, "esyaAdi", "Kilit");
        Inspectable kIns = kilit.AddComponent<Inspectable>();
        Ayarla(kIns, "etiket", "Pano kilidi — Usta'nın tezgâhı");

        // --- Selim'in noktaları
        Transform wpGiris = Nokta("WP_Selim_Giris", wp, new Vector3(10.2f, 0f, -6.4f));
        Transform wpPano = Nokta("WP_Selim_Pano", wp, new Vector3(10.7f, 0f, 0.4f));
        Transform wpKablo = Nokta("WP_Selim_Kablo", wp, new Vector3(5.0f, 0f, -4.0f));
        Transform wpKaset = Nokta("WP_Selim_Kaset", wp, new Vector3(-7.6f, 0f, 2.6f));
        Transform wpCikis = Nokta("WP_Selim_Cikis", wp, new Vector3(11.0f, 0f, -7.2f));

        // --- Selim: Kurye'nin kopyası (ajan, konuşma, isim etiketi hazır gelir)
        GameObject kurye = AfterHoursIcerik.Bul("NPC_Kurye");
        GameObject selim = Object.Instantiate(kurye, kurye.transform.parent);
        selim.name = "NPC_Sabotajci";
        selim.transform.position = new Vector3(wpGiris.position.x, kurye.transform.position.y, wpGiris.position.z);
        selim.transform.rotation = Quaternion.Euler(0f, -60f, 0f);
        foreach (var c in selim.GetComponents<NPCCourier>()) Object.DestroyImmediate(c);
        foreach (var c in selim.GetComponents<ItemReceiver>()) Object.DestroyImmediate(c);
        NavMeshAgent ag = selim.GetComponent<NavMeshAgent>();
        ag.speed = 2.3f;
        NPCRoutine sr = selim.GetComponent<NPCRoutine>();
        Ayarla(sr, "npcAdi", "Selim");
        Rutin("NPC_Sabotajci");
        foreach (TextMeshPro tm in selim.GetComponentsInChildren<TextMeshPro>(true))
            if (tm.text.Contains("Kurye")) tm.text = "Selim";
        foreach (TextMeshProUGUI tm in selim.GetComponentsInChildren<TextMeshProUGUI>(true))
            if (tm.text.Contains("Kurye")) tm.text = "Selim";

        SabotajciAI ai = selim.AddComponent<SabotajciAI>();
        SerializedObject so = new SerializedObject(ai);
        so.FindProperty("cikis").objectReferenceValue = wpCikis;
        so.FindProperty("sabotajSesi").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/statik.wav");
        SerializedProperty pl = so.FindProperty("planlar");
        pl.arraySize = 3;
        Plan(pl.GetArrayElementAtIndex(0), "Pano", SabotajciAI.PlanTuru.Pano, 14f, 34f, wpPano, pano.transform, ps,
            "Saat 23:42. Pasajın bütün ışıkları bir anda söndü.\nKaranlıkta kimse yayını başlatamadı.",
            "Selim panoyu açıp şalteri indirdi. Işıklar söndü.",
            "Işıklar bir anda söndü.",
            "Selim gecenin başında elektrik panosuna gidip şalteri indiriyor.",
            "Işıklar döngünün başında sönüyor. Pano sağ duvarda, servisin önünde.",
            "Selim panoyu kilitli buldu, söylenerek uzaklaştı.",
            "Pano kilitliyken Selim bir sonraki planına geçiyor.");
        Plan(pl.GetArrayElementAtIndex(1), "Kablo", SabotajciAI.PlanTuru.Kablo, 26f, 50f, wpKablo, AfterHoursIcerik.Bul("SesSistemi").transform, null,
            "Hoparlörlerden bir cızırtı, sonra sessizlik.\nBiri sahnedeki ses kablosunu kesmişti.",
            "Selim ses sisteminin arkasına eğilip kabloyu kesti.",
            "Sahnedeki ses aniden kesildi.",
            "Selim sahnedeki ses kablosunu kesmeye gidiyor. Usta oradaysa yaklaşamaz.",
            "Ses sahnede kesildi. Ses sisteminin başında kimse yoktu.",
            "", "");
        Plan(pl.GetArrayElementAtIndex(2), "Kaset", SabotajciAI.PlanTuru.Kaset, 40f, 70f, wpKaset, slot.transform, slot.GetComponent<PlacementSlot>(),
            "Kurye dükkâna vardığında tezgâh boştu.\n“Son Yayın” kaseti ortadan kaybolmuştu.",
            "Selim tezgâhtaki kaseti cebine attı.",
            "Müzik dükkânındaki kaset kayboldu.",
            "Selim, kurye gelmeden kaseti tezgâhtan çalmaya gidiyor.",
            "Kaset, kurye almadan önce tezgâhtan kayboluyor.",
            "Selim tezgâhta kaseti bulamadı, eli boş döndü.",
            "Kaset tezgâhta değilse Selim eli boş kalıyor.");
        so.ApplyModifiedProperties();

        // --- Rutinler
        Transform wpSes = AfterHoursIcerik.Bul("WP_SesSistemi").transform;
        Transform wpSahne = AfterHoursIcerik.Bul("WP_Sahne").transform;
        Transform wpDukkan = AfterHoursIcerik.Bul("WP_MuzikDukkani").transform;
        Rutin("NPC_Teknisyen", ("Ses sistemine gidiyor", 44f, wpSes));
        Rutin("NPC_DJ", ("Sahneye çıkıyor", 30f, wpSahne));
        Rutin("NPC_Kurye", ("Dükkâna gidiyor", 48f, wpDukkan), ("Kaseti sahneye götürüyor", 58f, wpSahne));

        // --- Diyaloglar
        Diyalog("NPC_DJ", new[]
        {
            "Yine sen. Bu gece bir şey olacak, hissediyorum.",
            "Yıkım şirketinden bir adam var, Selim. Sabahtan beri pasajı kolaçan ediyor.",
            "Yayın gece yarısı. Kaset tezgâhta, kurye getirecek. Sesi Usta bağlayacak.",
            "Bir şey ters giderse… bu kez sen buradasın. Gözünü dört aç."
        }, new[] { "Kaset kuryede, ses Usta'da. Gerisini sen kolla, çırak." }, null, null);
        Diyalog("NPC_Teknisyen", new[]
        {
            "Panonun anahtarı da kilidi de bende, evlat. Kırk yıldır öyle.",
            "Kilit tezgâhın üstünde duruyor. Bu gece takmayı unuttum galiba."
        }, new[] { "Kilit mi? Tezgâhın üstünde duruyor, pano için. Al götür, evlat.", "Kabloyu şimdi mi bağlayayım? Peki, hemen sahneye geçiyorum." },
        "Usta: Panonun kilidi elektronik servisteki tezgâhta.", wpSes, "Usta'yla konuşursan ses sistemine erkenden gidiyor.", true);
        Diyalog("NPC_Kurye", new[]
        {
            "Kaseti gece yarısına doğru dükkândan alıp sahneye götüreceğim.",
            "Erken gidip ne yapayım? Biraz soluklanıyorum."
        }, new[] { "Erken mi? Tamam, kaseti şimdi alıp sahneye götürürüm." },
        null, wpDukkan, "Kurye'yle konuşursan kaseti erkenden almaya gidiyor.", false);
        Diyalog("NPC_Sabotajci", new[]
        {
            "Ne bakıyorsun evlat? Pasajın son gecesi, hatıra olsun diye geldim.",
            "Yarın buraya iş makineleri girecek. Müzik de susacak, merak etme."
        }, new[] { "Acelem var, çekil önümden.", "…Sen kimsin ki? Neyse. Yoluma bakayım." },
        "Selim yıkım şirketinden. Onunla konuşurken yerinden kıpırdamıyor.", null);

        // --- Döngü Kaydı: kasetin görünen adı
        LoopLog ll = Object.FindAnyObjectByType<LoopLog>(FindObjectsInactive.Include);
        if (ll != null)
        {
            SerializedObject lso = new SerializedObject(ll);
            SerializedProperty ea = lso.FindProperty("esyaAdlari");
            for (int i = 0; ea != null && i < ea.arraySize; i++)
                if (ea.GetArrayElementAtIndex(i).FindPropertyRelative("kodAdi").stringValue == "DogruCD")
                    ea.GetArrayElementAtIndex(i).FindPropertyRelative("gorunenAd").stringValue = "“Son Yayın” kaseti";
            lso.ApplyModifiedProperties();
        }
        GameObject kablo = AfterHoursIcerik.Bul("Ekipman");
        if (kablo != null) kablo.SetActive(false);

        // --- Bölüm ayarları
        TimeLoopManager t = Object.FindAnyObjectByType<TimeLoopManager>(FindObjectsInactive.Include);
        Ayarla(t, "gorevBasligi", "Son yayını koru");
        Ayarla(t, "hedef1Yazi", "Kaset DJ'e ulaşsın");
        Ayarla(t, "hedef2Yazi", "Ses sistemi bağlansın");
        Ayarla(t, "hedef3Yazi", "Selim'in planlarını boz");
        Ayarla(t, "ipucu1", "Pasajda biri yayını engellemeye çalışıyor. İzle, konuş; öğrendiklerin deftere yazılır.");
        Ayarla(t, "ipucu2", "Selim'in planlarını sırayla boz: önce pano, sonra sahne, sonra kaset.");
        Ayarla(t, "kazanmaMesaji", "Gece yarısı. İlk notalar hoparlörlerden yükseldi.\nSelim pasajdan eli boş çıktı. Bu kez müzik susmadı.");
        Ayarla(t, "sonrakiSahne", "");
        SerializedObject ts = new SerializedObject(t);
        ts.FindProperty("donguSuresi").floatValue = 80f;
        ts.FindProperty("yayinSaatindeKontrol").boolValue = true;
        ts.FindProperty("sesDJdenOnceHazirOlmali").boolValue = false;
        ts.FindProperty("ipucuSesi").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/ui_secim.wav");
        ts.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());

        // Build listesi: eski Bölüm 2 (koliler) yerine Sabotaj
        var liste = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        liste.RemoveAll(x => x.path == Bolum2 || x.path == EskiBolum2);
        int b1 = liste.FindIndex(x => x.path == Bolum1);
        liste.Insert(b1 + 1, new EditorBuildSettingsScene(Bolum2, true));
        EditorBuildSettings.scenes = liste.ToArray();
        ClaudeKopru.Yaz("Sabotaj bölümü kuruldu");
    }

    static void Plan(SerializedProperty e, string ad, SabotajciAI.PlanTuru tur, float bas, float son, Transform hedef, Transform korunan, PlacementSlot slot,
        string basariMesaji, string kayitGoruldu, string kayitGorulmedi, string ipucuGoruldu, string ipucuGorulmedi, string engelKaydi, string engelIpucu)
    {
        e.FindPropertyRelative("ad").stringValue = ad;
        e.FindPropertyRelative("tur").enumValueIndex = (int)tur;
        e.FindPropertyRelative("baslamaZamani").floatValue = bas;
        e.FindPropertyRelative("sonZaman").floatValue = son;
        e.FindPropertyRelative("hedef").objectReferenceValue = hedef;
        e.FindPropertyRelative("korunanNesne").objectReferenceValue = korunan;
        e.FindPropertyRelative("slot").objectReferenceValue = slot;
        e.FindPropertyRelative("gerekenEsya").stringValue = "Kilit";
        e.FindPropertyRelative("kasetEsyasi").stringValue = "DogruCD";
        e.FindPropertyRelative("basariMesaji").stringValue = basariMesaji;
        e.FindPropertyRelative("basariKaydiGoruldu").stringValue = kayitGoruldu;
        e.FindPropertyRelative("basariKaydiGorulmedi").stringValue = kayitGorulmedi;
        e.FindPropertyRelative("ipucuGoruldu").stringValue = ipucuGoruldu;
        e.FindPropertyRelative("ipucuGorulmedi").stringValue = ipucuGorulmedi;
        e.FindPropertyRelative("engelKaydi").stringValue = engelKaydi;
        e.FindPropertyRelative("engelIpucu").stringValue = engelIpucu;
    }

    static Material Malzeme(string ad, Color renk, float parlak)
    {
        string yol = "Assets/Art/Karakter/Malzeme/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, yol);
        }
        m.SetColor("_BaseColor", renk);
        m.SetFloat("_Smoothness", parlak);
        EditorUtility.SetDirty(m);
        return m;
    }

    static GameObject Kutu(string ad, Transform parent, Vector3 pos, Vector3 olcek, Material m, bool carpisma)
    {
        GameObject k = GameObject.CreatePrimitive(PrimitiveType.Cube);
        k.name = ad;
        if (parent != null) k.transform.SetParent(parent, true);
        k.transform.position = pos;
        if (parent != null)
            k.transform.localScale = new Vector3(olcek.x / parent.lossyScale.x, olcek.y / parent.lossyScale.y, olcek.z / parent.lossyScale.z);
        else
            k.transform.localScale = olcek;
        k.GetComponent<MeshRenderer>().sharedMaterial = m;
        if (!carpisma) Object.DestroyImmediate(k.GetComponent<Collider>());
        return k;
    }

    static Transform Nokta(string ad, Transform parent, Vector3 pos)
    {
        GameObject g = new GameObject(ad);
        if (parent != null) g.transform.SetParent(parent, true);
        g.transform.position = pos;
        return g.transform;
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

    static void Diyalog(string npc, string[] satirlar, string[] gorevde, string ipucu, Transform gidilecek, string gorevdeIpucu = "", bool rutiniBirak = false)
    {
        NPCDialogue d = AfterHoursIcerik.Bul(npc).GetComponent<NPCDialogue>();
        SerializedObject so = new SerializedObject(d);
        SerializedProperty s = so.FindProperty("satirlar");
        s.arraySize = satirlar.Length;
        for (int i = 0; i < satirlar.Length; i++) s.GetArrayElementAtIndex(i).stringValue = satirlar[i];
        SerializedProperty g = so.FindProperty("gorevSirasindaSatirlar");
        g.arraySize = gorevde.Length;
        for (int i = 0; i < gorevde.Length; i++) g.GetArrayElementAtIndex(i).stringValue = gorevde[i];
        so.FindProperty("gorevSirasindaSatir").stringValue = gorevde.Length > 0 ? gorevde[0] : "";
        so.FindProperty("verilenIpucu").stringValue = ipucu ?? "";
        so.FindProperty("gorevdeGidilecekYer").objectReferenceValue = gidilecek;
        so.FindProperty("gorevdeVerilenIpucu").stringValue = gorevdeIpucu;
        so.FindProperty("gidinceRutiniBirak").boolValue = rutiniBirak;
        so.ApplyModifiedProperties();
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
}
