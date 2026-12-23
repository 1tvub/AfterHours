using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editör aracı: Karakter tasarımlarına (Assets/Art/Karakter/TASARIM_*.png) göre renklendirilmiş
// diorama figürleri kurar. Kapsüller gizlenir; NavMesh, çarpışma ve scriptler aynen kalır.
public static partial class AfterHoursKarakter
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
        Material sac = Mat(id + "_Sac", k.sac, null, 0.08f);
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

        // Yüzeyler AfterHoursFigurMesh.cs'te üretilir; pivotlar animasyon için aynı kalır.
        Transform bacakL, bacakR, dizL, dizR, govde, kolL, kolR, kafa;
        FigurYuzeyleri(id, g.transform, k, ten, sac, ust, ic, alt, ayk, tab, siyah, beyaz,
            out bacakL, out bacakR, out dizL, out dizR, out govde, out kolL, out kolR, out kafa);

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
