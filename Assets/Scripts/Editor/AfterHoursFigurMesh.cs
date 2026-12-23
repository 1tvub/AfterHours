using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Figürlerin gövde/kol/bacak/kafa/saç/kıyafet yüzeyleri: kesit halkalarından örülen yumuşak modeller.
// Bir halka = yükseklik + genişlik + derinlik + merkez kayması. Aynı halkalardan kısmi yüzey de
// (iç gömlek, yaka, askı, sakal) çıkarılır; böylece kıyafet katmanları gövdeye tam oturur.
public static partial class AfterHoursKarakter
{
    struct H { public float y, x, z, oz, ox; public H(float y, float x, float z, float oz = 0f, float ox = 0f) { this.y = y; this.x = x; this.z = z; this.oz = oz; this.ox = ox; } }

    const int Dilim = 24;
    static string kimlikOnEki;

    static Transform Yuzey(string ad, Transform parent, Material m, H[] h, float us = 2.3f, float a0 = 0f, float a1 = 360f, float pay = 0f, bool kapak = true)
    {
        bool tam = a1 - a0 >= 359.9f;
        int n = tam ? Dilim : Mathf.Max(3, Mathf.CeilToInt(Dilim * (a1 - a0) / 360f * 1.5f));
        var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();

        // Halkaları yumuşat: ara halkalar (Catmull-Rom)
        var r = new List<H>();
        for (int i = 0; i < h.Length - 1; i++)
        {
            H p0 = h[Mathf.Max(0, i - 1)], p1 = h[i], p2 = h[i + 1], p3 = h[Mathf.Min(h.Length - 1, i + 2)];
            int alt = Mathf.Abs(p2.y - p1.y) < 0.02f ? 1 : 3;
            for (int j = 0; j < alt; j++)
            {
                float q = j / (float)alt;
                r.Add(new H(CR(p0.y, p1.y, p2.y, p3.y, q), Mathf.Max(0.002f, CR(p0.x, p1.x, p2.x, p3.x, q)), Mathf.Max(0.002f, CR(p0.z, p1.z, p2.z, p3.z, q)),
                    CR(p0.oz, p1.oz, p2.oz, p3.oz, q), CR(p0.ox, p1.ox, p2.ox, p3.ox, q)));
            }
        }
        r.Add(h[h.Length - 1]);

        for (int i = 0; i < r.Count; i++)
            for (int j = 0; j <= n; j++)
            {
                float a = (a0 + (a1 - a0) * j / n) * Mathf.Deg2Rad;
                float sn = Mathf.Sin(a), cs = Mathf.Cos(a), e = 2f / us;
                float x = Mathf.Sign(sn) * Mathf.Pow(Mathf.Abs(sn), e) * (r[i].x + pay) + r[i].ox;
                float z = Mathf.Sign(cs) * Mathf.Pow(Mathf.Abs(cs), e) * (r[i].z + pay) + r[i].oz;
                v.Add(new Vector3(x, r[i].y, z));
                uv.Add(new Vector2((a0 + (a1 - a0) * j / n) / 360f * 1.6f, r[i].y * 1.1f));
            }
        int s = n + 1;
        for (int i = 0; i < r.Count - 1; i++)
            for (int j = 0; j < n; j++)
            {
                int A = i * s + j, B = A + 1, C = A + s, D = C + 1;
                t.AddRange(new[] { A, B, D, A, D, C });
            }
        int yan = v.Count;
        if (tam && kapak)
        {
            for (int uc = 0; uc < 2; uc++)
            {
                H q = uc == 0 ? r[0] : r[r.Count - 1];
                int ilk = uc == 0 ? 0 : (r.Count - 1) * s, m0 = v.Count;
                v.Add(new Vector3(q.ox, q.y, q.oz)); uv.Add(Vector2.zero);
                for (int j = 0; j <= n; j++) { v.Add(v[ilk + j]); uv.Add(uv[ilk + j]); }
                for (int j = 0; j < n; j++)
                    if (uc == 0) t.AddRange(new[] { m0, m0 + 2 + j, m0 + 1 + j });
                    else t.AddRange(new[] { m0, m0 + 1 + j, m0 + 2 + j });
            }
        }

        string yol = Klasor + "/Mesh/" + kimlikOnEki + "_" + ad + ".asset";
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(yol);
        bool yeni = mesh == null;
        if (yeni) mesh = new Mesh(); else mesh.Clear();
        mesh.name = kimlikOnEki + "_" + ad;
        mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetTriangles(t, 0);
        mesh.RecalculateNormals();
        if (tam)
        {
            Vector3[] nr = mesh.normals; // dikiş izini kapat
            for (int i = 0; i < r.Count; i++) { Vector3 o = (nr[i * s] + nr[i * s + n]).normalized; nr[i * s] = nr[i * s + n] = o; }
            mesh.normals = nr;
        }
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        if (yeni) AssetDatabase.CreateAsset(mesh, yol); else EditorUtility.SetDirty(mesh);

        GameObject go = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        go.GetComponent<MeshRenderer>().sharedMaterial = m;
        return go.transform;
    }

    static float CR(float a, float b, float c, float d, float t)
    {
        // Taşmayı önlemek için gerilimi düşük tutulmuş Catmull-Rom
        float m1 = (c - a) * 0.32f, m2 = (d - b) * 0.32f, t2 = t * t, t3 = t2 * t;
        return (2 * t3 - 3 * t2 + 1) * b + (t3 - 2 * t2 + t) * m1 + (-2 * t3 + 3 * t2) * c + (t3 - t2) * m2;
    }

    static H[] Olcekle(H[] h, float sx, float sz, float dy = 0f)
    {
        H[] o = new H[h.Length];
        for (int i = 0; i < h.Length; i++) o[i] = new H(h[i].y + dy, h[i].x * sx, h[i].z * sz, h[i].oz * sz, h[i].ox * sx);
        return o;
    }

    static void FigurYuzeyleri(string id, Transform g, Kiyafet k, Material ten, Material sac, Material ust, Material ic, Material alt, Material ayk, Material tab, Material siyah, Material beyaz,
        out Transform bacakL, out Transform bacakR, out Transform dizL, out Transform dizR, out Transform govde, out Transform kolL, out Transform kolR, out Transform kafa)
    {
        Directory.CreateDirectory(Klasor + "/Mesh");
        kimlikOnEki = id;
        float om = k.omuz;
        Material ustKoyu = Mat(id + "_UstKoyu", k.ustDoku != null ? C(58, 46, 30) : k.ust * 0.62f, null, 0.15f);
        Material altKoyu = Mat(id + "_AltKoyu", k.alt * 0.7f, null, 0.2f);
        Material kemer = Mat("Ortak_Kemer", C(52, 34, 22), null, 0.45f);
        Material metal = Mat("Ortak_Toka", C(186, 160, 104), null, 0.8f);

        // ---- Bacaklar ----
        H[] uyluk = { new H(-0.47f, 0.055f, 0.058f), new H(-0.44f, 0.068f, 0.072f), new H(-0.2f, 0.082f, 0.09f), new H(0f, 0.094f, 0.104f), new H(0.05f, 0.075f, 0.09f) };
        H[] baldir = { new H(-0.425f, 0.070f, 0.080f, 0.006f), new H(-0.40f, 0.068f, 0.076f, 0.004f), new H(-0.3f, 0.060f, 0.066f), new H(-0.14f, 0.068f, 0.075f, -0.008f), new H(0f, 0.067f, 0.071f), new H(0.035f, 0.045f, 0.05f) };
        H[] ayakkabi = { new H(-0.455f, 0.062f, 0.138f, 0.05f), new H(-0.43f, 0.062f, 0.136f, 0.048f), new H(-0.405f, 0.055f, 0.10f, 0.022f), new H(-0.375f, 0.050f, 0.062f, 0f) };
        H[] taban = { new H(-0.482f, 0.064f, 0.142f, 0.05f), new H(-0.455f, 0.067f, 0.146f, 0.05f) };
        bacakL = Pivot("Bacak_L", g, new Vector3(-0.098f, 0.92f, 0f));
        bacakR = Pivot("Bacak_R", g, new Vector3(0.098f, 0.92f, 0f));
        dizL = dizR = null;
        foreach (Transform b in new[] { bacakL, bacakR })
        {
            Yuzey("Uyluk", b, alt, uyluk);
            Transform diz = Pivot("Diz", b, new Vector3(0, -0.44f, 0));
            Yuzey("Baldir", diz, alt, baldir);
            Yuzey("Paca", diz, altKoyu, new[] { new H(-0.43f, 0.0725f, 0.0825f, 0.006f), new H(-0.405f, 0.0715f, 0.0805f, 0.005f) }, kapak: false);
            Yuzey("Ayakkabi", diz, ayk, ayakkabi, 2.6f);
            Yuzey("Taban", diz, tab, taban, 2.6f);
            Parca(PrimitiveType.Cube, "Bagcik", diz, new Vector3(0, -0.392f, 0.082f), new Vector3(0.05f, 0.012f, 0.05f), tab).localRotation = Quaternion.Euler(24f, 0, 0);
            if (b == bacakL) dizL = diz; else dizR = diz;
        }

        // ---- Gövde ----
        govde = Pivot("Govde", g, Vector3.zero);
        float gx = (k.kadin ? 0.90f : 1f) * om;
        H[] kalca = { new H(0.84f, 0.150f * gx, 0.108f), new H(0.90f, 0.176f * gx, 0.122f), new H(1.0f, 0.170f * gx, 0.118f) };
        Yuzey("Kalca", govde, alt, kalca, 2.5f);
        float bel = k.kadin ? 0.158f : 0.180f;
        H[] beden =
        {
            new H(0.905f, 0.192f * gx, 0.134f), new H(0.94f, 0.194f * gx, 0.136f), new H(1.08f, bel * gx, 0.124f), new H(1.26f, 0.206f * gx, 0.140f, 0.004f),
            new H(1.38f, 0.214f * gx, 0.136f), new H(1.455f, 0.196f * gx, 0.118f), new H(1.51f, 0.135f * gx, 0.092f), new H(1.55f, 0.074f, 0.070f)
        };
        Yuzey("Ust", govde, ust, beden, 2.5f);
        Yuzey("EtekBandi", govde, ustKoyu, new[] { new H(0.898f, 0.194f * gx, 0.136f), new H(0.935f, 0.196f * gx, 0.138f) }, 2.5f, pay: 0.002f, kapak: false);
        if (k.acikCeket)
        {
            H[] on = { beden[1], beden[2], beden[3], beden[4], beden[5], beden[6] };
            Yuzey("IcGiysi", govde, ic, on, 2.5f, -21f, 21f, 0.004f);
            Yuzey("KenarL", govde, ustKoyu, on, 2.5f, -27f, -20f, 0.011f);
            Yuzey("KenarR", govde, ustKoyu, on, 2.5f, 20f, 27f, 0.011f);
            Yuzey("KemerOn", govde, kemer, new[] { new H(0.925f, 0.192f * gx, 0.134f), new H(0.965f, 0.190f * gx, 0.133f) }, 2.5f, -21f, 21f, 0.008f);
            Parca(PrimitiveType.Cube, "Toka", govde, new Vector3(0, 0.945f, 0.146f), new Vector3(0.05f, 0.034f, 0.012f), metal);
        }
        else
        {
            Yuzey("Fermuar", govde, Mat("Ortak_Fermuar", C(170, 170, 172), null, 0.6f), new[] { beden[1], beden[2], beden[3], beden[4], beden[5] }, 2.5f, -2.2f, 2.2f, 0.005f);
        }
        // Cepler
        foreach (float yon in new[] { -1f, 1f })
            Yuzey(yon < 0 ? "CepL" : "CepR", govde, ustKoyu, new[] { new H(1.0f, 0.182f * gx, 0.128f), new H(1.012f, 0.18f * gx, 0.128f) }, 2.5f, yon * 44f - 13f, yon * 44f + 13f, 0.006f);
        // Yaka: boynu saran kalkık bant, önü açık
        Yuzey("Yaka", govde, k.acikCeket ? ust : ustKoyu, new[] { new H(1.49f, 0.135f * gx, 0.098f, -0.004f), new H(1.53f, 0.100f, 0.086f, -0.004f), new H(1.575f, 0.090f, 0.082f, -0.008f) }, 2.2f, k.acikCeket ? 26f : 8f, k.acikCeket ? 334f : 352f, 0.006f);
        Yuzey("Boyun", govde, ten, new[] { new H(1.47f, 0.066f, 0.062f), new H(1.56f, 0.054f, 0.056f, 0.004f), new H(1.64f, 0.054f, 0.058f, 0.01f) });

        if (k.uzunPalto)
        {
            H[] etek = { new H(0.56f, 0.236f * gx, 0.196f), new H(0.7f, 0.222f * gx, 0.178f), new H(0.86f, 0.202f * gx, 0.152f), new H(1.0f, 0.190f * gx, 0.134f) };
            Yuzey("PaltoEtek", govde, ust, etek, 2.4f, 9f, 351f, 0.006f);
            Yuzey("PaltoIc", govde, ustKoyu, new[] { etek[3], etek[2], etek[1], etek[0] }, 2.4f, 9f, 351f, 0.001f); // ters örgü: iç yüz
            Yuzey("PaltoKemer", govde, kemer, new[] { new H(1.05f, 0.186f * gx, 0.129f), new H(1.095f, 0.184f * gx, 0.128f) }, 2.5f, pay: 0.012f, kapak: false);
            Yuzey("Atki", govde, Mat(id + "_Atki", C(122, 38, 32), null, 0.1f), new[] { new H(1.505f, 0.108f, 0.098f, 0.006f), new H(1.55f, 0.104f, 0.102f, 0.012f), new H(1.60f, 0.082f, 0.084f, 0.01f) });
            Parca(PrimitiveType.Cube, "AtkiUc", govde, new Vector3(0.045f, 1.38f, 0.147f), new Vector3(0.06f, 0.26f, 0.018f), Mat(id + "_Atki", C(122, 38, 32), null, 0.1f)).localRotation = Quaternion.Euler(-4f, 0f, 5f);
        }

        if (k.canta)
        {
            Material cm = Mat(id + "_Canta", C(150, 62, 40), null, 0.2f);
            Material cmk = Mat(id + "_CantaKoyu", C(88, 36, 26), null, 0.2f);
            Yuzey("Canta", govde, cm, new[] { new H(1.02f, 0.13f, 0.055f, -0.215f), new H(1.06f, 0.145f, 0.075f, -0.215f), new H(1.3f, 0.145f, 0.078f, -0.215f), new H(1.43f, 0.125f, 0.065f, -0.205f), new H(1.47f, 0.08f, 0.04f, -0.195f) }, 3.6f);
            Yuzey("CantaCep", govde, cmk, new[] { new H(1.07f, 0.10f, 0.03f, -0.285f), new H(1.22f, 0.10f, 0.032f, -0.285f), new H(1.235f, 0.09f, 0.02f, -0.28f) }, 3.6f);
            foreach (float yon in new[] { -1f, 1f })
                Yuzey(yon < 0 ? "AskiL" : "AskiR", govde, cmk, new[] { beden[2], beden[3], beden[4], beden[5] }, 2.5f, yon * 38f - 5f, yon * 38f + 5f, 0.013f);
        }

        // ---- Kollar ----
        float kolX = 0.216f * gx + 0.014f;
        H[] kol = { new H(-0.50f, 0.046f, 0.050f, 0.045f), new H(-0.45f, 0.052f, 0.056f, 0.038f), new H(-0.27f, 0.059f, 0.064f, 0.004f), new H(-0.10f, 0.066f, 0.076f), new H(-0.035f, 0.063f, 0.074f), new H(0.002f, 0.052f, 0.063f), new H(0.022f, 0.032f, 0.040f), new H(0.030f, 0.008f, 0.01f) };
        H[] manset = { new H(-0.515f, 0.052f, 0.056f, 0.047f), new H(-0.475f, 0.054f, 0.058f, 0.043f) };
        H[] el = { new H(-0.655f, 0.012f, 0.022f, 0.066f), new H(-0.63f, 0.024f, 0.040f, 0.064f), new H(-0.575f, 0.028f, 0.046f, 0.056f), new H(-0.53f, 0.024f, 0.034f, 0.05f), new H(-0.495f, 0.024f, 0.030f, 0.046f) };
        kolL = Pivot("Kol_L", govde, new Vector3(-kolX, 1.43f, 0f));
        kolR = Pivot("Kol_R", govde, new Vector3(kolX, 1.43f, 0f));
        foreach (Transform kl in new[] { kolL, kolR })
        {
            float dis = kl == kolL ? 270f : 90f;
            Yuzey("Kol", kl, ust, kol);
            Yuzey("Manset", kl, ustKoyu, manset);
            Yuzey("El", kl, ten, el, 2.6f);
            Transform bp = Parca(PrimitiveType.Capsule, "Basparmak", kl, new Vector3(kl == kolL ? 0.018f : -0.018f, -0.565f, 0.094f), new Vector3(0.024f, 0.036f, 0.024f), ten);
            bp.localRotation = Quaternion.Euler(-28f, 0, 0);
            if (k.cizgiliKol)
                Yuzey(kl == kolL ? "SeritL" : "SeritR", kl, beyaz, new[] { kol[1], kol[2], kol[3], kol[4] }, 2.3f, dis - 13f, dis + 13f, 0.004f);
        }

        // ---- Kafa ----
        kafa = Pivot("Kafa", govde, new Vector3(0, 1.74f, 0.006f));
        kafa.localScale = Vector3.one * 1.13f;
        float yuzGen = k.kadin ? 0.94f : 1f;
        H[] bas =
        {
            new H(-0.150f, 0.030f * yuzGen, 0.034f, 0.046f), new H(-0.136f, 0.056f * yuzGen, 0.062f, 0.036f), new H(-0.095f, 0.083f * yuzGen, 0.090f, 0.020f), new H(-0.03f, 0.101f * yuzGen, 0.112f, 0.006f),
            new H(0.045f, 0.106f * yuzGen, 0.121f), new H(0.10f, 0.094f * yuzGen, 0.108f, -0.004f), new H(0.140f, 0.058f * yuzGen, 0.070f, -0.008f), new H(0.152f, 0.012f, 0.016f, -0.008f)
        };
        Yuzey("Yuz", kafa, ten, bas, 2.15f);
        Material tenKoyu = Mat(id + "_TenKoyu", k.ten * 0.86f, null, 0.3f);
        Yuzey("Burun", kafa, tenKoyu, new[] { new H(-0.042f, 0.012f, 0.008f, 0.118f), new H(-0.032f, 0.020f, 0.020f, 0.122f), new H(-0.012f, 0.013f, 0.018f, 0.118f), new H(0.032f, 0.009f, 0.010f, 0.114f) });
        Material akMat = Mat("Ortak_GozAk", C(236, 230, 220), null, 0.6f), goz = Mat("Ortak_Goz", C(24, 18, 16), null, 0.8f);
        foreach (float yon in new[] { -1f, 1f })
        {
            string y = yon < 0 ? "L" : "R";
            Transform ak = Parca(PrimitiveType.Sphere, "GozAk" + y, kafa, new Vector3(yon * 0.042f * yuzGen, 0.012f, 0.1045f), new Vector3(0.038f, 0.023f, 0.02f), akMat);
            ak.localRotation = Quaternion.Euler(0, yon * 18f, 0);
            Parca(PrimitiveType.Sphere, "Goz" + y, kafa, new Vector3(yon * 0.041f * yuzGen, 0.012f, 0.1125f), new Vector3(0.019f, 0.021f, 0.01f), goz);
            Transform kas = Parca(PrimitiveType.Capsule, "Kas" + y, kafa, new Vector3(yon * 0.043f * yuzGen, 0.042f, 0.113f), new Vector3(0.011f, 0.024f, 0.012f), sac);
            kas.localRotation = Quaternion.Euler(0f, yon * 16f, 90f + yon * (k.sapka ? 14f : -7f));
            Transform kulak = Parca(PrimitiveType.Sphere, "Kulak" + y, kafa, new Vector3(yon * 0.104f * yuzGen, -0.008f, -0.006f), new Vector3(0.022f, 0.056f, 0.036f), tenKoyu);
            kulak.localRotation = Quaternion.Euler(0, 0, yon * 8f);
        }
        Transform agiz = Parca(PrimitiveType.Capsule, "Agiz", kafa, new Vector3(0, -0.082f, 0.108f), new Vector3(0.009f, 0.02f, 0.01f), Mat("Ortak_Agiz", C(134, 72, 62), null, 0.3f));
        agiz.localRotation = Quaternion.Euler(0, 0, 90f);

        SacKur(k, kafa, sac, bas, id);
    }

    static void SacKur(Kiyafet k, Transform kafa, Material sac, H[] bas, string id)
    {
        Material sacAcik = Mat(id + "_SacAcik", Color.Lerp(k.sac, Color.white, 0.05f), null, 0.08f);
        float hacim = (k.sacHacim - 0.8f) * 0.04f + 0.008f;

        if (k.sakal)
            Yuzey("Sakal", kafa, Mat(id + "_Sakal", Color.Lerp(k.sac, k.ten, 0.22f), null, 0.1f), new[] { new H(-0.158f, 0.030f, 0.036f, 0.046f), bas[1], bas[2], new H(-0.045f, 0.099f, 0.109f, 0.008f) }, 2.15f, -88f, 88f, 0.006f);

        if (k.sapka)
        {
            Material sp = Mat(id + "_Sapka", C(58, 50, 42), null, 0.15f), bant = Mat(id + "_SapkaBant", C(22, 19, 18), null, 0.4f);
            Yuzey("SapkaKenar", kafa, sp, new[] { new H(0.066f, 0.150f, 0.160f, 0.004f), new H(0.070f, 0.205f, 0.225f, 0.008f), new H(0.080f, 0.206f, 0.226f, 0.008f), new H(0.086f, 0.130f, 0.142f) }, 2f);
            Yuzey("SapkaTepe", kafa, sp, new[] { new H(0.08f, 0.121f, 0.134f), new H(0.14f, 0.116f, 0.130f), new H(0.195f, 0.102f, 0.120f), new H(0.212f, 0.080f, 0.100f), new H(0.200f, 0.030f, 0.070f) }, 2.2f);
            Yuzey("SapkaBant", kafa, bant, new[] { new H(0.084f, 0.123f, 0.136f), new H(0.116f, 0.120f, 0.133f) }, 2.2f, pay: 0.004f, kapak: false);
            Yuzey("SacYan", kafa, sac, new[] { new H(-0.06f, 0.092f, 0.10f), new H(0f, 0.105f, 0.117f), new H(0.08f, 0.106f, 0.118f) }, 2.15f, 74f, 286f, 0.008f);
            return;
        }

        // Tepe + yanlar + ense: alın açık kalır
        Yuzey("SacTepe", kafa, sac, new[] { new H(0.074f, 0.104f, 0.118f), new H(0.112f, 0.101f, 0.114f, -0.002f), new H(0.148f, 0.083f, 0.095f, -0.006f), new H(0.175f, 0.050f, 0.060f, -0.010f), new H(0.186f, 0.008f, 0.01f, -0.010f) }, 2.15f, pay: hacim);
        float asagi = k.uzunSac ? -0.235f : -0.075f;
        float yanAci = k.uzunSac ? 58f : 76f;
        H[] arka = k.uzunSac
            ? new[] { new H(asagi, 0.060f, 0.050f, -0.030f), new H(-0.19f, 0.094f, 0.084f, -0.022f), new H(-0.08f, 0.112f, 0.112f, -0.008f), new H(0.02f, 0.108f, 0.120f), new H(0.09f, 0.100f, 0.114f) }
            : new[] { new H(asagi, 0.080f, 0.092f, -0.006f), new H(-0.02f, 0.101f, 0.113f, -0.002f), new H(0.045f, 0.105f, 0.120f), new H(0.09f, 0.100f, 0.114f) };
        Yuzey("SacArka", kafa, sac, arka, 2.15f, yanAci, 360f - yanAci, hacim);

        // Tutamlar: kâkül ve üstte dağınık bukleler
        System.Random r = new System.Random(id.GetHashCode() & 0xffff);
        Yuzey("Kakul", kafa, sac, new[] { new H(k.kadin ? 0.058f : 0.066f, 0.105f, 0.120f), new H(0.088f, 0.103f, 0.118f), new H(0.112f, 0.092f, 0.106f, -0.004f) }, 2.15f, k.biyik ? -30f : -66f, k.biyik ? 66f : 34f, hacim + 0.005f);
        int tutam = k.biyik ? 6 : 11;
        for (int i = 0; i < tutam; i++)
        {
            float a = i < 6 ? Mathf.Lerp(-58f, 58f, i / 5f) : (float)r.NextDouble() * 360f;
            float yuk = i < 6 ? 0.088f + (float)r.NextDouble() * 0.012f : 0.125f + (float)r.NextDouble() * 0.03f;
            float ic = i < 6 ? 0.92f : 0.66f;
            float sn = Mathf.Sin(a * Mathf.Deg2Rad), cs = Mathf.Cos(a * Mathf.Deg2Rad);
            Transform t = Parca(PrimitiveType.Sphere, "Tutam", kafa, new Vector3(sn * (0.099f + hacim) * ic, yuk, cs * (0.112f + hacim) * ic - 0.004f),
                (i < 6 ? new Vector3(0.050f, 0.024f, 0.072f) : new Vector3(0.082f, 0.034f, 0.105f)) * (k.biyik ? 0.8f : 0.9f + hacim * 8f), i % 3 == 0 ? sacAcik : sac);
            t.localRotation = Quaternion.Euler(i < 6 ? 38f : -12f, a + (float)r.NextDouble() * 30f - 15f, (float)r.NextDouble() * 24f - 12f);
        }
        if (k.kadin)
            foreach (float yon in new[] { -1f, 1f })
            {
                Transform t = Parca(PrimitiveType.Capsule, "Percem", kafa, new Vector3(yon * 0.092f, 0.0f, 0.072f), new Vector3(0.03f, 0.085f, 0.045f), sac);
                t.localRotation = Quaternion.Euler(6f, 0f, yon * 4f);
            }

        if (k.biyik)
            foreach (float yon in new[] { -1f, 1f })
            {
                Transform t = Parca(PrimitiveType.Capsule, "Biyik", kafa, new Vector3(yon * 0.021f, -0.062f, 0.119f), new Vector3(0.022f, 0.027f, 0.02f), sac);
                t.localRotation = Quaternion.Euler(0f, yon * 14f, 90f - yon * 16f);
            }
        if (k.gozluk)
        {
            Material cer = Mat("Ortak_Koyu", C(20, 20, 22), null, 0.4f), cam = Mat("Ortak_GozlukCam", C(196, 206, 206), null, 0.9f);
            foreach (float yon in new[] { -1f, 1f })
            {
                Transform c = Parca(PrimitiveType.Cylinder, "GozlukCerceve", kafa, new Vector3(yon * 0.043f, 0.008f, 0.121f), new Vector3(0.060f, 0.003f, 0.046f), cer);
                c.localRotation = Quaternion.Euler(90f, 0, 0);
                Transform c2 = Parca(PrimitiveType.Cylinder, "GozlukCam", kafa, new Vector3(yon * 0.043f, 0.008f, 0.1235f), new Vector3(0.048f, 0.002f, 0.035f), cam);
                c2.localRotation = Quaternion.Euler(90f, 0, 0);
                Parca(PrimitiveType.Cube, "GozlukSap", kafa, new Vector3(yon * 0.098f, 0.012f, 0.062f), new Vector3(0.005f, 0.006f, 0.118f), cer);
            }
            Parca(PrimitiveType.Cube, "GozlukKopru", kafa, new Vector3(0, 0.012f, 0.122f), new Vector3(0.03f, 0.005f, 0.005f), cer);
        }
    }

    // Kontrol: figürleri yan yana dizip Temp/vitrin.png'ye çeker (sahne kaydedilmez)
    public static void Vitrin()
    {
        Transform kok = new GameObject("VitrinGecici").transform;
        kok.position = new Vector3(0, 60, 0);
        string[] adlar = { "Player", "NPC_DJ", "NPC_Teknisyen", "NPC_Kurye", "NPC_Sabotajci" };
        for (int i = 0; i < adlar.Length; i++)
        {
            GameObject n = AfterHoursIcerik.Bul(adlar[i]);
            if (n == null) continue;
            for (int arka = 0; arka < 2; arka++)
            {
                GameObject c = Object.Instantiate(n.transform.Find("Gorunum").gameObject, kok);
                c.transform.localPosition = new Vector3(i * 1.05f, arka == 0 ? 0f : -2.3f, 0f);
                c.transform.localRotation = Quaternion.Euler(0, arka == 0 ? 160f : 20f, 0);
            }
        }
        Camera cam = new GameObject("VitrinKamera").AddComponent<Camera>();
        cam.transform.SetParent(kok, false);
        cam.transform.localPosition = new Vector3(2.1f, 5.2f, -7.5f);
        cam.transform.localRotation = Quaternion.Euler(30f, 0, 0);
        cam.orthographic = true; cam.orthographicSize = 2.2f;
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.28f, 0.23f, 0.19f);
        RenderTexture rt = new RenderTexture(1500, 1150, 24) { antiAliasing = 4 };
        cam.targetTexture = rt; cam.Render();
        RenderTexture.active = rt;
        Texture2D t = new Texture2D(1500, 1150, TextureFormat.RGB24, false);
        t.ReadPixels(new Rect(0, 0, 1500, 1150), 0, 0); t.Apply();
        File.WriteAllBytes("Temp/vitrin.png", t.EncodeToPNG());
        RenderTexture.active = null;
        Object.DestroyImmediate(kok.gameObject);
        Object.DestroyImmediate(rt);
        ClaudeKopru.Yaz("vitrin");
    }

    // Üç bölümde de figürleri yenile
    public static void TumSahneler()
    {
        foreach (string sahne in new[] { "Level_SonYayin", "Level_Sabotaj", "Level_Kostebek" })
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/" + sahne + ".unity");
            FigurleriKur();
            UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        }
    }
}
