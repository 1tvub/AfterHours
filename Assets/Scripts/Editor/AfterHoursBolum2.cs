using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Editör aracı: Bölüm 2 "Koliler" — Level_SonYayin'in kopyası üzerine kurulur.
// Taşınma kolileri NavMesh'i oyar; Usta'nın kısa yolu kapalıdır. Oyuncu ya koliyi kaldırır
// ya da DJ'i yolda konuşarak oyalar. DJ sahneye çıktığında ses hazır değilse yayın sessiz başlar.
public static class AfterHoursBolum2
{
    const string Bolum1 = "Assets/Scenes/Level_SonYayin.unity";
    const string Bolum2 = "Assets/Scenes/Level_Bolum2.unity";

    // 1) Bölüm 1 açıkken: sonuç ekranına "Sonraki bölüm" butonu ve bağlantı
    public static void Bolum1Bagla()
    {
        SonrakiButonuEkle();
        TimeLoopManager t = Object.FindAnyObjectByType<TimeLoopManager>(FindObjectsInactive.Include);
        Ayarla(t, "sonrakiSahne", "Level_Bolum2");
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        ClaudeKopru.Yaz("Bölüm 1 → Bölüm 2 bağlandı");
    }

    // 2) Bölüm 2 sahnesini kopyalayıp kurar (Bölüm 1 kaydedilmiş olmalı)
    public static void Kur()
    {
        AssetDatabase.DeleteAsset(Bolum2);
        AssetDatabase.CopyAsset(Bolum1, Bolum2);
        EditorSceneManager.OpenScene(Bolum2, OpenSceneMode.Single);

        Material koliMat = AfterHoursDunya.Malzeme("Koli", 0.15f);

        // Koli duvarı: z = -1 boyunca, iki boşlukla (batıda açık, doğuda hareketli koliyle kapalı)
        GameObject duvar = new GameObject("Koliler");
        float z = -1f;
        int i = 0;
        for (float x = -11.5f; x <= 11.6f; x += 0.95f, i++)
        {
            if (x > -8.3f && x < -5.4f) continue;   // Batı geçidi (açık, uzun yol)
            if (x > 5.3f && x < 7.3f) continue;     // Doğu geçidi (Koli_A burada)
            float boy = (i % 3 == 0) ? 0.85f : 0.9f;
            Koli("Koli_" + i, duvar.transform, new Vector3(x, boy / 2f, z + ((i % 2) * 0.06f)), boy, koliMat, false);
            if (i % 4 == 1) Koli("KoliUst_" + i, duvar.transform, new Vector3(x + 0.05f, boy + 0.38f, z), 0.75f, koliMat, false);
        }

        // Hareketli koli: Usta'nın kısa yolunu kapatıyor
        GameObject items = GameObject.Find("Items");
        GameObject koliA = Koli("Koli_KisaYol", items != null ? items.transform : null, new Vector3(6.05f, 0.45f, z), 0.9f, koliMat, true);

        // Eşyalar: kayıt bu sefer doğru, kablo Usta'da
        GameObject yanlis = AfterHoursIcerik.Bul("CD_Yanlis");
        GameObject dogru = AfterHoursIcerik.Bul("CD_Dogru");
        GameObject slot = AfterHoursIcerik.Bul("Slot_Teslimat");
        GameObject ekipman = AfterHoursIcerik.Bul("Ekipman");
        if (yanlis != null) yanlis.SetActive(false);
        if (ekipman != null) ekipman.SetActive(false);
        if (dogru != null && slot != null)
        {
            dogru.transform.position = new Vector3(slot.transform.position.x, dogru.transform.position.y + 1.0f, slot.transform.position.z);
            Ayarla(slot.GetComponent<PlacementSlot>(), "baslangicEsyasi", dogru.GetComponent<CarryableObject>());
        }

        // Rutinler
        Transform wpSes = AfterHoursIcerik.Bul("WP_SesSistemi").transform;
        Transform wpSahne = AfterHoursIcerik.Bul("WP_Sahne").transform;
        Rutin("NPC_Teknisyen", ("Kabloyla ses sistemine gidiyor", 12f, wpSes));
        Rutin("NPC_DJ", ("Sahneye erken çıkıyor", 13f, wpSahne));

        // Diyaloglar
        Diyalog("NPC_DJ", new[]
        {
            "Yine sen. Kayıt bu sefer doğru, kuryeye ben söyledim.",
            "Ama taşınmacılar pasajı kolilerle doldurmuş, kısa yollar kapalı.",
            "Ben sahneye erken çıkıyorum. Ustan sesi bağlamadan çıkarsam yayın sessiz başlar.",
            "Bir yolunu bul, çırak. Gece yarısına az kaldı."
        }, "Ne oldu, bir şey mi diyecektin? ...Peki, seni dinliyorum.");
        Diyalog("NPC_Teknisyen", new[]
        {
            "Kablo bende, evlat. Ama kısa yolu kolilerle kapatmışlar.",
            "Dolanmak zorunda kalırsam yayına yetişemem."
        }, "Kısa yol kapalı... dolanmam gerekecek.");

        // Bölüm ayarları
        TimeLoopManager t = Object.FindAnyObjectByType<TimeLoopManager>(FindObjectsInactive.Include);
        Ayarla(t, "gorevBasligi", "Sesi yayından önce hazırla");
        Ayarla(t, "hedef1Yazi", "Doğru kayıt DJ'e ulaşsın");
        Ayarla(t, "hedef2Yazi", "Usta sese DJ'den önce yetişsin");
        string ipucu = "Koliler yolu kapatıyor ve NPC'ler etrafından dolanıyor. Kısa yoldaki koliyi kaldır ya da DJ yürürken onunla konuşup onu oyala. Döngü Kaydı'ndaki varış saatlerine bak.";
        Ayarla(t, "ipucu1", ipucu);
        Ayarla(t, "ipucu2", ipucu);
        Ayarla(t, "kazanmaMesaji", "Ses tam zamanında geldi. Son yayın eksiksiz çaldı.\nPasaj yıkıldı; ama o gece müzik hiç kesilmedi.");
        Ayarla(t, "sonrakiSahne", "");
        SerializedObject so = new SerializedObject(t);
        so.FindProperty("sesDJdenOnceHazirOlmali").boolValue = true;
        so.FindProperty("djRutin").objectReferenceValue = AfterHoursIcerik.Bul("NPC_DJ").GetComponent<NPCRoutine>();
        so.FindProperty("sahneNoktasi").objectReferenceValue = wpSahne;
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());

        var liste = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        liste.RemoveAll(x => x.path == Bolum2);
        int b1 = liste.FindIndex(x => x.path == Bolum1);
        liste.Insert(b1 + 1, new EditorBuildSettingsScene(Bolum2, true));
        EditorBuildSettings.scenes = liste.ToArray();
        ClaudeKopru.Yaz("Bölüm 2 kuruldu (koli: " + i + ")");
    }

    static GameObject Koli(string ad, Transform parent, Vector3 pos, float boy, Material m, bool tasinabilir)
    {
        GameObject k = GameObject.CreatePrimitive(PrimitiveType.Cube);
        k.name = ad;
        if (parent != null) k.transform.SetParent(parent, true);
        k.transform.position = pos;
        k.transform.localScale = Vector3.one * boy;
        k.transform.rotation = Quaternion.Euler(0f, (pos.x * 37f) % 8f - 4f, 0f);
        k.GetComponent<MeshRenderer>().sharedMaterial = m;

        NavMeshObstacle o = k.AddComponent<NavMeshObstacle>();
        o.shape = NavMeshObstacleShape.Box;
        o.size = Vector3.one;
        o.carving = true;
        o.carveOnlyStationary = true;

        if (tasinabilir)
        {
            CarryableObject c = k.AddComponent<CarryableObject>();
            Ayarla(c, "esyaAdi", "Koli");
            Inspectable ins = k.AddComponent<Inspectable>();
            Ayarla(ins, "etiket", "Taşınma kolisi — Ustanın kısa yolunu kapatıyor");
            k.AddComponent<KoliEngeli>();
        }
        else
        {
            k.isStatic = true;
        }
        return k;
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

    static void Diyalog(string npc, string[] satirlar, string gorevde)
    {
        NPCDialogue d = AfterHoursIcerik.Bul(npc).GetComponent<NPCDialogue>();
        SerializedObject so = new SerializedObject(d);
        SerializedProperty s = so.FindProperty("satirlar");
        s.arraySize = satirlar.Length;
        for (int i = 0; i < satirlar.Length; i++) s.GetArrayElementAtIndex(i).stringValue = satirlar[i];
        so.FindProperty("gorevSirasindaSatir").stringValue = gorevde;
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

    // Sonuç ekranına "Sonraki bölüm" satırı
    static void SonrakiButonuEkle()
    {
        ResultScreen rs = Object.FindAnyObjectByType<ResultScreen>(FindObjectsInactive.Include);
        Transform panel = rs.transform.Find("Panel");
        Transform eski = panel.Find("Sonraki");
        if (eski != null) Object.DestroyImmediate(eski.gameObject);

        Button tekrar = panel.Find("YenidenDene").GetComponent<Button>();
        TextMeshProUGUI ornek = tekrar.GetComponentInChildren<TextMeshProUGUI>();

        GameObject go = Object.Instantiate(tekrar.gameObject, panel);
        go.name = "Sonraki";
        RectTransform rt = (RectTransform)go.transform;
        rt.anchoredPosition = new Vector2(80f, -768f);
        go.GetComponentInChildren<TextMeshProUGUI>().text = "<color=#CB914C>[Enter]</color>  Sonraki bölüm";
        Button b = go.GetComponent<Button>();
        b.onClick = new Button.ButtonClickedEvent();

        b.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnDown = tekrar };
        Navigation n = tekrar.navigation;
        n.selectOnUp = b;
        tekrar.navigation = n;

        SerializedObject so = new SerializedObject(rs);
        so.FindProperty("sonrakiButonu").objectReferenceValue = b;
        so.ApplyModifiedProperties();
    }
}
