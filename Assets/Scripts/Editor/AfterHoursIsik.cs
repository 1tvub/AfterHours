using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Editör aracı: Bölüm 1'in gece ışığı ve post-process ayarları.
public static class AfterHoursIsik
{
    [MenuItem("AfterHours/v3/6 · Gece ışığı")]
    public static void IsikKur()
    {
        // Ana ışık: kamera tarafından, sıcak, alçak açılı (yüzler ve önler aydınlansın)
        GameObject dl = AfterHoursIcerik.Bul("Directional Light");
        if (dl != null)
        {
            Light l = dl.GetComponent<Light>();
            ClaudeKopru.Yaz("Directional önce: rot " + dl.transform.eulerAngles + " I " + l.intensity);
            Undo.RecordObject(dl.transform, "Işık"); Undo.RecordObject(l, "Işık");
            dl.transform.rotation = Quaternion.Euler(48f, 38f, 0f);
            l.color = new Color32(255, 212, 168, 255);
            l.intensity = 1.25f;
            l.shadows = LightShadows.Soft;
            l.shadowStrength = 0.7f;
        }

        // Ortam ışığı: üç renkli, gölgeler simsiyah olmasın
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color32(150, 132, 120, 255);
        RenderSettings.ambientEquatorColor = new Color32(112, 92, 78, 255);
        RenderSettings.ambientGroundColor = new Color32(56, 45, 38, 255);

        // Ortaya sıcak bir dolgu ışığı (pasajın tavan lambası)
        GameObject dolgu = AfterHoursIcerik.Bul("Isik_Dolgu");
        if (dolgu == null)
        {
            dolgu = new GameObject("Isik_Dolgu");
            Undo.RegisterCreatedObjectUndo(dolgu, "Işık");
            dolgu.AddComponent<Light>();
        }
        dolgu.transform.position = new Vector3(0f, 4.5f, 0.5f);
        Light d = dolgu.GetComponent<Light>();
        d.type = LightType.Point;
        d.color = new Color32(255, 186, 120, 255);
        d.range = 13f;
        d.intensity = 10f;
        d.shadows = LightShadows.None;

        // Post-process
        Volume v = Object.FindAnyObjectByType<Volume>();
        if (v != null && v.sharedProfile != null)
        {
            VolumeProfile p = v.sharedProfile;
            if (p.TryGet(out Vignette vig)) { vig.intensity.Override(0.38f); vig.smoothness.Override(0.45f); }
            if (p.TryGet(out Bloom b)) { b.intensity.Override(0.7f); b.threshold.Override(0.9f); b.scatter.Override(0.65f); }
            if (p.TryGet(out ColorAdjustments ca)) { ca.postExposure.Override(0.25f); ca.contrast.Override(18f); ca.saturation.Override(-6f); }
            if (!p.TryGet(out FilmGrain fg)) fg = p.Add<FilmGrain>(true);
            fg.type.Override(FilmGrainLookup.Medium1);
            fg.intensity.Override(0.22f);
            fg.response.Override(0.8f);
            EditorUtility.SetDirty(p);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        ClaudeKopru.Yaz("Gece ışığı uygulandı");
    }
}
