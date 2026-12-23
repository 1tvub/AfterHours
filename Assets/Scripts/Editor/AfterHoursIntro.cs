using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Editör aracı: 01_Intro_2026 sahnesini kurar, sesleri menüye ve Bölüm 1'e ekler.
public static class AfterHoursIntro
{
    const string SahneYolu = "Assets/Scenes/01_Intro_2026.unity";
    static readonly Color KREM = new Color32(0xE7, 0xD6, 0xB5, 255);
    static readonly Color IKINCIL = new Color32(0x9F, 0x92, 0x7F, 255);

    [MenuItem("AfterHours/v3/8 · Açılış sinematiği")]
    public static void IntroKur()
    {
        Sprite s1 = AfterHoursKonusma.SpriteAyarla("Assets/Art/Intro/INTRO_01_Tezgah.png", 2048);
        Sprite s2 = AfterHoursKonusma.SpriteAyarla("Assets/Art/Intro/INTRO_02_Kaset.png", 2048);
        Sprite s3 = AfterHoursKonusma.SpriteAyarla("Assets/Art/Intro/INTRO_03_Kasetcalar.png", 2048);
        var glitch = new List<Sprite>();
        for (int i = 0; i < 12; i++)
            glitch.Add(AfterHoursKonusma.SpriteAyarla("Assets/Art/Intro/GLITCH_" + i.ToString("00") + ".png", 1024));

        TMP_FontAsset baslik = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/BarlowCondensed-Bold SDF.asset");
        TMP_FontAsset metin = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/IBMPlexMono-Regular SDF.asset");
        Material metinMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Fonts/IBMPlexMono-Regular SDF HUD.mat");

        Scene sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject kamGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        kamGo.tag = "MainCamera";
        Camera kam = kamGo.GetComponent<Camera>();
        kam.clearFlags = CameraClearFlags.SolidColor;
        kam.backgroundColor = Color.black;

        GameObject cgo = new GameObject("IntroCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        cgo.layer = LayerMask.NameToLayer("UI");
        cgo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler sc = cgo.GetComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920, 1080);
        sc.matchWidthOrHeight = 0.5f;
        Transform kok = cgo.transform;

        Image goruntu = Yeni("Goruntu", kok).gameObject.AddComponent<Image>();
        Tam(goruntu.rectTransform);
        goruntu.sprite = s1;
        goruntu.raycastTarget = false;

        RawImage vinyet = Yeni("Vinyet", kok).gameObject.AddComponent<RawImage>();
        Tam(vinyet.rectTransform);
        vinyet.texture = Vinyet();
        vinyet.raycastTarget = false;

        // Altyazı için alt koyuluk
        RawImage alt = Yeni("AltKoyuluk", kok).gameObject.AddComponent<RawImage>();
        SolUst(alt.rectTransform, 0, 760, 1920, 320);
        alt.texture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Karakter/Malzeme/Gradyan_Alt.asset");
        alt.raycastTarget = false;

        Image perde = Yeni("Karartma", kok).gameObject.AddComponent<Image>();
        Tam(perde.rectTransform);
        perde.color = Color.black;
        perde.raycastTarget = false;
        CanvasGroup cg = perde.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 1f;

        TextMeshProUGUI altyazi = Yazi("Altyazi", kok, 90, 930, 1400, 90, metin, metinMat, 28, KREM, TextAlignmentOptions.TopLeft);
        altyazi.textWrappingMode = TextWrappingModes.Normal;
        TextMeshProUGUI ipucu = Yazi("Ipucu", kok, 1440, 990, 400, 40, metin, metinMat, 24, KREM, TextAlignmentOptions.MidlineRight);
        TextMeshProUGUI tarih = Yazi("Tarih", kok, 0, 470, 1920, 90, baslik, null, 84, KREM, TextAlignmentOptions.Center);
        tarih.characterSpacing = 10f;
        TextMeshProUGUI tarihAlt = Yazi("TarihAlt", kok, 0, 570, 1920, 50, metin, null, 26, IKINCIL, TextAlignmentOptions.Center);
        TextMeshProUGUI gec = Yazi("Gec", kok, 1640, 30, 250, 30, metin, null, 18, IKINCIL, TextAlignmentOptions.MidlineRight);
        gec.text = "[Esc] Geç";

        // Ses
        GameObject sesGo = new GameObject("Sesler");
        AudioSource ortam = sesGo.AddComponent<AudioSource>();
        ortam.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/oda_tonu.wav");
        ortam.loop = true; ortam.playOnAwake = true; ortam.volume = 0.35f;
        AudioSource efekt = sesGo.AddComponent<AudioSource>();
        efekt.playOnAwake = false;

        IntroSinematik intro = cgo.AddComponent<IntroSinematik>();
        SerializedObject so = new SerializedObject(intro);
        so.FindProperty("goruntu").objectReferenceValue = goruntu;
        so.FindProperty("karartma").objectReferenceValue = cg;
        so.FindProperty("altyaziText").objectReferenceValue = altyazi;
        so.FindProperty("ipucuText").objectReferenceValue = ipucu;
        so.FindProperty("tarihText").objectReferenceValue = tarih;
        so.FindProperty("tarihAltText").objectReferenceValue = tarihAlt;
        so.FindProperty("ortam").objectReferenceValue = ortam;
        so.FindProperty("efekt").objectReferenceValue = efekt;
        so.FindProperty("tik").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/tik.wav");
        so.FindProperty("cizirti").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/cizirti.wav");
        so.FindProperty("statik").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/statik.wav");

        SerializedProperty ad = so.FindProperty("adimlar");
        ad.arraySize = 3;
        Adim(ad.GetArrayElementAtIndex(0), s1, new Vector2(0.505f, 0.22f),
             "2026. Pasaj yarın yıkılıyor.\nUsta'nın tezgâhı yirmi iki yıldır aynı yerde bekliyor.", "Kaseti al");
        Adim(ad.GetArrayElementAtIndex(1), s2, new Vector2(0.51f, 0.43f),
             "13.12.2004 — Son Yayın.\nPasajın son gecesi. O gece müzik kesilmişti.", "Oynatıcıya tak");
        Adim(ad.GetArrayElementAtIndex(2), s3, new Vector2(0.74f, 0.34f),
             "Hiç dinlemeye cesaret edemediğim kayıt.", "Play");
        SerializedProperty gk = so.FindProperty("bozulmaKareleri");
        gk.arraySize = glitch.Count;
        for (int i = 0; i < glitch.Count; i++) gk.GetArrayElementAtIndex(i).objectReferenceValue = glitch[i];
        so.ApplyModifiedProperties();

        EditorSceneManager.SaveScene(sahne, SahneYolu);

        // Build listesi: 0 menü, 1 intro, sonra bölüm
        var liste = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        liste.RemoveAll(x => x.path == SahneYolu);
        int menu = liste.FindIndex(x => x.path.EndsWith("00_MainMenu.unity"));
        liste.Insert(menu + 1, new EditorBuildSettingsScene(SahneYolu, true));
        EditorBuildSettings.scenes = liste.ToArray();

        string r = "";
        foreach (var x in liste) r += System.IO.Path.GetFileNameWithoutExtension(x.path) + " ";
        ClaudeKopru.Yaz("Intro sahnesi kuruldu. Build: " + r);
    }

    // Menü müziği (00_MainMenu açıkken)
    public static void MenuSesi()
    {
        MuzikEkle("MenuMuzik", "Assets/Audio/menu_muzik.wav", 0.45f);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        ClaudeKopru.Yaz("Menü müziği eklendi");
    }

    // Bölüm 1 ortam sesleri (Level_SonYayin açıkken)
    public static void BolumSesi()
    {
        MuzikEkle("PasajAmbiyans", "Assets/Audio/pasaj_ambiyans.wav", 0.32f);
        MuzikEkle("OdaTonu", "Assets/Audio/oda_tonu.wav", 0.25f);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        ClaudeKopru.Yaz("Bölüm sesleri eklendi");
    }

    static void MuzikEkle(string ad, string yol, float ses)
    {
        GameObject g = Bul(ad);
        if (g != null) Object.DestroyImmediate(g);
        g = new GameObject(ad);
        AudioSource a = g.AddComponent<AudioSource>();
        a.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(yol);
        a.loop = true; a.playOnAwake = true; a.volume = ses; a.spatialBlend = 0f;
    }

    static GameObject Bul(string ad)
    {
        foreach (GameObject g in SceneManager.GetActiveScene().GetRootGameObjects())
            if (g.name == ad) return g;
        return null;
    }

    static void Adim(SerializedProperty p, Sprite s, Vector2 odak, string altyazi, string ipucu)
    {
        p.FindPropertyRelative("gorsel").objectReferenceValue = s;
        p.FindPropertyRelative("odak").vector2Value = odak;
        p.FindPropertyRelative("altyazi").stringValue = altyazi;
        p.FindPropertyRelative("ipucu").stringValue = ipucu;
    }

    static Texture2D Vinyet()
    {
        const string yol = "Assets/Art/Intro/Vinyet.asset";
        Texture2D t = AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        if (t != null) return t;
        const int N = 256;
        t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < N; y++)
        for (int x = 0; x < N; x++)
        {
            float dx = (x - N / 2f) / (N / 2f), dy = (y - N / 2f) / (N / 2f);
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            t.SetPixel(x, y, new Color(0, 0, 0, Mathf.SmoothStep(0f, 0.75f, (d - 0.55f) / 0.7f)));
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

    static TextMeshProUGUI Yazi(string ad, Transform parent, float x, float y, float w, float h, TMP_FontAsset font,
                                Material mat, float boyut, Color renk, TextAlignmentOptions hiza)
    {
        RectTransform rt = Yeni(ad, parent);
        SolUst(rt, x, y, w, h);
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font;
        if (mat != null) t.fontSharedMaterial = mat;
        t.fontSize = boyut;
        t.color = renk;
        t.text = "";
        t.alignment = hiza;
        t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        return t;
    }
}
