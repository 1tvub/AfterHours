using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Görsel paket: kenar yumuşatma, sinematik renk, ışık huzmeleri, toz, donanımlı sahne, plakçı tezgâhı, sade isimler.
public static class AfterHoursGorsel
{
    const string Klasor = "Assets/Art/Karakter/Malzeme";

    public static void TumSahneler()
    {
        Kalite();
        foreach (string ad in new[] { "Level_SonYayin", "Level_Sabotaj", "Level_Kostebek" })
        {
            EditorSceneManager.OpenScene("Assets/Scenes/" + ad + ".unity");
            Kur();
            EditorSceneManager.SaveOpenScenes();
        }
        AssetDatabase.SaveAssets();
        ClaudeKopru.Yaz("Görsel paket tamam");
    }

    static void Kalite()
    {
        foreach (string yol in new[] { "Assets/Settings/PC_RPAsset.asset" })
        {
            UniversalRenderPipelineAsset a = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(yol);
            if (a == null) continue;
            a.msaaSampleCount = 4;
            a.shadowDistance = 45f;
            SerializedObject so = new SerializedObject(a);
            SerializedProperty l = so.FindProperty("m_AdditionalLightsPerObjectLimit");
            if (l != null) l.intValue = 8;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(a);
        }
    }

    public static void Kur()
    {
        GameObject eski = GameObject.Find("GorselPaket");
        if (eski != null) Object.DestroyImmediate(eski);
        Transform kok = new GameObject("GorselPaket").transform;
        Renkler();
        Isimler();
        HudZemin();
        InteractionPrompt ip = Object.FindAnyObjectByType<InteractionPrompt>(FindObjectsInactive.Include);
        if (ip != null)
        {
            // Etkileşim yazısı tuş panelinin üstünde dursun, çakışmasın
            TextMeshProUGUI yz = new SerializedObject(ip).FindProperty("ipucuText").objectReferenceValue as TextMeshProUGUI;
            RectTransform yr = yz.rectTransform;
            yr.anchorMin = yr.anchorMax = new Vector2(0.5f, 0f); yr.pivot = new Vector2(0.5f, 0f);
            yr.anchoredPosition = new Vector2(0f, 236f);
            yz.alignment = TextAlignmentOptions.Bottom;
        }
        Lambalar(kok);
        Sahne(kok);
        Tezgahlar(kok);
        Toz(kok);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    // Doğal renkler: ışıklar beyaza yakın, sıcaklık yalnızca lambaların yakınında hafifçe hissedilir
    static void Renkler()
    {
        GameObject dl = AfterHoursIcerik.Bul("Directional Light");
        if (dl != null)
        {
            Light l = dl.GetComponent<Light>();
            l.color = new Color32(255, 243, 228, 255);
            l.intensity = 1.15f;
            l.shadowStrength = 0.6f;
        }
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color32(150, 150, 156, 255);
        RenderSettings.ambientEquatorColor = new Color32(124, 121, 122, 255);
        RenderSettings.ambientGroundColor = new Color32(82, 77, 75, 255);
        RenderSettings.reflectionIntensity = 0.6f;
        IsikAyari("Isik_Dolgu", new Color32(255, 240, 220, 255), 3f);
        IsikAyari("Isik_Muzik", new Color32(255, 228, 192, 255), 2f);
        IsikAyari("Isik_Tamirci", new Color32(255, 236, 210, 255), 2f);
        IsikAyari("Isik_Sahne", new Color32(255, 226, 196, 255), 55f);
        IsikAyari("NeonIsik", new Color32(255, 150, 120, 255), 1.2f);

        Volume v = Object.FindAnyObjectByType<Volume>();
        if (v == null || v.sharedProfile == null) return;
        VolumeProfile p = v.sharedProfile;
        Bloom b = Al<Bloom>(p); b.intensity.Override(0.25f); b.threshold.Override(1.1f); b.scatter.Override(0.55f); b.tint.Override(Color.white);
        Vignette vg = Al<Vignette>(p); vg.intensity.Override(0.2f); vg.smoothness.Override(0.5f);
        ColorAdjustments ca = Al<ColorAdjustments>(p); ca.postExposure.Override(0.05f); ca.contrast.Override(8f); ca.saturation.Override(4f); ca.colorFilter.Override(Color.white);
        LiftGammaGain lgg = Al<LiftGammaGain>(p);
        lgg.lift.Override(new Vector4(1f, 1f, 1f, 0f));
        lgg.gain.Override(new Vector4(1f, 1f, 1f, 0f));
        Tonemapping tm = Al<Tonemapping>(p); tm.mode.Override(TonemappingMode.Neutral);
        FilmGrain fg = Al<FilmGrain>(p); fg.intensity.Override(0.05f);
        EditorUtility.SetDirty(p);
    }

    static void IsikAyari(string ad, Color renk, float guc)
    {
        GameObject g = AfterHoursIcerik.Bul(ad);
        if (g == null || g.GetComponent<Light>() == null) return;
        g.GetComponent<Light>().color = renk;
        g.GetComponent<Light>().intensity = guc;
    }

    // Play'e basmadan kontrol: oyun kamerasını üç noktaya götürüp Temp/on_N.png çeker (sahne kaydedilmez)
    public static void Onizle()
    {
        Camera cam = Camera.main;
        Transform rig = AfterHoursIcerik.Bul("CameraRig").transform;
        Vector3 eski = rig.position; float eskiBoy = cam.orthographicSize;
        Vector4[] yer = { new Vector4(1.5f, 0, 1.5f, eskiBoy), new Vector4(-6f, 0, 3.5f, 4.4f), new Vector4(1f, 0, -3f, 4.4f), new Vector4(6.5f, 0, 3f, 4.4f) };
        for (int i = 0; i < yer.Length; i++)
        {
            rig.position = new Vector3(yer[i].x, eski.y, yer[i].z); cam.orthographicSize = yer[i].w;
            RenderTexture rt = new RenderTexture(1390, 782, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
            cam.targetTexture = rt; cam.Render(); cam.Render();
            RenderTexture.active = rt;
            Texture2D t = new Texture2D(1390, 782, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 1390, 782), 0, 0); t.Apply();
            System.IO.File.WriteAllBytes("Temp/on_" + i + ".png", t.EncodeToPNG());
            RenderTexture.active = null; cam.targetTexture = null;
            Object.DestroyImmediate(rt); Object.DestroyImmediate(t);
        }
        rig.position = eski; cam.orthographicSize = eskiBoy;
        ClaudeKopru.Yaz("onizle");
    }

    static T Al<T>(VolumeProfile p) where T : VolumeComponent
    {
        if (!p.TryGet(out T c))
        {
            c = p.Add<T>(true);
            AssetDatabase.AddObjectToAsset(c, p);
        }
        c.active = true;
        return c;
    }

    // Eski geçişli zemini kaldır (yazı zeminlerini artık YaziZemini çalışırken kuruyor)
    static void HudZemin()
    {
        GameObject hud = AfterHoursIcerik.Bul("UI_v3_HUD");
        Canvas c = hud.GetComponentInChildren<Canvas>(true) ?? hud.GetComponentInParent<Canvas>(true);
        Transform eski = c.transform.Find("GorevZemin");
        if (eski != null) Object.DestroyImmediate(eski.gameObject);
    }

    // Açık zeminde de okunan yazı: koyu dış çizgi + yumuşak gölge
    static Material OkunurYazi(TMP_FontAsset f)
    {
        string yol = Klasor + "/Isim_Yazi.mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null) { m = new Material(f.material); AssetDatabase.CreateAsset(m, yol); }
        m.SetTexture("_MainTex", f.atlasTexture);
        m.EnableKeyword("OUTLINE_ON");
        m.SetColor("_OutlineColor", new Color32(34, 24, 20, 255));
        m.SetFloat("_OutlineWidth", 0.24f);
        m.SetFloat("_FaceDilate", 0.16f);
        EditorUtility.SetDirty(m);
        return m;
    }

    static void Isimler()
    {
        GameObject saatci = AfterHoursIcerik.Bul("Tabela_SAATÇİ");
        if (saatci != null) saatci.GetComponent<TextMeshPro>().color = new Color32(112, 32, 28, 255);
        GameObject dolap = AfterHoursIcerik.Bul("SesSistemi");
        if (dolap != null && dolap.GetComponent<MeshRenderer>() != null)
            dolap.GetComponent<MeshRenderer>().sharedMaterial = M("SesDolabi", new Color32(52, 50, 54, 255), 0.35f, 0.1f);
        foreach (Ani a in Object.FindObjectsByType<Ani>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            Light al = a.GetComponentInChildren<Light>(true);
            if (al != null) { al.intensity = 0.7f; al.color = new Color(1f, 0.86f, 0.62f); }
        }

        TMP_FontAsset f = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/BarlowCondensed-Bold SDF.asset");
        foreach (TextMeshPro t in Object.FindObjectsByType<TextMeshPro>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            Transform kap = t.transform;
            while (kap != null && kap.name != "IsimEtiketi" && kap.name != "GorevIsareti") kap = kap.parent;
            if (kap == null) continue;
            t.font = f;
            t.fontSharedMaterial = OkunurYazi(f);
            if (kap.name == "GorevIsareti") { t.fontSize = 6.5f; t.color = new Color32(255, 190, 92, 255); t.fontStyle = FontStyles.Normal; continue; }
            bool sen = kap.parent != null && kap.parent.name == "Player";
            t.gameObject.SetActive(!sen);
            if (sen) continue;
            t.fontSize = 2.5f; t.characterSpacing = 6f; t.fontStyle = FontStyles.UpperCase;
            t.color = new Color32(255, 246, 228, 255);
            if (kap.GetComponent<IsimEtiketi>() == null) kap.gameObject.AddComponent<IsimEtiketi>();
        }
    }

    // Asma lambalar: küçük pirinç abajur, görünür ışık halkası, altında yumuşak huzme
    static void Lambalar(Transform kok)
    {
        Material pirinc = M("Lamba_Pirinc", new Color32(150, 104, 48, 255), 0.65f, 0.6f);
        Material halka = Isikli("Lamba_Halka", new Color(1f, 0.88f, 0.7f), 1.5f);
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            if (t.name != "AsmaLamba") continue;
            Transform ab = t.Find("Abajur"), am = t.Find("Ampul");
            if (ab != null) { ab.localScale = new Vector3(0.46f, 0.09f, 0.46f); ab.GetComponent<MeshRenderer>().sharedMaterial = pirinc; }
            if (am != null) { am.localScale = new Vector3(0.56f, 0.05f, 0.56f); am.localPosition = new Vector3(0, 3.27f, 0); am.GetComponent<MeshRenderer>().sharedMaterial = halka; }
            Light li = t.GetComponentInChildren<Light>();
            if (li != null) { li.intensity = 2f; li.range = 5.5f; li.color = new Color32(255, 230, 196, 255); }
        }
    }

    static void Sahne(Transform kok)
    {
        Transform s = Grup("SahneDonanimi", kok, Vector3.zero);
        Material koyu = M("Sahne_Koyu", new Color32(26, 24, 26, 255), 0.45f, 0.2f);
        Material metal = M("Sahne_Metal", new Color32(168, 168, 172, 255), 0.75f, 0.8f);
        Material plak = M("Sahne_Plak", new Color32(14, 14, 16, 255), 0.85f, 0f);
        Material etiket = M("Sahne_PlakEtiket", new Color32(206, 92, 44, 255), 0.3f, 0f);
        Material serit = Isikli("Sahne_Serit", new Color(1f, 0.62f, 0.36f), 1.3f);
        Material yesil = Isikli("Sahne_Led", new Color(0.3f, 1f, 0.5f), 3f);

        // Sahne kenarında ışık şeridi (6 x 3 m, üstü 0.5 m)
        Kutu(s, new Vector3(0, 0.47f, -3.485f), new Vector3(6f, 0.035f, 0.03f), serit);
        Kutu(s, new Vector3(-3.015f, 0.47f, -5f), new Vector3(0.03f, 0.035f, 3f), serit);
        Kutu(s, new Vector3(0, 0.47f, -6.515f), new Vector3(6f, 0.035f, 0.03f), serit);

        // DJ masası: iki pikap, mikser (masanın üstü ~1.4 m; orta boş, kaset yuvası sağda)
        foreach (float x in new[] { -0.56f, 0.02f })
        {
            Kutu(s, new Vector3(x, 1.425f, -5.95f), new Vector3(0.42f, 0.05f, 0.4f), koyu);
            Silindir(s, new Vector3(x - 0.03f, 1.462f, -5.95f), new Vector3(0.33f, 0.012f, 0.33f), plak);
            Silindir(s, new Vector3(x - 0.03f, 1.472f, -5.95f), new Vector3(0.11f, 0.006f, 0.11f), etiket);
            Kutu(s, new Vector3(x + 0.15f, 1.485f, -5.93f), new Vector3(0.018f, 0.014f, 0.24f), metal).localRotation = Quaternion.Euler(0, -22f, 0);
        }
        Kutu(s, new Vector3(-0.27f, 1.44f, -5.95f), new Vector3(0.13f, 0.08f, 0.36f), koyu);
        for (int i = 0; i < 4; i++) Kutu(s, new Vector3(-0.27f, 1.485f, -6.08f + i * 0.075f), new Vector3(0.05f, 0.012f, 0.018f), i == 3 ? yesil : metal);

        // Mikrofon ayağı
        Silindir(s, new Vector3(-1.75f, 0.52f, -4.6f), new Vector3(0.36f, 0.015f, 0.36f), koyu);
        Silindir(s, new Vector3(-1.75f, 1.2f, -4.6f), new Vector3(0.028f, 0.68f, 0.028f), metal);
        Transform mik = Silindir(s, new Vector3(-1.72f, 1.92f, -4.57f), new Vector3(0.05f, 0.09f, 0.05f), koyu);
        mik.localRotation = Quaternion.Euler(38f, 45f, 0);
        Kure(s, new Vector3(-1.67f, 1.985f, -4.52f), 0.085f, metal);

        // Radyo vericisi: yayın gerçekten şehre gidiyor (98.6)
        Transform r = Grup("RadyoVericisi", s, new Vector3(2.35f, 0.5f, -6.05f));
        Kutu(r, new Vector3(0, 0.3f, 0), new Vector3(0.62f, 0.6f, 0.45f), koyu);
        for (int i = 0; i < 3; i++) Kutu(r, new Vector3(-0.312f, 0.42f, -0.12f + i * 0.12f), new Vector3(0.012f, 0.035f, 0.05f), i == 1 ? serit : yesil);
        Silindir(r, new Vector3(0.18f, 1.25f, 0.1f), new Vector3(0.02f, 0.66f, 0.02f), metal);
        for (int i = 0; i < 3; i++) Kutu(r, new Vector3(0.18f, 1.45f + i * 0.17f, 0.1f), new Vector3(0.34f - i * 0.08f, 0.012f, 0.012f), metal).localRotation = Quaternion.Euler(0, 45f, 0);
        Yazi3B(r, "98.6 FM", new Vector3(-0.32f, 0.2f, 0f), Quaternion.Euler(0, 90, 0), new Vector2(0.5f, 0.16f), 1.1f, new Color32(255, 200, 130, 255));

        // YAYINDA levhası: iki direk üstünde, sahnenin arkasında
        Transform y = Grup("YayinLevhasi", s, new Vector3(0f, 0f, -3.62f));
        foreach (float x in new[] { -0.95f, 0.95f }) Silindir(y, new Vector3(x, 1.55f, 0), new Vector3(0.05f, 1.05f, 0.05f), koyu);
        Kutu(y, new Vector3(0, 2.6f, 0), new Vector3(2.1f, 0.5f, 0.1f), koyu);
        Material kirmizi = Isikli("Sahne_Yayinda", new Color(1f, 0.1f, 0.06f), 0.01f);
        kirmizi.SetColor("_BaseColor", new Color32(70, 14, 12, 255));
        // Kamera -x,-z tarafında: yazı o yüze bakar
        Transform kutu = Kutu(y, new Vector3(0, 2.6f, -0.055f), new Vector3(1.98f, 0.4f, 0.02f), kirmizi);
        TextMeshPro tm = Yazi3B(y, "YAYINDA", new Vector3(0, 2.6f, -0.075f), Quaternion.identity, new Vector2(1.9f, 0.4f), 3.4f, Color.white);
        tm.characterSpacing = 14f;

        // Boşluk rengi: siyaha yakın sıcak gece
        Camera cam = Camera.main;
        if (cam != null) { cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color32(24, 23, 26, 255); }

        // Sahne spotları: yayın başlayınca yanar
        Light[] spot = new Light[3];
        Color[] renk = { new Color(1f, 0.35f, 0.25f), new Color(1f, 0.75f, 0.4f), new Color(0.35f, 0.6f, 1f) };
        for (int i = 0; i < 3; i++)
        {
            Light l = new GameObject("YayinSpot").AddComponent<Light>();
            l.transform.SetParent(s, false);
            l.transform.position = new Vector3(-2.4f + i * 2.4f, 3.4f, -3.4f);
            l.transform.LookAt(new Vector3(-1.2f + i * 1.2f, 0.6f, -5.4f));
            l.type = LightType.Spot; l.spotAngle = 48f; l.innerSpotAngle = 20f; l.range = 7f; l.intensity = 0f; l.color = renk[i];
            spot[i] = l;
        }
        YayinTabelasi yt = y.gameObject.AddComponent<YayinTabelasi>();
        SerializedObject so = new SerializedObject(yt);
        so.FindProperty("yazi").objectReferenceValue = tm;
        so.FindProperty("kutu").objectReferenceValue = kutu.GetComponent<Renderer>();
        so.FindProperty("acikGuc").floatValue = 60f;
        SerializedProperty d = so.FindProperty("isiklar");
        d.arraySize = 3;
        for (int i = 0; i < 3; i++) d.GetArrayElementAtIndex(i).objectReferenceValue = spot[i];
        so.ApplyModifiedProperties();
    }

    static void Tezgahlar(Transform kok)
    {
        // Plakçı tezgâhı (merkez -8,4; üst 1.0): plak kasası, dik duran renkli kapaklar
        Transform p = Grup("PlakKasalari", kok, new Vector3(-5.3f, 0.5f, 6.9f));
        Material ahsap = M("Kasa_Ahsap", new Color32(122, 78, 44, 255), 0.25f, 0f);
        Color32[] kapak = { new Color32(196, 74, 48, 255), new Color32(226, 172, 78, 255), new Color32(54, 96, 112, 255), new Color32(222, 208, 176, 255), new Color32(96, 56, 92, 255), new Color32(70, 110, 72, 255), new Color32(36, 34, 40, 255) };
        Kutu(p, new Vector3(0.31f, -0.25f, 0), new Vector3(1.3f, 0.5f, 0.62f), ahsap);
        for (int k = 0; k < 2; k++)
        {
            float kx = k * 0.62f;
            Kutu(p, new Vector3(kx, 0.02f, 0), new Vector3(0.54f, 0.04f, 0.56f), ahsap);
            Kutu(p, new Vector3(kx, 0.12f, -0.27f), new Vector3(0.54f, 0.24f, 0.03f), ahsap);
            Kutu(p, new Vector3(kx - 0.26f, 0.12f, 0), new Vector3(0.03f, 0.24f, 0.56f), ahsap);
            Kutu(p, new Vector3(kx + 0.26f, 0.12f, 0), new Vector3(0.03f, 0.24f, 0.56f), ahsap);
            for (int i = 0; i < 9; i++)
                Kutu(p, new Vector3(kx, 0.21f + (i * 7 % 3) * 0.012f, -0.2f + i * 0.05f), new Vector3(0.44f, 0.36f, 0.016f), M("Kapak_" + ((i + k * 3) % kapak.Length), kapak[(i + k * 3) % kapak.Length], 0.35f, 0f)).localRotation = Quaternion.Euler(-9f, 0, 0);
        }
        // Usta'nın tezgâhı (merkez 8,4): alet, havya, sökülmüş radyo
        Transform u = Grup("UstaTezgahi", kok, new Vector3(9.0f, 1f, 4.1f));
        Material koyu = M("Sahne_Koyu", new Color32(26, 24, 26, 255), 0.45f, 0.2f);
        Material metal = M("Sahne_Metal", new Color32(168, 168, 172, 255), 0.75f, 0.8f);
        Material pcb = M("Usta_Devre", new Color32(34, 92, 58, 255), 0.5f, 0f);
        Material bakir = M("Lamba_Pirinc", new Color32(150, 104, 48, 255), 0.65f, 0.6f);
        Kutu(u, new Vector3(0.1f, 0.012f, 0), new Vector3(0.9f, 0.02f, 0.6f), M("Usta_Mat", new Color32(46, 74, 70, 255), 0.15f, 0f));
        Kutu(u, new Vector3(0.12f, 0.035f, 0.02f), new Vector3(0.36f, 0.02f, 0.26f), pcb);
        for (int i = 0; i < 7; i++) Silindir(u, new Vector3(0f + (i % 4) * 0.08f, 0.065f, -0.05f + (i / 4) * 0.1f), new Vector3(0.04f, 0.025f, 0.04f), i % 2 == 0 ? bakir : koyu);
        Kutu(u, new Vector3(-0.35f, 0.14f, 0.12f), new Vector3(0.36f, 0.26f, 0.2f), M("Usta_Radyo", new Color32(140, 62, 40, 255), 0.4f, 0f)).localRotation = Quaternion.Euler(0, 18f, 0);
        Silindir(u, new Vector3(0.46f, 0.04f, -0.12f), new Vector3(0.025f, 0.13f, 0.025f), metal).localRotation = Quaternion.Euler(90f, 40f, 0);
    }

    static void Toz(Transform kok)
    {
        GameObject g = new GameObject("Toz");
        g.transform.SetParent(kok, false);
        g.transform.position = new Vector3(0, 2f, 0.5f);
        ParticleSystem ps = g.AddComponent<ParticleSystem>();
        ps.Stop();
        var m = ps.main; m.startLifetime = 9f; m.startSpeed = 0.05f; m.startSize = new ParticleSystem.MinMaxCurve(0.018f, 0.045f); m.maxParticles = 90; m.prewarm = true;
        m.startColor = new Color(1f, 0.96f, 0.9f, 0.3f); m.simulationSpace = ParticleSystemSimulationSpace.World;
        var e = ps.emission; e.rateOverTime = 9f;
        var s = ps.shape; s.shapeType = ParticleSystemShapeType.Box; s.scale = new Vector3(20f, 3.4f, 13f);
        var n = ps.noise; n.enabled = true; n.strength = 0.09f; n.frequency = 0.3f;
        var c = ps.colorOverLifetime; c.enabled = true;
        Gradient gr = new Gradient();
        gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.3f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
        c.color = gr;
        ParticleSystemRenderer r = g.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = Eklemeli("Toz_Isik", true);
        r.shadowCastingMode = ShadowCastingMode.Off;
        ps.Play();
    }

    // ---------- yardımcılar ----------
    static void Huzme(Transform kok, Vector3 tepe, float ustYaricap, float altYaricap, float boy, Color renk)
    {
        const int N = 32;
        Vector3[] v = new Vector3[(N + 1) * 2]; Color[] c = new Color[v.Length]; Vector2[] uv = new Vector2[v.Length]; int[] t = new int[N * 6];
        for (int i = 0; i <= N; i++)
        {
            float a = i * Mathf.PI * 2f / N; Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            v[i * 2] = d * ustYaricap; v[i * 2 + 1] = d * altYaricap - Vector3.up * boy;
            c[i * 2] = renk; c[i * 2 + 1] = new Color(renk.r, renk.g, renk.b, 0f);
            uv[i * 2] = uv[i * 2 + 1] = new Vector2(0.5f, 0.5f);
            if (i < N) { int q = i * 6, b = i * 2; t[q] = b; t[q + 1] = b + 2; t[q + 2] = b + 1; t[q + 3] = b + 1; t[q + 4] = b + 2; t[q + 5] = b + 3; }
        }
        string yol = Klasor + "/Mesh/Huzme_" + Mathf.RoundToInt(altYaricap * 100) + "_" + Mathf.RoundToInt(boy * 100) + ".asset";
        Mesh m = AssetDatabase.LoadAssetAtPath<Mesh>(yol);
        bool yeni = m == null; if (yeni) m = new Mesh(); else m.Clear();
        m.vertices = v; m.colors = c; m.uv = uv; m.triangles = t; m.RecalculateNormals(); m.RecalculateBounds();
        if (yeni) AssetDatabase.CreateAsset(m, yol); else EditorUtility.SetDirty(m);
        GameObject g = new GameObject("IsikHuzmesi", typeof(MeshFilter), typeof(MeshRenderer));
        g.transform.SetParent(kok, false); g.transform.position = tepe;
        g.GetComponent<MeshFilter>().sharedMesh = m;
        MeshRenderer r = g.GetComponent<MeshRenderer>();
        r.sharedMaterial = Eklemeli("Huzme_Isik", false);
        r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
    }

    static Material Eklemeli(string ad, bool nokta)
    {
        string yol = Klasor + "/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(m, yol); }
        m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 2f);
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.One);
        m.SetFloat("_SrcBlendAlpha", (float)BlendMode.Zero); m.SetFloat("_DstBlendAlpha", (float)BlendMode.One);
        m.SetFloat("_ZWrite", 0f); m.SetFloat("_Cull", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.SetOverrideTag("RenderType", "Transparent");
        m.renderQueue = (int)RenderQueue.Transparent;
        m.SetColor("_BaseColor", Color.white);
        if (nokta)
        {
            string ty = Klasor + "/Toz_Nokta.asset";
            Texture2D t = AssetDatabase.LoadAssetAtPath<Texture2D>(ty);
            if (t == null)
            {
                t = new Texture2D(32, 32, TextureFormat.RGBA32, false);
                for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
                { float q = Mathf.Clamp01(1f - new Vector2(x - 15.5f, y - 15.5f).magnitude / 15.5f); t.SetPixel(x, y, new Color(1, 1, 1, q * q)); }
                t.Apply(); AssetDatabase.CreateAsset(t, ty);
            }
            m.SetTexture("_BaseMap", t);
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    static Transform Grup(string ad, Transform p, Vector3 yer) { Transform t = new GameObject(ad).transform; t.SetParent(p, false); t.position = yer; return t; }
    static Transform Kutu(Transform p, Vector3 yer, Vector3 boy, Material m) => Sekil(PrimitiveType.Cube, p, yer, boy, m);
    static Transform Silindir(Transform p, Vector3 yer, Vector3 boy, Material m) => Sekil(PrimitiveType.Cylinder, p, yer, boy, m);
    static Transform Kure(Transform p, Vector3 yer, float cap, Material m) => Sekil(PrimitiveType.Sphere, p, yer, Vector3.one * cap, m);
    static Transform Sekil(PrimitiveType tip, Transform p, Vector3 yer, Vector3 boy, Material m)
    {
        GameObject g = GameObject.CreatePrimitive(tip);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(p, false); g.transform.localPosition = yer; g.transform.localScale = boy;
        g.GetComponent<MeshRenderer>().sharedMaterial = m;
        return g.transform;
    }

    static TextMeshPro Yazi3B(Transform p, string yazi, Vector3 yer, Quaternion don, Vector2 boy, float punto, Color renk)
    {
        TextMeshPro t = new GameObject("Yazi").AddComponent<TextMeshPro>();
        t.transform.SetParent(p, false); t.transform.localPosition = yer; t.transform.localRotation = don;
        t.text = yazi; t.fontSize = punto; t.color = renk; t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.rectTransform.sizeDelta = boy;
        t.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/BarlowCondensed-Bold SDF.asset");
        return t;
    }

    static Material M(string ad, Color renk, float parlak, float metalik)
    {
        string yol = Klasor + "/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, yol); }
        m.SetColor("_BaseColor", renk); m.SetFloat("_Smoothness", parlak); m.SetFloat("_Metallic", metalik);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material Isikli(string ad, Color renk, float guc)
    {
        Material m = M(ad, renk, 0.5f, 0f);
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", renk * guc);
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        return m;
    }

    // Selim'in portresi: konuşma panelinin portre listesine ekle
    public static void SelimPortresi()
    {
        Sprite sp = AfterHoursKonusma.SpriteAyarla("Assets/Art/Karakter/PORTRE_Selim.png", 1024);
        foreach (string ad in new[] { "Level_Sabotaj", "Level_Kostebek" })
        {
            EditorSceneManager.OpenScene("Assets/Scenes/" + ad + ".unity");
            DialogueUI d = Object.FindAnyObjectByType<DialogueUI>(FindObjectsInactive.Include);
            SerializedObject so = new SerializedObject(d);
            SerializedProperty p = so.FindProperty("portreler");
            int i = 0;
            for (; i < p.arraySize; i++) if (p.GetArrayElementAtIndex(i).FindPropertyRelative("konusan").stringValue == "Selim") break;
            if (i == p.arraySize) p.arraySize++;
            p.GetArrayElementAtIndex(i).FindPropertyRelative("konusan").stringValue = "Selim";
            p.GetArrayElementAtIndex(i).FindPropertyRelative("gorsel").objectReferenceValue = sp;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(d);
            EditorSceneManager.MarkSceneDirty(d.gameObject.scene);
            EditorSceneManager.SaveOpenScenes();
        }
        ClaudeKopru.Yaz("Selim portresi bağlandı: " + (sp != null));
    }
}
