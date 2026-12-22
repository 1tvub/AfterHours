using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editör aracı: Karakter tasarımlarına (Assets/Art/Karakter/TASARIM_*.png) göre renklendirilmiş
// diorama figürleri kurar. Kapsüller gizlenir; NavMesh, çarpışma ve scriptler aynen kalır.
public static class AfterHoursKarakter
{
    const string Klasor = "Assets/Art/Karakter/Malzeme";

    class Kiyafet
    {
        public Color ten, sac, ust, ic, alt, ayakkabi, taban;
        public Texture2D ustDoku;
        public float sacHacim = 1f, boy = 1f, omuz = 1f;
        public bool acikCeket, canta, cizgiliKol, biyik, gozluk, kadin, uzunSac, sapka, uzunPalto, sakal;
    }

    static Color C(int r, int g, int b) => new Color32((byte)r, (byte)g, (byte)b, 255);

    [MenuItem("AfterHours/v3/5 · Karakter figürleri")]
    public static void FigurleriKur()
    {
        Directory.CreateDirectory(Klasor);

        Kiyafet dj = new Kiyafet
        {
            ten = C(196, 146, 112), sac = C(30, 24, 20), ust = Color.white, ic = C(222, 212, 196),
            alt = C(46, 52, 68), ayakkabi = C(45, 45, 50), taban = C(205, 200, 190),
            ustDoku = Ekose("Ekose_DJ2", C(92, 74, 44), C(196, 140, 62), C(40, 44, 34)),
            sacHacim = 1.25f, boy = 1.0f, acikCeket = true
        };
        Kiyafet usta = new Kiyafet
        {
            ten = C(201, 150, 118), sac = C(160, 158, 152), ust = C(88, 88, 85), ic = C(150, 132, 108),
            alt = C(92, 64, 44), ayakkabi = C(80, 52, 34), taban = C(60, 40, 28),
            sacHacim = 0.85f, boy = 0.97f, omuz = 1.05f, acikCeket = true, biyik = true, gozluk = true
        };
        Kiyafet kurye = new Kiyafet
        {
            ten = C(214, 168, 136), sac = C(32, 26, 22), ust = C(52, 64, 106), ic = C(52, 64, 106),
            alt = C(82, 104, 142), ayakkabi = C(226, 222, 214), taban = C(240, 238, 232),
            sacHacim = 1.05f, boy = 0.94f, omuz = 0.92f, canta = true, kadin = true, uzunSac = true
        };
        Kiyafet oyuncu = new Kiyafet
        {
            ten = C(210, 162, 130), sac = C(28, 22, 20), ust = C(46, 56, 96), ic = C(130, 130, 132),
            alt = C(50, 58, 78), ayakkabi = C(72, 78, 92), taban = C(225, 222, 214),
            sacHacim = 1.05f, boy = 0.98f, omuz = 0.95f, acikCeket = true, cizgiliKol = true
        };

        var liste = new Dictionary<string, Kiyafet>
        {
            { "NPC_DJ", dj }, { "NPC_Teknisyen", usta }, { "NPC_Kurye", kurye }, { "Player", oyuncu },
            { "NPC_Sabotajci", new Kiyafet
                {
                    ten = C(188, 140, 108), sac = C(40, 34, 30), ust = C(92, 74, 52), ic = C(60, 58, 56),
                    alt = C(38, 38, 42), ayakkabi = C(30, 26, 24), taban = C(20, 18, 16),
                    sacHacim = 0.9f, boy = 1.03f, omuz = 1.08f, acikCeket = true, sapka = true, uzunPalto = true, sakal = true
                } }
        };

        int kurulan = 0;
        foreach (var kv in liste)
        {
            GameObject kok = AfterHoursIcerik.Bul(kv.Key);
            if (kok == null) continue;
            FigurKur(kok, kv.Value);
            kurulan++;
        }

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        ClaudeKopru.Yaz("Karakter figürleri kuruldu: " + kurulan);
    }

    static void FigurKur(GameObject kok, Kiyafet k)
    {
        Transform eski = kok.transform.Find("Gorunum");
        if (eski != null) Undo.DestroyObjectImmediate(eski.gameObject);

        // Kapsül ve "burun" görünmesin (objeler ve çarpışmalar duruyor)
        MeshRenderer mr = kok.GetComponent<MeshRenderer>();
        if (mr != null) { Undo.RecordObject(mr, "Figür"); mr.enabled = false; }
        Transform burun = kok.transform.Find("Burun");
        if (burun != null && burun.GetComponent<MeshRenderer>() != null)
        {
            Undo.RecordObject(burun.GetComponent<MeshRenderer>(), "Figür");
            burun.GetComponent<MeshRenderer>().enabled = false;
        }

        string id = kok.name.Replace("NPC_", "");
        Material ten = Mat(id + "_Ten", k.ten, null, 0.35f);
        Material sac = Mat(id + "_Sac", k.sac, null, 0.25f);
        Material ust = Mat(id + "_Ust", k.ust, k.ustDoku, 0.15f);
        Material ic = Mat(id + "_Ic", k.ic, null, 0.15f);
        Material alt = Mat(id + "_Alt", k.alt, null, 0.2f);
        Material ayk = Mat(id + "_Ayakkabi", k.ayakkabi, null, 0.3f);
        Material tab = Mat(id + "_Taban", k.taban, null, 0.3f);
        Material siyah = Mat("Ortak_Koyu", C(20, 20, 22), null, 0.4f);
        Material beyaz = Mat("Ortak_Serit", C(225, 222, 214), null, 0.2f);

        // Kökün merkezi yerden 1 birim yukarıda: görünümü ayak hizasına indir
        GameObject g = new GameObject("Gorunum");
        g.layer = kok.layer;
        g.transform.SetParent(kok.transform, false);
        g.transform.localPosition = new Vector3(0f, -1f, 0f);
        g.transform.localScale = Vector3.one * k.boy;

        float om = k.omuz;

        // Bacaklar (pivot kalçada)
        Transform bacakL = Pivot("Bacak_L", g.transform, new Vector3(-0.11f, 0.92f, 0f));
        Transform bacakR = Pivot("Bacak_R", g.transform, new Vector3(0.11f, 0.92f, 0f));
        // Her bacak: uyluk + dizde bükülen baldır (diz pivotu kalçanın 0.44 altında)
        Transform dizL = null, dizR = null;
        foreach (Transform b in new[] { bacakL, bacakR })
        {
            Parca(PrimitiveType.Capsule, "Uyluk", b, new Vector3(0, -0.22f, 0), new Vector3(0.18f, 0.25f, 0.18f), alt);
            Transform diz = Pivot("Diz", b, new Vector3(0, -0.44f, 0));
            Parca(PrimitiveType.Capsule, "Baldir", diz, new Vector3(0, -0.2f, 0), new Vector3(0.16f, 0.23f, 0.16f), alt);
            Parca(PrimitiveType.Cube, "Ayakkabi", diz, new Vector3(0, -0.43f, 0.04f), new Vector3(0.15f, 0.08f, 0.27f), ayk);
            Parca(PrimitiveType.Cube, "Taban", diz, new Vector3(0, -0.465f, 0.04f), new Vector3(0.16f, 0.025f, 0.28f), tab);
            if (b == bacakL) dizL = diz; else dizR = diz;
        }

        // Gövde grubu (zıplar / nefes alır): gövde, kollar, kafa
        Transform govde = Pivot("Govde", g.transform, Vector3.zero);
        Parca(PrimitiveType.Cube, "Kalca", govde, new Vector3(0, 0.95f, 0), new Vector3(0.36f * om, 0.16f, 0.22f), alt);
        float govdeGen = (k.kadin ? 0.40f : 0.44f) * om;
        Parca(PrimitiveType.Cube, "Ust", govde, new Vector3(0, 1.24f, 0), new Vector3(govdeGen, 0.56f, 0.25f), ust);
        if (k.uzunPalto)
            Parca(PrimitiveType.Cube, "PaltoEtek", govde, new Vector3(0, 0.82f, 0), new Vector3(govdeGen * 1.02f, 0.42f, 0.27f), ust);
        if (k.acikCeket)
            Parca(PrimitiveType.Cube, "IcGiysi", govde, new Vector3(0, 1.27f, 0.118f), new Vector3(0.15f, 0.5f, 0.02f), ic);
        else
            Parca(PrimitiveType.Cube, "Fermuar", govde, new Vector3(0, 1.24f, 0.127f), new Vector3(0.012f, 0.52f, 0.008f), Mat("Ortak_Fermuar", C(150, 150, 150), null, 0.6f));
        Parca(PrimitiveType.Cube, "Yaka", govde, new Vector3(0, 1.52f, 0), new Vector3(govdeGen * 0.7f, 0.05f, 0.22f), k.acikCeket ? ust : ust);
        Parca(PrimitiveType.Cylinder, "Boyun", govde, new Vector3(0, 1.58f, 0), new Vector3(0.1f, 0.05f, 0.1f), ten);

        if (k.canta)
        {
            Parca(PrimitiveType.Cube, "Canta", govde, new Vector3(0, 1.26f, -0.2f), new Vector3(0.32f, 0.4f, 0.15f), siyah);
            Parca(PrimitiveType.Cube, "AskiL", govde, new Vector3(-0.12f, 1.3f, 0.128f), new Vector3(0.04f, 0.46f, 0.01f), siyah);
            Parca(PrimitiveType.Cube, "AskiR", govde, new Vector3(0.12f, 1.3f, 0.128f), new Vector3(0.04f, 0.46f, 0.01f), siyah);
        }

        // Kollar (pivot omuzda)
        float kolX = govdeGen * 0.5f + 0.07f;
        Transform kolL = Pivot("Kol_L", govde, new Vector3(-kolX, 1.47f, 0f));
        Transform kolR = Pivot("Kol_R", govde, new Vector3(kolX, 1.47f, 0f));
        foreach (Transform kol in new[] { kolL, kolR })
        {
            Transform kolParca = Parca(PrimitiveType.Capsule, "Kol", kol, new Vector3(0, -0.29f, 0), new Vector3(0.13f, 0.31f, 0.13f), ust);
            if (k.cizgiliKol)
            {
                float yan = kol == kolL ? -0.5f : 0.5f;
                Parca(PrimitiveType.Cube, "Serit", kolParca, new Vector3(yan * 0.95f, 0f, 0f), new Vector3(0.08f, 1.9f, 0.35f), beyaz);
            }
            Parca(PrimitiveType.Sphere, "El", kol, new Vector3(0, -0.6f, 0.01f), new Vector3(0.1f, 0.12f, 0.1f), ten);
        }

        // Kafa
        Transform kafa = Pivot("Kafa", govde, new Vector3(0, 1.74f, 0));
        Parca(PrimitiveType.Sphere, "Yuz", kafa, Vector3.zero, new Vector3(0.24f, 0.29f, 0.26f), ten);
        Parca(PrimitiveType.Sphere, "Burun", kafa, new Vector3(0, -0.01f, 0.13f), new Vector3(0.05f, 0.06f, 0.05f), ten);
        // Yüz detayları: göz, kaş, kulak
        Material goz = Mat("Ortak_Goz", C(24, 20, 18), null, 0.7f);
        Parca(PrimitiveType.Sphere, "GozL", kafa, new Vector3(-0.05f, 0.03f, 0.118f), new Vector3(0.028f, 0.034f, 0.02f), goz);
        Parca(PrimitiveType.Sphere, "GozR", kafa, new Vector3(0.05f, 0.03f, 0.118f), new Vector3(0.028f, 0.034f, 0.02f), goz);
        Parca(PrimitiveType.Cube, "KasL", kafa, new Vector3(-0.052f, 0.07f, 0.118f), new Vector3(0.05f, 0.012f, 0.015f), sac);
        Parca(PrimitiveType.Cube, "KasR", kafa, new Vector3(0.052f, 0.07f, 0.118f), new Vector3(0.05f, 0.012f, 0.015f), sac);
        Parca(PrimitiveType.Sphere, "KulakL", kafa, new Vector3(-0.122f, 0f, 0f), new Vector3(0.035f, 0.07f, 0.05f), ten);
        Parca(PrimitiveType.Sphere, "KulakR", kafa, new Vector3(0.122f, 0f, 0f), new Vector3(0.035f, 0.07f, 0.05f), ten);
        Parca(PrimitiveType.Cube, "Agiz", kafa, new Vector3(0, -0.075f, 0.118f), new Vector3(0.05f, 0.01f, 0.01f), Mat("Ortak_Agiz", C(120, 70, 62), null, 0.3f));
        float sh = k.sacHacim;
        Parca(PrimitiveType.Sphere, "Sac", kafa, new Vector3(0, 0.06f, -0.02f), new Vector3(0.27f * sh, 0.21f * sh, 0.29f * sh), sac);
        if (k.uzunSac)
        {
            Parca(PrimitiveType.Sphere, "SacYanL", kafa, new Vector3(-0.1f, -0.06f, -0.03f), new Vector3(0.1f, 0.24f, 0.2f), sac);
            Parca(PrimitiveType.Sphere, "SacYanR", kafa, new Vector3(0.1f, -0.06f, -0.03f), new Vector3(0.1f, 0.24f, 0.2f), sac);
            Parca(PrimitiveType.Sphere, "SacArka", kafa, new Vector3(0, -0.05f, -0.09f), new Vector3(0.24f, 0.25f, 0.12f), sac);
        }
        if (k.sakal)
            Parca(PrimitiveType.Sphere, "Sakal", kafa, new Vector3(0, -0.08f, 0.05f), new Vector3(0.2f, 0.14f, 0.18f), sac);
        if (k.sapka)
        {
            Material sp = Mat(id + "_Sapka", C(48, 44, 40), null, 0.2f);
            Parca(PrimitiveType.Cylinder, "SapkaKenar", kafa, new Vector3(0, 0.1f, 0.01f), new Vector3(0.34f, 0.012f, 0.36f), sp);
            Parca(PrimitiveType.Cylinder, "SapkaTepe", kafa, new Vector3(0, 0.17f, 0f), new Vector3(0.24f, 0.065f, 0.25f), sp);
        }
        if (k.biyik)
            Parca(PrimitiveType.Cube, "Biyik", kafa, new Vector3(0, -0.06f, 0.125f), new Vector3(0.11f, 0.03f, 0.03f), sac);
        if (k.gozluk)
            Parca(PrimitiveType.Cube, "Gozluk", govde, new Vector3(0, 1.43f, 0.13f), new Vector3(0.12f, 0.035f, 0.01f), siyah);

        // Gölge lekesi yok: URP gölgesi zaten düşüyor.
        FigurAnimasyonu anim = g.AddComponent<FigurAnimasyonu>();
        SerializedObject so = new SerializedObject(anim);
        so.FindProperty("bacakSol").objectReferenceValue = bacakL;
        so.FindProperty("bacakSag").objectReferenceValue = bacakR;
        so.FindProperty("kolSol").objectReferenceValue = kolL;
        so.FindProperty("kolSag").objectReferenceValue = kolR;
        so.FindProperty("govde").objectReferenceValue = govde;
        so.FindProperty("kafa").objectReferenceValue = kafa;
        so.FindProperty("dizSol").objectReferenceValue = dizL;
        so.FindProperty("dizSag").objectReferenceValue = dizR;
        so.ApplyModifiedProperties();

        Undo.RegisterCreatedObjectUndo(g, "Figür");
    }

    static Transform Pivot(string ad, Transform parent, Vector3 pos)
    {
        GameObject p = new GameObject(ad);
        p.layer = parent.gameObject.layer;
        p.transform.SetParent(parent, false);
        p.transform.localPosition = pos;
        return p.transform;
    }

    static Transform Parca(PrimitiveType tip, string ad, Transform parent, Vector3 pos, Vector3 olcek, Material m)
    {
        GameObject p = GameObject.CreatePrimitive(tip);
        p.name = ad;
        Object.DestroyImmediate(p.GetComponent<Collider>()); // Fizik ve etkileşimleri etkilemesin
        p.layer = parent.gameObject.layer;
        p.transform.SetParent(parent, false);
        p.transform.localPosition = pos;
        p.transform.localScale = olcek;
        p.GetComponent<MeshRenderer>().sharedMaterial = m;
        return p.transform;
    }

    static Material Mat(string ad, Color renk, Texture2D doku, float parlaklik)
    {
        string yol = Klasor + "/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, yol);
        }
        m.SetColor("_BaseColor", renk);
        m.SetTexture("_BaseMap", doku);
        if (doku != null) m.SetTextureScale("_BaseMap", new Vector2(3f, 3f));
        m.SetFloat("_Smoothness", parlaklik);
        m.SetFloat("_Metallic", 0f);
        EditorUtility.SetDirty(m);
        return m;
    }

    // Ekose (kareli) gömlek dokusu
    static Texture2D Ekose(string ad, Color zemin, Color cizgi, Color koyu)
    {
        string yol = Klasor + "/" + ad + ".asset";
        Texture2D t = AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        if (t != null) return t;

        const int N = 64;
        t = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
        for (int y = 0; y < N; y++)
        for (int x = 0; x < N; x++)
        {
            Color c = zemin;
            bool dx = (x % 32) < 10, dy = (y % 32) < 10;
            if (dx && dy) c = koyu;
            else if (dx || dy) c = Color.Lerp(zemin, koyu, 0.55f);
            if (x % 32 == 20 || y % 32 == 20) c = cizgi;
            if ((x % 32 == 21 || y % 32 == 21)) c = Color.Lerp(c, cizgi, 0.5f);
            t.SetPixel(x, y, c);
        }
        t.Apply();
        AssetDatabase.CreateAsset(t, yol);
        return t;
    }
}
