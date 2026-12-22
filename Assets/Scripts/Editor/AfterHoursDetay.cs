using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Editör aracı: pasaja ortam detayı ekler (asma lambalar, banklar, saksılar, tahliye kolileri,
// afişler, saatçi vitrini, yangın tüpü, çıkış levhası, yerde kâğıtlar). Tekrar çalıştırılabilir.
public static class AfterHoursDetay
{
    const string Klasor = "Assets/Art/Karakter/Malzeme";

    public static void Kur()
    {
        GameObject eski = GameObject.Find("Detaylar");
        if (eski != null) Object.DestroyImmediate(eski);
        Transform kok = new GameObject("Detaylar").transform;

        Material ahsap = AfterHoursDunya.Malzeme("Ahsap", 0.25f);
        Material ahsapKoyu = AfterHoursDunya.Malzeme("Ahsap_Koyu", 0.2f);
        Material koli = AfterHoursDunya.Malzeme("Koli", 0.15f);
        Material metal = M("Detay_Metal", new Color32(40, 40, 42, 255), 0.6f);
        Material pirinc = M("Detay_Pirinc", new Color32(170, 128, 60, 255), 0.7f);
        Material saksi = M("Detay_Saksi", new Color32(150, 78, 52, 255), 0.2f);
        Material yaprak = M("Detay_Yaprak", new Color32(52, 92, 50, 255), 0.25f);
        Material toprak = M("Detay_Toprak", new Color32(46, 32, 24, 255), 0.05f);
        Material kagit = M("Detay_Kagit", new Color32(226, 218, 198, 255), 0.05f);
        Material kirmizi = M("Detay_Kirmizi", new Color32(170, 34, 30, 255), 0.5f);
        Material cam = M("Detay_Cam", new Color32(170, 200, 210, 255), 0.95f);
        Material bant = M("Detay_Bant", new Color32(200, 170, 110, 255), 0.4f);
        Material ampul = Isikli("Detay_Ampul", new Color(1f, 0.78f, 0.45f), 4f);
        Material yesilIsik = Isikli("Detay_Cikis", new Color(0.2f, 0.9f, 0.45f), 2.5f);
        Material neon = Isikli("Detay_Neon", new Color(1f, 0.45f, 0.3f), 3f);

        // 1) Asma lambalar: orta koridor boyunca, sıcak ışık havuzları
        float[] lx = { -6f, -1f, 4f };
        foreach (float x in lx)
        {
            Transform l = Grup("AsmaLamba", kok, new Vector3(x, 0f, 0.5f));
            Parca(PrimitiveType.Cylinder, "Kablo", l, new Vector3(0, 4.3f, 0), new Vector3(0.02f, 0.9f, 0.02f), metal, false);
            Parca(PrimitiveType.Cylinder, "Abajur", l, new Vector3(0, 3.35f, 0), new Vector3(0.7f, 0.12f, 0.7f), metal, false);
            Parca(PrimitiveType.Sphere, "Ampul", l, new Vector3(0, 3.22f, 0), new Vector3(0.22f, 0.22f, 0.22f), ampul, false);
            Light li = new GameObject("Isik").AddComponent<Light>();
            li.transform.SetParent(l, false);
            li.transform.localPosition = new Vector3(0, 3.0f, 0);
            li.type = LightType.Point; li.range = 6.5f; li.intensity = 4.5f;
            li.color = new Color(1f, 0.74f, 0.45f);
            li.shadows = LightShadows.None;
        }

        // 2) Banklar (ön kenar)
        Bank(kok, new Vector3(-5.2f, 0f, -7.0f), ahsap, metal);
        Bank(kok, new Vector3(7.2f, 0f, -7.0f), ahsap, metal);

        // 3) Saksılar
        Vector3[] saksilar = { new Vector3(-3.5f, 0, 3.4f), new Vector3(3.5f, 0, 3.4f), new Vector3(11.3f, 0, -3.2f), new Vector3(-11.3f, 0, -3.6f), new Vector3(-0.8f, 0, 7.3f), new Vector3(0.8f, 0, 7.3f) };
        foreach (Vector3 p in saksilar) Saksi(kok, p, saksi, toprak, yaprak);

        // 4) Tahliye kolileri: pasaj boşaltılıyor
        KoliYigini(kok, new Vector3(-5.2f, 0f, 4.7f), koli, bant, 3);
        KoliYigini(kok, new Vector3(5.6f, 0f, 4.6f), koli, bant, 4);
        KoliYigini(kok, new Vector3(-11.1f, 0f, 0.8f), koli, bant, 2);

        // 5) Saatçi vitrini (sol duvar)
        Transform vit = Grup("Saatci_Vitrini", kok, new Vector3(-11.35f, 0f, -1.4f));
        Parca(PrimitiveType.Cube, "Govde", vit, new Vector3(0, 0.5f, 0), new Vector3(0.6f, 1.0f, 1.8f), ahsapKoyu, true);
        Parca(PrimitiveType.Cube, "Cam", vit, new Vector3(0, 1.22f, 0), new Vector3(0.56f, 0.42f, 1.74f), cam, false);
        for (int i = 0; i < 5; i++)
            Parca(PrimitiveType.Cylinder, "Saat", vit, new Vector3(0, 1.06f, -0.7f + i * 0.35f), new Vector3(0.16f, 0.015f, 0.16f), pirinc, false);
        Tabela3B(kok, "SAATÇİ", new Vector3(-11.1f, 2.0f, -1.4f), Quaternion.Euler(0, 45, 0), 1.6f, new Color32(231, 214, 181, 255));
        Engel(vit.gameObject, new Vector3(0.6f, 1f, 1.8f), new Vector3(0, 0.5f, 0));

        // 6) Duvar afişleri ve tahliye kararı (arka duvar, dükkânlar arası)
        Afis(kok, new Vector3(-1.9f, 2.1f, 7.92f), new Vector2(1.2f, 1.6f), kagit, "TAHLİYE\n<size=55%>14.12.2004 itibarıyla\npasaj boşaltılacaktır.</size>", new Color32(40, 34, 30, 255));
        Afis(kok, new Vector3(2.1f, 2.2f, 7.92f), new Vector2(1.1f, 1.5f), kirmizi, "SON\nGECE\n<size=50%>canlı yayın · 00:00</size>", new Color32(240, 226, 200, 255));

        // 7) Neon: pasajın adı (arka duvar ortası, yukarıda)
        Tabela3B(kok, "IŞIK PASAJI", new Vector3(0f, 3.35f, 7.9f), Quaternion.identity, 4.2f, new Color32(255, 140, 100, 255), neon);
        Light nl = new GameObject("NeonIsik").AddComponent<Light>();
        nl.transform.SetParent(kok, false);
        nl.transform.position = new Vector3(0f, 3.2f, 7.2f);
        nl.type = LightType.Point; nl.range = 4f; nl.intensity = 2.5f; nl.color = new Color(1f, 0.5f, 0.35f);

        // 8) Yangın tüpü (panonun yanında) ve çıkış levhası
        Transform tup = Grup("YanginTupu", kok, new Vector3(11.6f, 0f, -1.1f));
        Parca(PrimitiveType.Cylinder, "Tup", tup, new Vector3(0, 0.95f, 0), new Vector3(0.18f, 0.28f, 0.18f), kirmizi, false);
        Parca(PrimitiveType.Cube, "Aski", tup, new Vector3(0.1f, 0.95f, 0), new Vector3(0.03f, 0.4f, 0.1f), metal, false);
        Transform cik = Grup("CikisLevhasi", kok, new Vector3(11.85f, 2.6f, -5.6f));
        Parca(PrimitiveType.Cube, "Kutu", cik, Vector3.zero, new Vector3(0.08f, 0.32f, 0.8f), yesilIsik, false);
        Tabela3B(kok, "ÇIKIŞ", new Vector3(11.79f, 2.6f, -5.6f), Quaternion.Euler(0, 90, 0), 1.0f, new Color32(240, 255, 240, 255));

        // 9) Çöp kutusu ve yerde kâğıtlar
        Transform cop = Grup("CopKutusu", kok, new Vector3(-2.6f, 0f, -7.2f));
        Parca(PrimitiveType.Cylinder, "Govde", cop, new Vector3(0, 0.38f, 0), new Vector3(0.42f, 0.38f, 0.42f), metal, true);
        Engel(cop.gameObject, new Vector3(0.45f, 0.8f, 0.45f), new Vector3(0, 0.4f, 0));
        System.Random r = new System.Random(7);
        for (int i = 0; i < 14; i++)
        {
            float x = (float)(r.NextDouble() * 20 - 10), z = (float)(r.NextDouble() * 12 - 6.5);
            GameObject k = Parca(PrimitiveType.Cube, "Kagit", kok, new Vector3(x, 0.012f, z), new Vector3(0.22f, 0.005f, 0.3f), kagit, false).gameObject;
            k.transform.rotation = Quaternion.Euler(0, (float)(r.NextDouble() * 360), 0);
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        ClaudeKopru.Yaz("Ortam detayları eklendi: " + SceneManager.GetActiveScene().name);
    }

    static void Bank(Transform kok, Vector3 p, Material ahsap, Material metal)
    {
        Transform b = Grup("Bank", kok, p);
        Parca(PrimitiveType.Cube, "Oturak", b, new Vector3(0, 0.45f, 0), new Vector3(1.8f, 0.08f, 0.5f), ahsap, true);
        Parca(PrimitiveType.Cube, "Sirt", b, new Vector3(0, 0.8f, -0.22f), new Vector3(1.8f, 0.4f, 0.06f), ahsap, false);
        Parca(PrimitiveType.Cube, "AyakL", b, new Vector3(-0.8f, 0.22f, 0), new Vector3(0.06f, 0.44f, 0.45f), metal, false);
        Parca(PrimitiveType.Cube, "AyakR", b, new Vector3(0.8f, 0.22f, 0), new Vector3(0.06f, 0.44f, 0.45f), metal, false);
        Engel(b.gameObject, new Vector3(1.85f, 1f, 0.55f), new Vector3(0, 0.5f, 0));
    }

    static void Saksi(Transform kok, Vector3 p, Material saksi, Material toprak, Material yaprak)
    {
        Transform s = Grup("Saksi", kok, p);
        Parca(PrimitiveType.Cylinder, "Saksi", s, new Vector3(0, 0.3f, 0), new Vector3(0.5f, 0.3f, 0.5f), saksi, true);
        Parca(PrimitiveType.Cylinder, "Toprak", s, new Vector3(0, 0.6f, 0), new Vector3(0.44f, 0.01f, 0.44f), toprak, false);
        Parca(PrimitiveType.Sphere, "Yaprak1", s, new Vector3(0, 1.05f, 0), new Vector3(0.7f, 0.8f, 0.7f), yaprak, false);
        Parca(PrimitiveType.Sphere, "Yaprak2", s, new Vector3(0.15f, 1.4f, 0.1f), new Vector3(0.45f, 0.5f, 0.45f), yaprak, false);
        Engel(s.gameObject, new Vector3(0.55f, 1f, 0.55f), new Vector3(0, 0.5f, 0));
    }

    static void KoliYigini(Transform kok, Vector3 p, Material koli, Material bant, int adet)
    {
        Transform y = Grup("TahliyeKolileri", kok, p);
        for (int i = 0; i < adet; i++)
        {
            float boy = 0.55f;
            Vector3 lp = i < 2 ? new Vector3(i * 0.62f - 0.3f, boy / 2f, 0) : new Vector3((i - 2) * 0.6f - 0.15f, boy * 1.5f, 0.02f);
            Transform k = Parca(PrimitiveType.Cube, "Koli", y, lp, Vector3.one * boy, koli, i < 2);
            k.localRotation = Quaternion.Euler(0, (i * 13) % 9 - 4, 0);
            Parca(PrimitiveType.Cube, "Bant", k, new Vector3(0, 0.501f, 0), new Vector3(0.18f, 0.01f, 1.01f), bant, false);
        }
        Engel(y.gameObject, new Vector3(1.3f, 1f, 0.65f), new Vector3(0, 0.5f, 0));
    }

    static void Afis(Transform kok, Vector3 p, Vector2 boyut, Material zemin, string yazi, Color renk)
    {
        Transform a = Grup("Afis", kok, p);
        Parca(PrimitiveType.Cube, "Kagit", a, Vector3.zero, new Vector3(boyut.x, boyut.y, 0.02f), zemin, false);
        GameObject t = new GameObject("Yazi");
        t.transform.SetParent(a, false);
        t.transform.localPosition = new Vector3(0, 0, -0.02f);
        t.transform.localRotation = Quaternion.identity;
        TextMeshPro tm = t.AddComponent<TextMeshPro>();
        tm.text = yazi; tm.fontSize = 3.2f; tm.alignment = TextAlignmentOptions.Center; tm.color = renk;
        tm.rectTransform.sizeDelta = new Vector2(boyut.x * 0.9f, boyut.y * 0.9f);
        tm.enableAutoSizing = true; tm.fontSizeMin = 1f; tm.fontSizeMax = 4f;
        TMP_FontAsset f = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/BarlowCondensed-Bold SDF.asset");
        if (f != null) tm.font = f;
    }

    static void Tabela3B(Transform kok, string yazi, Vector3 p, Quaternion donus, float genislik, Color renk, Material mat = null)
    {
        GameObject t = new GameObject("Tabela_" + yazi);
        t.transform.SetParent(kok, false);
        t.transform.position = p;
        t.transform.rotation = donus;
        TextMeshPro tm = t.AddComponent<TextMeshPro>();
        tm.text = yazi; tm.alignment = TextAlignmentOptions.Center; tm.color = renk;
        tm.rectTransform.sizeDelta = new Vector2(genislik, 0.8f);
        tm.enableAutoSizing = true; tm.fontSizeMin = 1f; tm.fontSizeMax = 8f;
        TMP_FontAsset f = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/BarlowCondensed-Bold SDF.asset");
        if (f != null) tm.font = f;
    }

    static void Engel(GameObject g, Vector3 boyut, Vector3 merkez)
    {
        NavMeshObstacle o = g.AddComponent<NavMeshObstacle>();
        o.shape = NavMeshObstacleShape.Box;
        o.size = boyut; o.center = merkez;
        o.carving = true; o.carveOnlyStationary = true;
    }

    static Transform Grup(string ad, Transform parent, Vector3 pos)
    {
        GameObject g = new GameObject(ad);
        g.transform.SetParent(parent, false);
        g.transform.position = pos;
        return g.transform;
    }

    static Transform Parca(PrimitiveType tip, string ad, Transform parent, Vector3 pos, Vector3 olcek, Material m, bool carpisma)
    {
        GameObject p = GameObject.CreatePrimitive(tip);
        p.name = ad;
        p.transform.SetParent(parent, false);
        p.transform.localPosition = pos;
        p.transform.localScale = olcek;
        p.GetComponent<MeshRenderer>().sharedMaterial = m;
        if (!carpisma) Object.DestroyImmediate(p.GetComponent<Collider>());
        p.isStatic = true;
        return p.transform;
    }

    static Material M(string ad, Color renk, float parlak)
    {
        string yol = Klasor + "/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, yol); }
        m.SetColor("_BaseColor", renk);
        m.SetFloat("_Smoothness", parlak);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material Isikli(string ad, Color renk, float guc)
    {
        Material m = M(ad, renk, 0.5f);
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", renk * guc);
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        EditorUtility.SetDirty(m);
        return m;
    }
}
