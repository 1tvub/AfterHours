using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Editör aracı: Sanat Yönetimi v2'ye göre yeni arayüz parçalarını sahneye kurar.
// Menü: AfterHours > v3 > ...
// Ölçüler 1920x1080 referansında, sol üst köşeden: x sağa, y aşağı (Kairo'nun dokümanıyla aynı).
// Her parça Canvas altında ayrı bir objeye kurulur; tekrar çalıştırılırsa eskisini silip yeniden kurar.
public static class AfterHoursUIv3
{
    // ---------- Renkler (CLAUDE_UYGULAMA.md) ----------
    static readonly Color ZEMIN     = Hex(0x100D0B, 255);
    static readonly Color KREM      = Hex(0xE7D6B5, 255);
    static readonly Color AMBER     = Hex(0xCB914C, 255);
    static readonly Color CRT       = Hex(0xA7C5AA, 255);
    static readonly Color IKINCIL   = Hex(0x9F927F, 255);
    static readonly Color HATA      = Hex(0xE5A090, 255);

    static TMP_FontAsset baslikFont, metinFont;

    // =====================================================================
    // 1) SONUÇ EKRANI + DÖNGÜ KAYDI
    // =====================================================================
    [MenuItem("AfterHours/v3/1 · Sonuç Ekranı + Döngü Kaydı")]
    public static void SonucEkraniKur()
    {
        if (!Hazirlik(out Canvas canvas)) return;

        TimeLoopManager tlm = Object.FindAnyObjectByType<TimeLoopManager>(FindObjectsInactive.Include);
        if (tlm == null) { Uyari("Sahnede TimeLoopManager bulunamadı."); return; }

        RectTransform kok = YenidenOlustur(canvas, "UI_v3_Sonuc");
        if (kok == null) return;

        // ResultScreen kökte (hep açık), görünen her şey Panel'in içinde (kapalı başlar)
        RectTransform panel = Yeni("Panel", kok);
        TamEkran(panel);

        Image scrim = Img("Karartma", panel, 0, 0, 1920, 1080, Hex(0x100D0B, 205), true);
        TamEkran(scrim.rectTransform);
        // Sol taraf metin alanı için ekstra koyu şerit
        Img("SolKoyuluk", panel, 0, 0, 900, 1080, Hex(0x100D0B, 120), false);

        TextMeshProUGUI marka = Yazi("Marka", panel, 72, 52, 400, 32, "AFTER HOURS", baslikFont, 26, KREM);
        marka.characterSpacing = 40f;
        Img("MarkaCizgi", panel, 72, 96, 120, 2, AMBER, false);

        TextMeshProUGUI donguT  = Yazi("DonguEtiketi", panel, 80, 112, 750, 34, "DÖNGÜ 01 / SON KAYIT", metinFont, 23, CRT);
        donguT.characterSpacing = 8f;
        TextMeshProUGUI baslikT = Yazi("Baslik", panel, 76, 150, 900, 120, "YAYIN KESİLDİ", baslikFont, 96, KREM);
        TextMeshProUGUI sebepT  = Yazi("Sebep", panel, 80, 284, 800, 84, "Sebep", metinFont, 26, HATA, true);
        sebepT.alignment = TextAlignmentOptions.TopLeft;
        TextMeshProUGUI hedefT  = Yazi("Hedefler", panel, 80, 384, 760, 64, "[ ] Hedef 1\n[ ] Hedef 2", metinFont, 21, IKINCIL);
        hedefT.alignment = TextAlignmentOptions.TopLeft;

        // Döngü Kaydı: sol çizgi + 4 satır
        Yazi("KayitBaslik", panel, 80, 474, 600, 28, "DÖNGÜ KAYDI", metinFont, 18, IKINCIL).characterSpacing = 10f;
        Img("KayitCizgisi", panel, 80, 516, 2, 212, Hex(0xCB914C, 140), false);
        var satirlar = new List<TextMeshProUGUI>();
        for (int i = 0; i < 4; i++)
        {
            float y = 516 + i * 54;
            TextMeshProUGUI s = Yazi("Kayit_" + (i + 1), panel, 104, y, 760, 46, "00:00   Olay", metinFont, 25, KREM);
            Img("Nokta", s.rectTransform, -28, 19, 8, 8, AMBER, false, true);
            satirlar.Add(s);
        }

        // Butonlar
        Button tekrar = SatirButon("YenidenDene", panel, 80, 842, 650, 64, "[R]  Yeniden dene", 36, true, out TextMeshProUGUI tekrarYazi);
        Button menu   = SatirButon("AnaMenu", panel, 80, 914, 650, 50, "Ana menü", 26, false, out _);

        // Klavye ile yukarı/aşağı gezinme
        Navigation n1 = new Navigation { mode = Navigation.Mode.Explicit, selectOnDown = menu };
        Navigation n2 = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = tekrar };
        tekrar.navigation = n1;
        menu.navigation = n2;

        panel.gameObject.SetActive(false);

        // ---- Script bağlantıları ----
        ResultScreen rs = kok.gameObject.AddComponent<ResultScreen>();
        SerializedObject so = new SerializedObject(rs);
        so.FindProperty("dongu").objectReferenceValue = tlm;
        so.FindProperty("panel").objectReferenceValue = panel.gameObject;
        so.FindProperty("donguText").objectReferenceValue = donguT;
        so.FindProperty("baslikText").objectReferenceValue = baslikT;
        so.FindProperty("sebepText").objectReferenceValue = sebepT;
        so.FindProperty("hedeflerText").objectReferenceValue = hedefT;
        DiziAta(so.FindProperty("kayitSatirlari"), satirlar.ToArray());
        so.FindProperty("tekrarButonu").objectReferenceValue = tekrar;
        so.FindProperty("tekrarYazisi").objectReferenceValue = tekrarYazi;
        so.FindProperty("anaMenuButonu").objectReferenceValue = menu;

        // Eski HUD parçaları sonuç açılınca gizlensin (bulunanlar)
        var gizle = new List<Object>();
        foreach (string ad in new[] { "SureText", "HedefText", "GorevArkaPlan", "BildirimText", "KontrolText", "IpucuText", "SonucPaneli" })
        {
            GameObject g = SahnedeBul(ad);
            if (g != null) gizle.Add(g);
        }
        DiziAta(so.FindProperty("gizlenecekler"), gizle.ToArray());
        so.ApplyModifiedProperties();

        // TimeLoopManager → sonucEkrani
        SerializedObject tso = new SerializedObject(tlm);
        tso.FindProperty("sonucEkrani").objectReferenceValue = rs;
        tso.ApplyModifiedProperties();

        // Döngü Kaydı (LoopLog) TimeLoopManager'ın objesinde
        string logRapor = DonguKaydiKur(tlm.gameObject);

        Bitti(kok, canvas, "Sonuç ekranı kuruldu ve TimeLoopManager'a bağlandı.\n\n" + logRapor +
              "\n\nKaydetmeyi unutma: Ctrl+S");
    }

    // =====================================================================
    // 2) MİNİMAL HUD
    // Mevcut HUD yazılarını (SureText, HedefText, BildirimText, KontrolText, IpucuText) yeniden
    // biçimlendirir ve konumlandırır; scriptlerdeki bağlantılar aynen kalır.
    // Büyük görev kartı (GorevArkaPlan) silinmez, sadece kapatılır.
    // =====================================================================
    [MenuItem("AfterHours/v3/2 · Minimal HUD")]
    public static void HudKur()
    {
        if (!Hazirlik(out Canvas canvas)) return;

        TimeLoopManager tlm = Object.FindAnyObjectByType<TimeLoopManager>(FindObjectsInactive.Include);
        if (tlm == null) { Uyari("Sahnede TimeLoopManager bulunamadı."); return; }

        Material metinMat  = OkunurMateryal(metinFont, "Assets/Fonts/IBMPlexMono-Regular SDF HUD.mat");
        Material baslikMat = OkunurMateryal(baslikFont, "Assets/Fonts/BarlowCondensed-Bold SDF HUD.mat");

        RectTransform kok = YenidenOlustur(canvas, "UI_v3_HUD");
        if (kok == null) return;
        // Sonuç ekranının altında kalsın
        Transform sonuc = canvas.transform.Find("UI_v3_Sonuc");
        if (sonuc != null) kok.SetSiblingIndex(sonuc.GetSiblingIndex());

        // Sol üst: amber işaret + DÖNGÜ başlığı
        Img("DonguIsareti", kok, 42, 30, 4, 38, AMBER, false);
        TextMeshProUGUI baslik = Yazi("DonguBaslik", kok, 66, 26, 520, 44, "DÖNGÜ 01", baslikFont, 34, KREM);
        baslik.fontSharedMaterial = baslikMat;
        baslik.characterSpacing = 4f;

        // Üst orta: sayaç çubuğu (zemin + dolgu)
        Image zemin = Img("SureCubuguZemin", kok, 820, 84, 280, 3, Hex(0xE7D6B5, 45), false);
        RectTransform dolgu = Yeni("SureCubugu", zemin.rectTransform);
        dolgu.anchorMin = Vector2.zero; dolgu.anchorMax = Vector2.one;
        dolgu.pivot = new Vector2(0f, 0.5f);
        dolgu.offsetMin = Vector2.zero; dolgu.offsetMax = Vector2.zero;
        Image di = dolgu.gameObject.AddComponent<Image>();
        di.color = AMBER; di.raycastTarget = false;

        // Mevcut yazıları yeniden biçimlendir
        int bulunan = 0;
        bulunan += Bicimle("HedefText",    66, 76, 620, 320, 23, KREM, TextAlignmentOptions.TopLeft, true, metinMat);
        bulunan += Bicimle("SureText",     810, 16, 300, 66, 50, KREM, TextAlignmentOptions.Center, false, metinMat);
        bulunan += Bicimle("BildirimText", 460, 112, 1000, 200, 26, KREM, TextAlignmentOptions.Top, true, metinMat);
        bulunan += Bicimle("IpucuText",    460, 880, 1000, 110, 26, KREM, TextAlignmentOptions.Bottom, true, metinMat);
        bulunan += Bicimle("KontrolText",  44, 998, 1700, 36, 19, IKINCIL, TextAlignmentOptions.MidlineLeft, false, metinMat);

        GameObject kontrol = SahnedeBul("KontrolText");
        if (kontrol != null)
        {
            TextMeshProUGUI kt = kontrol.GetComponent<TextMeshProUGUI>();
            Undo.RecordObject(kt, "HUD");
            kt.text = "<color=#E7D6B5>WASD</color> Hareket   <color=#E7D6B5>Shift</color> Koş   " +
                      "<color=#E7D6B5>F</color> Al / Bırak / Yerleştir   <color=#E7D6B5>E</color> Konuş / Teslim   " +
                      "<color=#E7D6B5>H</color> İpucu   <color=#E7D6B5>R</color> Geri sar";
        }

        // Büyük görev kartını kapat (silinmez)
        GameObject kart = SahnedeBul("GorevArkaPlan");
        if (kart != null) { Undo.RecordObject(kart, "HUD"); kart.SetActive(false); }

        // TimeLoopManager bağlantıları
        SerializedObject tso = new SerializedObject(tlm);
        tso.FindProperty("donguBaslikText").objectReferenceValue = baslik;
        tso.FindProperty("sureCubugu").objectReferenceValue = dolgu;
        tso.ApplyModifiedProperties();

        // Sonuç ekranı açılınca yeni HUD parçaları da gizlensin
        ResultScreen rs = Object.FindAnyObjectByType<ResultScreen>(FindObjectsInactive.Include);
        if (rs != null)
        {
            SerializedObject rso = new SerializedObject(rs);
            SerializedProperty g = rso.FindProperty("gizlenecekler");
            bool varMi = false;
            for (int i = 0; i < g.arraySize; i++)
                if (g.GetArrayElementAtIndex(i).objectReferenceValue == kok.gameObject) varMi = true;
            if (!varMi)
            {
                g.arraySize++;
                g.GetArrayElementAtIndex(g.arraySize - 1).objectReferenceValue = kok.gameObject;
            }
            rso.ApplyModifiedProperties();
        }

        Bitti(kok, canvas, "Minimal HUD kuruldu. " + bulunan + "/5 mevcut yazı yeniden biçimlendirildi, " +
                           "GorevArkaPlan kapatıldı (silinmedi).\n\nKaydetmeyi unutma: Ctrl+S");
    }

    // Var olan bir TMP yazısını yeni stile ve konuma taşır
    static int Bicimle(string ad, float x, float y, float w, float h, float boyut, Color renk,
                       TextAlignmentOptions hiza, bool sar, Material mat)
    {
        GameObject go = SahnedeBul(ad);
        if (go == null) return 0;
        TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
        if (t == null) return 0;

        RectTransform rt = (RectTransform)go.transform;
        Undo.RecordObject(rt, "HUD");
        Undo.RecordObject(t, "HUD");
        SolUst(rt, x, y, w, h);
        t.font = metinFont;
        t.fontSharedMaterial = mat;
        t.fontSize = boyut;
        t.enableAutoSizing = false;
        t.fontStyle = FontStyles.Normal;
        t.color = renk;
        t.alignment = hiza;
        t.textWrappingMode = sar ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        t.lineSpacing = 8f;
        t.raycastTarget = false;
        return 1;
    }

    // Font materyalinin, sahnenin üstünde okunabilsin diye yumuşak koyu gölgeli (underlay) kopyası
    static Material OkunurMateryal(TMP_FontAsset font, string yol)
    {
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        bool yeni = m == null;
        if (yeni) m = new Material(font.material);
        m.name = System.IO.Path.GetFileNameWithoutExtension(yol);
        m.EnableKeyword(ShaderUtilities.Keyword_Underlay);
        m.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0.063f, 0.051f, 0.043f, 0.85f));
        m.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0.25f);
        m.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.25f);
        m.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0.0f);
        m.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.35f);
        if (yeni) AssetDatabase.CreateAsset(m, yol); else EditorUtility.SetDirty(m);
        AssetDatabase.SaveAssets();
        return m;
    }

    // =====================================================================
    // 3) ANA MENÜ (00_MainMenu sahnesinde çalıştır)
    // =====================================================================
    [MenuItem("AfterHours/v3/3 · Ana Menü (00_MainMenu sahnesinde)")]
    public static void AnaMenuKur()
    {
        Scene sahne = SceneManager.GetActiveScene();
        if (sahne.name != "00_MainMenu")
        {
            Uyari("Önce 00_MainMenu sahnesini aç. (Şu an açık: " + sahne.name + ")");
            return;
        }

        baslikFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/BarlowCondensed-Bold SDF.asset");
        metinFont  = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/IBMPlexMono-Regular SDF.asset");
        if (baslikFont == null || metinFont == null) { Uyari("Font assetleri bulunamadı."); return; }
        Material metinMat  = OkunurMateryal(metinFont, "Assets/Fonts/IBMPlexMono-Regular SDF HUD.mat");
        Material baslikMat = OkunurMateryal(baslikFont, "Assets/Fonts/BarlowCondensed-Bold SDF HUD.mat");

        Sprite arkaplan = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ArtUI/01_MainMenu_Background.png");
        if (arkaplan == null)
        {
            Uyari("Assets/ArtUI/01_MainMenu_Background.png Sprite olarak bulunamadı.\nTexture Type: Sprite (2D and UI), Sprite Mode: Single olmalı.");
            return;
        }

        // Eski menü varsa sil
        GameObject eski = GameObject.Find("MenuCanvas");
        if (eski != null)
        {
            if (!Dlg("AfterHours v3", "MenuCanvas zaten var. Silip yeniden kurulsun mu?", "Evet", "Vazgeç")) return;
            Undo.DestroyObjectImmediate(eski);
        }

        // Kamera: düz koyu zemin
        Camera kam = Camera.main;
        if (kam != null)
        {
            Undo.RecordObject(kam, "Menü");
            kam.clearFlags = CameraClearFlags.SolidColor;
            kam.backgroundColor = ZEMIN;
        }

        // EventSystem (yeni Input System modülüyle)
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            Undo.RegisterCreatedObjectUndo(es, "EventSystem");
        }

        // Canvas
        GameObject cgo = new GameObject("MenuCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        cgo.layer = LayerMask.NameToLayer("UI");
        Canvas canvas = cgo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler sc = cgo.GetComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920, 1080);
        sc.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        sc.matchWidthOrHeight = 0.5f;
        RectTransform kok = (RectTransform)cgo.transform;

        // Arka plan (görselin oranı 16:9'a çok yakın; tam ekrana yayılır)
        Image bg = Img("Arkaplan", kok, 0, 0, 1920, 1080, Color.white, false);
        TamEkran(bg.rectTransform);
        bg.sprite = arkaplan;
        bg.preserveAspect = false;

        // Metin alanı için solda hafif koyuluk
        Img("SolKoyuluk", kok, 0, 0, 820, 1080, Hex(0x100D0B, 70), false);

        TextMeshProUGUI tarih = Yazi("Tarih", kok, 92, 176, 510, 35, "13.12.2004", metinFont, 26, CRT);
        tarih.fontSharedMaterial = metinMat;
        tarih.characterSpacing = 12f;
        TextMeshProUGUI baslik = Yazi("Baslik", kok, 86, 239, 700, 132, "AFTER HOURS", baslikFont, 110, KREM);
        baslik.fontSharedMaterial = baslikMat;
        Img("BaslikCizgisi", kok, 92, 378, 550, 3, AMBER, false);

        // Seçim çizgisi (MainMenu scripti seçili satıra kaydırır)
        Image cizgi = Img("SecimCizgisi", kok, 92, 478, 5, 54, AMBER, false);

        Button basla = MenuButonu("Basla", kok, 125, 478, "Hikâyeye başla", metinMat);
        Button cikis = MenuButonu("Cikis", kok, 125, 552, "Çıkış", metinMat);
        basla.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnDown = cikis, selectOnUp = cikis };
        cikis.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = basla, selectOnDown = basla };

        TextMeshProUGUI kontrol = Yazi("Kontroller", kok, 92, 982, 700, 32,
            "<color=#E7D6B5>[Enter]</color> Seç    <color=#E7D6B5>[↑ ↓]</color> Gez", metinFont, 20, IKINCIL);
        kontrol.fontSharedMaterial = metinMat;

        // Karartma perdesi (en üstte)
        Image perde = Img("Karartma", kok, 0, 0, 1920, 1080, ZEMIN, false);
        TamEkran(perde.rectTransform);
        CanvasGroup cg = perde.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.blocksRaycasts = false;
        cg.interactable = false;

        // Script
        MainMenu mm = cgo.AddComponent<MainMenu>();
        SerializedObject so = new SerializedObject(mm);
        so.FindProperty("baslaButonu").objectReferenceValue = basla;
        so.FindProperty("cikisButonu").objectReferenceValue = cikis;
        so.FindProperty("secimCizgisi").objectReferenceValue = cizgi.rectTransform;
        so.FindProperty("karartma").objectReferenceValue = cg;
        so.ApplyModifiedProperties();

        Undo.RegisterCreatedObjectUndo(cgo, "Ana Menü");

        // Build listesi: 00_MainMenu en başta
        string rapor = BuildListesiniAyarla(sahne.path);

        EditorSceneManager.MarkSceneDirty(sahne);
        Selection.activeGameObject = cgo;
        Dlg("AfterHours v3", "Ana menü kuruldu.\n" + rapor + "\n\nKaydetmeyi unutma: Ctrl+S", "Tamam");
    }

    static Button MenuButonu(string ad, Transform parent, float x, float y, string metin, Material mat)
    {
        RectTransform rt = Yeni(ad, parent);
        SolUst(rt, x, y, 510, 56);
        Image zemin = rt.gameObject.AddComponent<Image>();
        zemin.color = new Color(0, 0, 0, 0); // Görünmez ama tıklanabilir

        RectTransform yr = Yeni("Yazi", rt);
        TamEkran(yr);
        TextMeshProUGUI t = yr.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = metinFont;
        t.fontSharedMaterial = mat;
        t.text = metin;
        t.fontSize = 36;
        t.color = KREM;
        t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.alignment = TextAlignmentOptions.MidlineLeft;

        Button b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = t;
        ColorBlock cb = b.colors;
        cb.normalColor      = new Color(0.69f, 0.68f, 0.70f); // ≈ #9F927F
        cb.highlightedColor = Color.white;                     // krem
        cb.selectedColor    = Color.white;
        cb.pressedColor     = new Color(0.88f, 0.68f, 0.42f); // ≈ amber
        cb.colorMultiplier  = 1f;
        cb.fadeDuration     = 0.08f;
        b.colors = cb;

        rt.gameObject.AddComponent<HoverSelect>();
        return b;
    }

    static string BuildListesiniAyarla(string menuYolu)
    {
        var liste = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        liste.RemoveAll(s => s.path == menuYolu);
        liste.Insert(0, new EditorBuildSettingsScene(menuYolu, true));
        if (!liste.Exists(s => s.path == "Assets/Scenes/Level_SonYayin.unity"))
            liste.Add(new EditorBuildSettingsScene("Assets/Scenes/Level_SonYayin.unity", true));
        EditorBuildSettings.scenes = liste.ToArray();

        string r = "Build listesi:";
        for (int i = 0; i < liste.Count; i++) r += "\n  " + i + ": " + System.IO.Path.GetFileNameWithoutExtension(liste[i].path);
        return r;
    }

    // LoopLog'u ekler ve kurallarını sahnedeki isimlerle doldurur
    static string DonguKaydiKur(GameObject hedef)
    {
        LoopLog log = hedef.GetComponent<LoopLog>();
        if (log == null) log = Undo.AddComponent<LoopLog>(hedef);

        NPCRoutine kurye = Rutin("NPC_Kurye"), djR = Rutin("NPC_DJ"), tek = Rutin("NPC_Teknisyen");
        Transform sahne = SahnedeBul("WP_Sahne")?.transform;
        Transform ses = SahnedeBul("WP_SesSistemi")?.transform;

        SerializedObject so = new SerializedObject(log);
        SerializedProperty v = so.FindProperty("varislar");
        v.arraySize = 0;
        int eksik = 0;
        void Kural(NPCRoutine npc, Transform yer, string metin)
        {
            if (npc == null || yer == null) { eksik++; return; }
            v.arraySize++;
            SerializedProperty e = v.GetArrayElementAtIndex(v.arraySize - 1);
            e.FindPropertyRelative("npc").objectReferenceValue = npc;
            e.FindPropertyRelative("yer").objectReferenceValue = yer;
            e.FindPropertyRelative("metin").stringValue = metin;
        }
        Kural(kurye, sahne, "Kurye sahneye ulaştı.");
        Kural(djR, sahne, "DJ sahneye çıktı.");
        Kural(tek, ses, "Teknisyen ses sistemine ulaştı.");

        SerializedProperty ad = so.FindProperty("esyaAdlari");
        ad.arraySize = 3;
        string[,] adlar = { { "DogruCD", "Gece Yarısı Seti · 13.12" }, { "YanlisCD", "Gece Yarısı Seti · 12.12" }, { "Ekipman", "Ses kablosu" } };
        for (int i = 0; i < 3; i++)
        {
            ad.GetArrayElementAtIndex(i).FindPropertyRelative("kodAdi").stringValue = adlar[i, 0];
            ad.GetArrayElementAtIndex(i).FindPropertyRelative("gorunenAd").stringValue = adlar[i, 1];
        }
        so.ApplyModifiedProperties();

        return eksik == 0
            ? "Döngü Kaydı (LoopLog) " + hedef.name + " objesine eklendi, 3 varış kuralı dolduruldu."
            : "Döngü Kaydı eklendi ama " + eksik + " kural için NPC/waypoint bulunamadı. Inspector'dan kontrol et.";
    }

    // =====================================================================
    // Ortak yardımcılar
    // =====================================================================

    static bool Hazirlik(out Canvas canvas)
    {
        canvas = null;
        baslikFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/BarlowCondensed-Bold SDF.asset");
        metinFont  = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/IBMPlexMono-Regular SDF.asset");
        if (baslikFont == null || metinFont == null)
        {
            Uyari("Font assetleri bulunamadı:\nAssets/Fonts/BarlowCondensed-Bold SDF.asset\nAssets/Fonts/IBMPlexMono-Regular SDF.asset");
            return false;
        }

        foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
        {
            if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay) { canvas = c; break; }
        }
        if (canvas == null) { Uyari("Sahnede Screen Space - Overlay bir Canvas bulunamadı."); return false; }
        return true;
    }

    static RectTransform YenidenOlustur(Canvas canvas, string ad)
    {
        Transform eski = canvas.transform.Find(ad);
        if (eski != null)
        {
            if (!Dlg("AfterHours v3", ad + " zaten var. Silip yeniden kurulsun mu?", "Evet", "Vazgeç"))
                return null;
            Undo.DestroyObjectImmediate(eski.gameObject);
        }
        RectTransform kok = Yeni(ad, canvas.transform);
        TamEkran(kok);
        kok.SetAsLastSibling();
        return kok;
    }

    static void Bitti(RectTransform kok, Canvas canvas, string mesaj)
    {
        Undo.RegisterCreatedObjectUndo(kok.gameObject, kok.name);
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Selection.activeGameObject = kok.gameObject;
        Dlg("AfterHours v3", mesaj, "Tamam");
    }

    static void Uyari(string m) => Dlg("AfterHours v3", m, "Tamam");

    static bool Dlg(string t, string m, string ok, string iptal = null)
    {
        if (ClaudeKopru.Otomatik) { ClaudeKopru.Yaz(m.Replace("\n", " | ")); return true; }
        return iptal == null ? EditorUtility.DisplayDialog(t, m, ok) : EditorUtility.DisplayDialog(t, m, ok, iptal);
    }

    public static void MateryalleriYenile()
    {
        baslikFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/BarlowCondensed-Bold SDF.asset");
        metinFont  = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/IBMPlexMono-Regular SDF.asset");
        OkunurMateryal(metinFont, "Assets/Fonts/IBMPlexMono-Regular SDF HUD.mat");
        OkunurMateryal(baslikFont, "Assets/Fonts/BarlowCondensed-Bold SDF HUD.mat");
    }

    static Color Hex(int rgb, int a) =>
        new Color32((byte)((rgb >> 16) & 255), (byte)((rgb >> 8) & 255), (byte)(rgb & 255), (byte)a);

    static RectTransform Yeni(string ad, Transform parent)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static void TamEkran(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }

    // Sol üst köşeye göre yerleştir (parent tam ekran olmalı). yerel=true ise parent'ın sol üstüne göre.
    static void SolUst(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
    }

    static Image Img(string ad, Transform parent, float x, float y, float w, float h, Color renk, bool raycast, bool yerel = false)
    {
        RectTransform rt = Yeni(ad, parent);
        SolUst(rt, x, y, w, h);
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = renk;
        img.raycastTarget = raycast;
        return img;
    }

    static TextMeshProUGUI Yazi(string ad, Transform parent, float x, float y, float w, float h,
                                string metin, TMP_FontAsset font, float boyut, Color renk, bool sar = false)
    {
        RectTransform rt = Yeni(ad, parent);
        SolUst(rt, x, y, w, h);
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font;
        t.text = metin;
        t.fontSize = boyut;
        t.enableAutoSizing = false;
        t.color = renk;
        t.raycastTarget = false;
        t.textWrappingMode = sar ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        t.overflowMode = TextOverflowModes.Overflow;
        t.alignment = TextAlignmentOptions.MidlineLeft;
        return t;
    }

    // Metin satırı şeklinde buton: saydam zemin, seçilince solda amber çizgi, yazı rengi tonlanır
    static Button SatirButon(string ad, Transform parent, float x, float y, float w, float h, string metin, float boyut,
                             bool birincil, out TextMeshProUGUI yazi)
    {
        RectTransform rt = Yeni(ad, parent);
        SolUst(rt, x, y, w, h);
        Image zemin = rt.gameObject.AddComponent<Image>();
        zemin.color = new Color(0, 0, 0, 0); // Tıklanabilir ama görünmez

        // Seçim çizgisi (amber) — birincil butonda hep görünür
        RectTransform cizgi = Yeni("SecimCizgisi", rt);
        SolUst(cizgi, -18, 6, 5, h - 12);
        Image ci = cizgi.gameObject.AddComponent<Image>();
        ci.color = AMBER;
        ci.raycastTarget = false;
        cizgi.gameObject.SetActive(birincil);

        RectTransform yr = Yeni("Yazi", rt);
        TamEkran(yr);
        yazi = yr.gameObject.AddComponent<TextMeshProUGUI>();
        yazi.font = metinFont;
        yazi.text = metin;
        yazi.fontSize = boyut;
        yazi.color = KREM;
        yazi.raycastTarget = false;
        yazi.textWrappingMode = TextWrappingModes.NoWrap;
        yazi.alignment = TextAlignmentOptions.MidlineLeft;

        Button b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = yazi; // Renk tonu yazıya uygulanır
        ColorBlock cb = b.colors;
        cb.normalColor      = birincil ? new Color(0.92f, 0.92f, 0.92f) : new Color(0.68f, 0.68f, 0.68f);
        cb.highlightedColor = Color.white;
        cb.selectedColor    = Color.white;
        cb.pressedColor     = new Color(1f, 0.75f, 0.45f);
        cb.colorMultiplier  = 1f;
        cb.fadeDuration     = 0.08f;
        b.colors = cb;
        return b;
    }

    static void DiziAta(SerializedProperty p, Object[] elemanlar)
    {
        p.arraySize = elemanlar.Length;
        for (int i = 0; i < elemanlar.Length; i++)
            p.GetArrayElementAtIndex(i).objectReferenceValue = elemanlar[i];
    }

    static GameObject SahnedeBul(string ad)
    {
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))
        {
            if (t.name.Trim() == ad && t.gameObject.scene.IsValid()) return t.gameObject;
        }
        return null;
    }

    static NPCRoutine Rutin(string ad)
    {
        GameObject g = SahnedeBul(ad);
        return g != null ? g.GetComponent<NPCRoutine>() : null;
    }
}
