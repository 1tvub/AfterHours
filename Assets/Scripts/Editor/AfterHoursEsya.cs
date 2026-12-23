using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Editör aracı: taşınabilir kayıtların görünümü.
//  Başlangıç: CD kutusu (ince kutu + parlak disk + tarih etiketi), doğru CD raftaki küçük rafa.
//  Gün 1/2  : müzik kaseti (gövde, etiket, iki makara).
public static class AfterHoursEsya
{
    const string Klasor = "Assets/Art/Karakter/Malzeme";

    public static void BaslangicCDleri()
    {
        GameObject dogru = AfterHoursIcerik.Bul("CD_Dogru");
        GameObject yanlis = AfterHoursIcerik.Bul("CD_Yanlis");
        CD(dogru, "13.12", new Color32(214, 160, 70, 255));
        CD(yanlis, "12.12", new Color32(120, 140, 170, 255));

        // Raf: plak rafının önünde, el hizasında küçük bir raf; doğru CD bunun üstünde
        GameObject raf = AfterHoursIcerik.Bul("Plak_Rafi");
        GameObject eski = GameObject.Find("CD_Rafcik");
        if (eski != null) Object.DestroyImmediate(eski);
        GameObject eskiD = GameObject.Find("CD_Dekorlar");
        if (eskiD != null) Object.DestroyImmediate(eskiD);
        Transform dekorlar = new GameObject("CD_Dekorlar").transform;
        Vector3 rp = raf.transform.position;
        float onZ = rp.z - raf.transform.lossyScale.z * 0.5f - 0.2f;
        GameObject rafcik = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rafcik.name = "CD_Rafcik";
        rafcik.transform.position = new Vector3(rp.x - 0.6f, 1.0f, onZ);
        rafcik.transform.localScale = new Vector3(1.6f, 0.06f, 0.4f);
        rafcik.GetComponent<MeshRenderer>().sharedMaterial = AfterHoursDunya.Malzeme("Ahsap_Koyu", 0.2f);
        for (int i = 0; i < 2; i++)
        {
            GameObject ayak = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ayak.name = "RafAyak";
            Object.DestroyImmediate(ayak.GetComponent<Collider>());
            ayak.transform.SetParent(rafcik.transform, true);
            ayak.transform.position = new Vector3(rp.x - 0.6f + (i == 0 ? -0.7f : 0.7f), 0.5f, onZ);
            ayak.transform.localScale = new Vector3(0.05f / 1.6f, 1.0f / 0.06f, 0.3f / 0.4f);
            ayak.GetComponent<MeshRenderer>().sharedMaterial = rafcik.GetComponent<MeshRenderer>().sharedMaterial;
        }
        dogru.transform.position = new Vector3(rp.x - 0.9f, 1.03f + 0.03f, onZ);
        dogru.transform.rotation = Quaternion.Euler(0f, 8f, 0f);

        // Raftaki diğer CD'ler (dekor)
        for (int i = 0; i < 3; i++)
        {
            GameObject d = Object.Instantiate(yanlis);
            d.name = "CD_Dekor_" + i;
            d.SetActive(true);
            foreach (var c in d.GetComponents<MonoBehaviour>()) Object.DestroyImmediate(c);
            d.transform.SetParent(dekorlar, true);
            d.transform.position = new Vector3(rp.x - 0.4f + i * 0.32f, 1.06f + i * 0.0f, onZ + (i % 2) * 0.04f);
            d.transform.rotation = Quaternion.Euler(0f, -10f + i * 9f, 0f);
            foreach (TextMeshPro t in d.GetComponentsInChildren<TextMeshPro>()) t.text = new[] { "11.12", "10.12", "09.12" }[i];
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        ClaudeKopru.Yaz("CD'ler ve raf hazır");
    }

    public static void Kasetler()
    {
        Kaset(AfterHoursIcerik.Bul("CD_Dogru"), "SON YAYIN\n13.12.2004");
        Kaset(AfterHoursIcerik.Bul("CD_Yanlis"), "SON YAYIN\n13.12.2004");
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        ClaudeKopru.Yaz("Kasetler hazır");
    }

    // ---- CD kutusu ----
    static void CD(GameObject g, string tarih, Color etiketRengi)
    {
        Temizle(g);
        Vector3 boy = new Vector3(0.42f, 0.05f, 0.38f);
        g.transform.localScale = boy;
        g.GetComponent<MeshRenderer>().sharedMaterial = M("CD_Kutu", new Color32(34, 36, 40, 255), 0.85f, 0f);
        Parca(g, PrimitiveType.Cylinder, "Disk", new Vector3(0f, 0.53f, 0f), new Vector3(0.33f, 0.004f, 0.33f), boy, M("CD_Disk", new Color32(205, 210, 220, 255), 0.95f, 0.8f));
        Parca(g, PrimitiveType.Cylinder, "Etiket", new Vector3(0f, 0.6f, 0f), new Vector3(0.24f, 0.003f, 0.24f), boy, M("CD_Etiket_" + tarih.Replace(".", ""), etiketRengi, 0.3f, 0f));
        Yazi(g, tarih, new Vector3(0f, 0.75f, 0f), boy, 0.11f, new Color32(30, 24, 18, 255));
    }

    // ---- Kaset ----
    public static void Kaset(GameObject g, string etiket)
    {
        if (g == null) return;
        Temizle(g);
        Vector3 boy = new Vector3(0.40f, 0.07f, 0.26f);
        g.transform.localScale = boy;
        g.GetComponent<MeshRenderer>().sharedMaterial = M("Kaset_Govde", new Color32(28, 26, 26, 255), 0.6f, 0f);
        Parca(g, PrimitiveType.Cube, "Etiket", new Vector3(0f, 0.52f, 0.02f), new Vector3(0.34f, 0.004f, 0.17f), boy, M("Kaset_Etiket", new Color32(232, 222, 196, 255), 0.2f, 0f));
        Parca(g, PrimitiveType.Cube, "Pencere", new Vector3(0f, 0.55f, -0.005f), new Vector3(0.17f, 0.004f, 0.05f), boy, M("Kaset_Pencere", new Color32(60, 52, 44, 255), 0.9f, 0f));
        foreach (float x in new[] { -0.055f, 0.055f })
            Parca(g, PrimitiveType.Cylinder, "Makara", new Vector3(x, 0.58f, -0.005f), new Vector3(0.04f, 0.003f, 0.04f), boy, M("Kaset_Makara", new Color32(235, 235, 235, 255), 0.5f, 0f));
        Parca(g, PrimitiveType.Cube, "Serit", new Vector3(0f, 0.53f, 0.075f), new Vector3(0.34f, 0.004f, 0.02f), boy, M("Kaset_Serit", new Color32(196, 90, 60, 255), 0.2f, 0f));
        Yazi(g, etiket, new Vector3(0f, 0.6f, 0.05f), boy, 0.045f, new Color32(40, 30, 24, 255));
    }

    static void Temizle(GameObject g)
    {
        for (int i = g.transform.childCount - 1; i >= 0; i--)
        {
            Transform c = g.transform.GetChild(i);
            if (c.name == "Disk" || c.name == "Etiket" || c.name == "Delik" || c.name == "Pencere" || c.name == "Makara" || c.name == "Serit" || c.name == "Yazi")
                Object.DestroyImmediate(c.gameObject);
        }
    }

    // Ebeveyn ölçeği eşit olmadığı için çocukların dünya boyutunu korumak üzere ölçeği bölüyoruz
    static void Parca(GameObject g, PrimitiveType tip, string ad, Vector3 yerelKonum, Vector3 dunyaBoyut, Vector3 ebeveyn, Material m)
    {
        GameObject p = GameObject.CreatePrimitive(tip);
        p.name = ad;
        Object.DestroyImmediate(p.GetComponent<Collider>());
        p.transform.SetParent(g.transform, false);
        p.transform.localPosition = yerelKonum;
        float yukseklik = tip == PrimitiveType.Cylinder ? dunyaBoyut.y * 0.5f : dunyaBoyut.y; // silindir 2 birim boyunda
        p.transform.localScale = new Vector3(dunyaBoyut.x / ebeveyn.x, yukseklik / ebeveyn.y, dunyaBoyut.z / ebeveyn.z);
        p.GetComponent<MeshRenderer>().sharedMaterial = m;
    }

    static void Yazi(GameObject g, string metin, Vector3 yerelKonum, Vector3 ebeveyn, float punto, Color renk)
    {
        GameObject t = new GameObject("Yazi");
        t.transform.SetParent(g.transform, false);
        t.transform.localPosition = yerelKonum;
        t.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        // Yazı yatay düzlemde: yerel X ve Z ebeveyn ölçeğinden etkilenir
        t.transform.localScale = new Vector3(1f / ebeveyn.x, 1f / ebeveyn.z, 1f / ebeveyn.y);
        TextMeshPro tm = t.AddComponent<TextMeshPro>();
        tm.text = metin; tm.fontSize = punto * 10f; tm.color = renk;
        tm.alignment = TextAlignmentOptions.Center;
        tm.rectTransform.sizeDelta = new Vector2(0.34f, 0.14f);
        tm.textWrappingMode = TextWrappingModes.NoWrap;
        TMP_FontAsset f = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/BarlowCondensed-Bold SDF.asset");
        if (f != null) tm.font = f;
    }

    static Material M(string ad, Color renk, float parlak, float metal)
    {
        string yol = Klasor + "/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, yol); }
        m.SetColor("_BaseColor", renk);
        m.SetFloat("_Smoothness", parlak);
        m.SetFloat("_Metallic", metal);
        EditorUtility.SetDirty(m);
        return m;
    }
}
