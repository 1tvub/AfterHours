using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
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
            if (!EditorUtility.DisplayDialog("AfterHours v3", ad + " zaten var. Silip yeniden kurulsun mu?", "Evet", "Vazgeç"))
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
        EditorUtility.DisplayDialog("AfterHours v3", mesaj, "Tamam");
    }

    static void Uyari(string m) => EditorUtility.DisplayDialog("AfterHours v3", m, "Tamam");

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
