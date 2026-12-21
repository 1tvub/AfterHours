using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editör aracı: Pasajın yüzeylerine doku kaplar (zemin karosu, sıva, ahşap, CD rafı, tabelalar, afiş).
// Geometri ve NavMesh değişmez; sadece malzemeler ve birkaç ince tabela eklenir.
public static class AfterHoursDunya
{
    const string Doku = "Assets/Art/Doku/";
    const string Mat = "Assets/Art/Doku/Malzeme/";

    [MenuItem("AfterHours/v3/9 · Pasaj dokuları")]
    public static void Kur()
    {
        System.IO.Directory.CreateDirectory(Mat);

        Uygula("Zemin", Malzeme("Zemin_Karo", 0.35f), new Vector2(6f, 4f));
        Aynala("Afis_SonGece"); Aynala("Tabela_MuzikDunyasi"); Aynala("Tabela_ElektronikServis");
        Uygula("Duvar_Arka", Malzeme("Duvar_Siva", 0.1f, "Duvar_Arka"), new Vector2(4f, 1f));
        Uygula("Duvar_Sag", Malzeme("Duvar_Siva", 0.1f, "Duvar_Sag"), new Vector2(2.67f, 1f));
        Uygula("MuzikDukkani_Ara", Malzeme("Duvar_Siva", 0.1f, "Duvar_Ara"), new Vector2(0.67f, 1f));
        Uygula("Tamirci_Ara", Malzeme("Duvar_Siva", 0.1f, "Duvar_Ara"), new Vector2(0.67f, 1f));
        Uygula("MuzikDukkani_Tezgah", Malzeme("Ahsap", 0.25f, "Tezgah"), new Vector2(2f, 1f));
        Uygula("Tamirci_Tezgah", Malzeme("Ahsap", 0.25f, "Tezgah"), new Vector2(2f, 1f));
        Uygula("Tamir_Tezgahi", Malzeme("Ahsap", 0.25f, "Tezgah"), new Vector2(2f, 1f));
        Uygula("Sahne", Malzeme("Ahsap_Koyu", 0.3f, "Sahne"), new Vector2(3f, 1.5f));
        Uygula("DJ_Masasi", Malzeme("Ahsap_Koyu", 0.3f, "Sahne"), new Vector2(3f, 1.5f));
        Uygula("Diorama_Taban", Malzeme("Ahsap_Koyu", 0.2f, "Taban"), new Vector2(8f, 1f));
        Uygula("Plak_Rafi", Malzeme("CD_Rafi", 0.15f), Vector2.one);
        Uygula("Hoparlor_Sol", Malzeme("Hoparlor", 0.2f), Vector2.one);
        Uygula("Hoparlor_Sag", Malzeme("Hoparlor", 0.2f), Vector2.one);
        Uygula("Afis_Etkinlik", Malzeme("Ahsap_Koyu", 0.1f, "AfisArka"), Vector2.one);
        YuzeyEkle("Afis_Yuz", AfterHoursIcerik.Bul("Afis_Etkinlik"), Malzeme("Afis_SonGece", 0.1f));

        // Eski düz renkli plak şeritleri artık rafın dokusunda
        foreach (string ad in new[] { "Plaklar_Ust", "Plaklar_Alt" })
        {
            GameObject g = AfterHoursIcerik.Bul(ad);
            if (g != null && g.GetComponent<MeshRenderer>() != null) g.GetComponent<MeshRenderer>().enabled = false;
        }

        // Yazı tabelaları: eski 3D yazıların yerine dokulu tabela
        int tabela = 0;
        foreach (TMP_Text t in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include))
        {
            if (t is TextMeshProUGUI) continue;          // arayüz yazıları değil, dünyadaki yazılar
            string y = t.text.Trim().ToUpperInvariant();
            string doku = null;
            if (y.StartsWith("PLAK")) doku = "Tabela_MuzikDunyasi";
            else if (y.StartsWith("TAM")) doku = "Tabela_ElektronikServis";
            else if (y.StartsWith("AF")) { t.gameObject.SetActive(false); continue; }
            if (doku == null) continue;

            Vector3 p = t.transform.position;
            t.gameObject.SetActive(false);
            string ad = "Tabela_" + doku;
            GameObject eski = AfterHoursIcerik.Bul(ad);
            if (eski != null) Object.DestroyImmediate(eski);
            GameObject pano = GameObject.CreatePrimitive(PrimitiveType.Quad);
            pano.name = ad;
            Object.DestroyImmediate(pano.GetComponent<Collider>());
            pano.transform.position = new Vector3(p.x, 2.5f, 7.98f);
            pano.transform.localScale = new Vector3(4.6f, 0.9f, 1f);
            pano.GetComponent<MeshRenderer>().sharedMaterial = Malzeme(doku, 0.15f);
            pano.isStatic = true;
            tabela++;
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        ClaudeKopru.Yaz("Pasaj dokuları uygulandı, tabela: " + tabela);
    }

    // Küpün ön yüzü dokuyu ters gösteriyor: yatayda çevir
    static void Aynala(string doku)
    {
        Material m = Malzeme(doku, 0.15f);
        m.SetTextureScale("_BaseMap", Vector2.one);
        m.SetTextureOffset("_BaseMap", Vector2.zero);
    }

    // Bir küpün kameraya bakan ön yüzüne ince bir yüzey (quad) ekler; doku düz okunur
    static void YuzeyEkle(string ad, GameObject hedef, Material m)
    {
        if (hedef == null) return;
        Transform eski = hedef.transform.Find(ad);
        if (eski != null) Object.DestroyImmediate(eski.gameObject);
        GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        q.name = ad;
        Object.DestroyImmediate(q.GetComponent<Collider>());
        q.transform.SetParent(hedef.transform, false);
        q.transform.localPosition = new Vector3(0f, 0f, -0.52f);
        q.GetComponent<MeshRenderer>().sharedMaterial = m;
    }

    static void Uygula(string ad, Material m, Vector2 tekrar)
    {
        GameObject g = AfterHoursIcerik.Bul(ad);
        if (g == null) { ClaudeKopru.Yaz("Yok: " + ad); return; }
        MeshRenderer r = g.GetComponent<MeshRenderer>();
        if (r == null) return;
        m.SetTextureScale("_BaseMap", tekrar);
        r.sharedMaterial = m;
    }

    public static Material Malzeme(string doku, float parlaklik, string ad = null)
    {
        ad = ad ?? doku;
        string yol = Mat + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, yol);
        }
        TextureImporter ti = AssetImporter.GetAtPath(Doku + doku + ".png") as TextureImporter;
        if (ti != null && ti.maxTextureSize != 2048)
        {
            ti.maxTextureSize = 2048;
            ti.wrapMode = TextureWrapMode.Repeat;
            ti.SaveAndReimport();
        }
        m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Doku + doku + ".png"));
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Smoothness", parlaklik);
        m.SetFloat("_Metallic", 0f);
        EditorUtility.SetDirty(m);
        return m;
    }
}
