using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Editör aracı: Sinematik konuşma arayüzü (portre + altyazı bandı + DJ tam ekran görseli).
// Mevcut DialogueUI'yi yeni elemanlara bağlar; eski KonusmaPaneli silinmez, kapatılır.
public static class AfterHoursKonusma
{
    static readonly Color KREM = new Color32(0xE7, 0xD6, 0xB5, 255);
    static readonly Color AMBER = new Color32(0xCB, 0x91, 0x4C, 255);
    static readonly Color IKINCIL = new Color32(0x9F, 0x92, 0x7F, 255);
    static readonly Color ZEMIN = new Color32(0x10, 0x0D, 0x0B, 255);

    [MenuItem("AfterHours/v3/7 · Sinematik konuşma")]
    public static void Kur()
    {
        // Portre ve sinematik görselleri sprite olarak içe aktar
        var portreYollari = new Dictionary<string, string>
        {
            { "DJ", "Assets/Art/Karakter/PORTRE_DJ.png" },
            { "Usta", "Assets/Art/Karakter/PORTRE_Usta.png" },
            { "Kurye", "Assets/Art/Karakter/PORTRE_Kurye.png" },
            { "Sen", "Assets/Art/Karakter/PORTRE_Oyuncu.png" },
        };
        foreach (string yol in portreYollari.Values) SpriteAyarla(yol, 1024);
        Sprite djSinematik = SpriteAyarla("Assets/ArtUI/02_DJ_Dialogue_Background.png", 2048);

        TMP_FontAsset baslik = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/BarlowCondensed-Bold SDF.asset");
        TMP_FontAsset metin = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/IBMPlexMono-Regular SDF.asset");
        Material metinMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Fonts/IBMPlexMono-Regular SDF HUD.mat");
        Material baslikMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Fonts/BarlowCondensed-Bold SDF HUD.mat");

        DialogueUI ui = Object.FindAnyObjectByType<DialogueUI>(FindObjectsInactive.Include);
        if (ui == null) { ClaudeKopru.Yaz("DialogueUI bulunamadı"); return; }

        Canvas canvas = null;
        foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay) { canvas = c; break; }

        Transform eski = canvas.transform.Find("UI_v3_Konusma");
        if (eski != null) Undo.DestroyObjectImmediate(eski.gameObject);

        RectTransform kok = Yeni("UI_v3_Konusma", canvas.transform);
        Tam(kok);
        // HUD'un üstünde, sonuç ekranının altında
        Transform sonuc = canvas.transform.Find("UI_v3_Sonuc");
        if (sonuc != null) kok.SetSiblingIndex(sonuc.GetSiblingIndex());

        RectTransform panel = Yeni("Panel", kok);
        Tam(panel);

        // 1) Sinematik tam ekran görsel (DJ)
        Image sin = Yeni("Sinematik", panel).gameObject.AddComponent<Image>();
        Tam(sin.rectTransform);
        sin.sprite = djSinematik;
        sin.raycastTarget = false;
        sin.gameObject.SetActive(false);

        // 2) Alttan yükselen koyu geçiş
        RawImage gecis = Yeni("Gecis", panel).gameObject.AddComponent<RawImage>();
        SolUst(gecis.rectTransform, 0, 600, 1920, 480);
        gecis.texture = Gradyan();
        gecis.raycastTarget = false;

        // 3) Portre (bandın üstüne oturur, alt kısmı bandın arkasında kalır)
        Image portre = Yeni("Portre", panel).gameObject.AddComponent<Image>();
        SolUst(portre.rectTransform, 40, 560, 400, 400);
        portre.preserveAspect = true;
        portre.raycastTarget = false;

        // 4) Alt bant
        Image bant = Yeni("Bant", panel).gameObject.AddComponent<Image>();
        SolUst(bant.rectTransform, 0, 820, 1920, 260);
        bant.color = new Color(ZEMIN.r, ZEMIN.g, ZEMIN.b, 210f / 255f);
        bant.raycastTarget = false;

        // 5) Metin grubu (x konumu portreye göre kod tarafından kaydırılır)
        RectTransform grup = Yeni("MetinAlani", panel);
        SolUst(grup, 470, 836, 1380, 210);
        TextMeshProUGUI isim = Yazi("Isim", grup, 0, 0, 600, 44, "DJ", baslik, 34, AMBER, baslikMat);
        isim.characterSpacing = 4f;
        Image cizgi = Yeni("Cizgi", grup).gameObject.AddComponent<Image>();
        SolUst(cizgi.rectTransform, 0, 52, 1380, 2);
        cizgi.color = new Color(AMBER.r, AMBER.g, AMBER.b, 0.8f);
        cizgi.raycastTarget = false;
        TextMeshProUGUI satir = Yazi("Satir", grup, 0, 68, 1240, 130, "…", metin, 28, KREM, metinMat);
        satir.textWrappingMode = TextWrappingModes.Normal;
        satir.alignment = TextAlignmentOptions.TopLeft;
        satir.lineSpacing = 10f;

        TextMeshProUGUI devam = Yazi("Devam", panel, 1580, 1004, 280, 36,
            "<color=#CB914C>[E]</color> Devam et", metin, 22, IKINCIL, metinMat);
        devam.alignment = TextAlignmentOptions.MidlineRight;

        // DialogueUI bağlantıları
        SerializedObject so = new SerializedObject(ui);
        so.FindProperty("panel").objectReferenceValue = panel.gameObject;
        so.FindProperty("isimText").objectReferenceValue = isim;
        so.FindProperty("satirText").objectReferenceValue = satir;
        so.FindProperty("portreImage").objectReferenceValue = portre;
        so.FindProperty("sinematikImage").objectReferenceValue = sin;
        so.FindProperty("metinAlani").objectReferenceValue = grup;
        SerializedProperty pl = so.FindProperty("portreler");
        pl.arraySize = portreYollari.Count;
        int i = 0;
        foreach (var kv in portreYollari)
        {
            pl.GetArrayElementAtIndex(i).FindPropertyRelative("konusan").stringValue = kv.Key;
            pl.GetArrayElementAtIndex(i).FindPropertyRelative("gorsel").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(kv.Value);
            i++;
        }
        so.ApplyModifiedProperties();

        // DJ'in ilk konuşması sinematik görselle
        GameObject dj = AfterHoursIcerik.Bul("NPC_DJ");
        if (dj != null && dj.GetComponent<NPCDialogue>() != null)
        {
            SerializedObject dso = new SerializedObject(dj.GetComponent<NPCDialogue>());
            dso.FindProperty("sinematikGorsel").objectReferenceValue = djSinematik;
            dso.ApplyModifiedProperties();
        }

        // Eski konuşma paneli kapansın (silinmez)
        GameObject eskiPanel = AfterHoursIcerik.Bul("KonusmaPaneli");
        if (eskiPanel != null) eskiPanel.SetActive(false);

        panel.gameObject.SetActive(false);
        Undo.RegisterCreatedObjectUndo(kok.gameObject, "Konuşma");
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        ClaudeKopru.Yaz("Sinematik konuşma kuruldu");
    }

    public static Sprite SpriteAyarla(string yol, int maks)
    {
        TextureImporter ti = AssetImporter.GetAtPath(yol) as TextureImporter;
        if (ti == null) { ClaudeKopru.Yaz("Görsel yok: " + yol); return null; }
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.maxTextureSize = maks;
        ti.textureCompression = TextureImporterCompression.CompressedHQ;
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
    }

    static Texture2D Gradyan()
    {
        const string yol = "Assets/Art/Karakter/Malzeme/Gradyan_Alt.asset";
        Texture2D t = AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        if (t != null) return t;
        t = new Texture2D(4, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < 128; y++)
        {
            float a = Mathf.SmoothStep(0f, 0.85f, 1f - y / 127f); // altta koyu, üstte saydam
            for (int x = 0; x < 4; x++) t.SetPixel(x, y, new Color(ZEMIN.r, ZEMIN.g, ZEMIN.b, a));
        }
        t.Apply();
        AssetDatabase.CreateAsset(t, yol);
        return t;
    }

    static RectTransform Yeni(string ad, Transform parent)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static void Tam(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }

    static void SolUst(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
    }

    static TextMeshProUGUI Yazi(string ad, Transform parent, float x, float y, float w, float h, string m,
                                TMP_FontAsset font, float boyut, Color renk, Material mat)
    {
        RectTransform rt = Yeni(ad, parent);
        SolUst(rt, x, y, w, h);
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font;
        if (mat != null) t.fontSharedMaterial = mat;
        t.text = m;
        t.fontSize = boyut;
        t.color = renk;
        t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.alignment = TextAlignmentOptions.MidlineLeft;
        return t;
    }
}
