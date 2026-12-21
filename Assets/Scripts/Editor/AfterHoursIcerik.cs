using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editör aracı: "Son Yayın" hikâyesinin sahnedeki metinlerini uygular (Level_SonYayin açıkken).
public static class AfterHoursIcerik
{
    [MenuItem("AfterHours/v3/4 · Hikâye metinleri")]
    public static void HikayeMetinleri()
    {
        int n = 0;

        // DJ
        n += Diyalog("NPC_DJ", new[]
        {
            "Geldin mi? İyi. Bu gece pasajın son gecesi, yarın kepenkler iniyor.",
            "Gece yarısı \"Gece Yarısı Seti\"ni radyodan canlı vereceğiz. Son yayın.",
            "Kurye kaydı dükkândan alıp sahneye getirecek. Hangi kayıt olduğu afişte yazıyor.",
            "Ustan da ses sistemi için kablosunu bekliyor. Doksan saniye sonra yayındayız."
        }, "Afişteki tarihe bak. Bu gece yanlış kayıt çalmamalı.", null);

        // Usta (eski adıyla Teknisyen)
        GameObject usta = Bul("NPC_Teknisyen");
        if (usta != null)
        {
            Alan(usta.GetComponent<NPCRoutine>(), "npcAdi", "Usta"); n++;
            Alan(usta.GetComponent<Inspectable>(), "etiket", "Usta — Ses sistemi için kablosunu bekliyor."); n++;
            foreach (TMP_Text t in usta.GetComponentsInChildren<TMP_Text>(true))
            {
                if (t.text.Contains("Teknisyen")) { Undo.RecordObject(t, "Hikâye"); t.text = t.text.Replace("Teknisyen", "Usta"); n++; }
            }
            n += Diyalog("NPC_Teknisyen", new[]
            {
                "Çırak, sen misin? Ses sistemi kablosuz kaldı.",
                "Kablo benim tezgâhta. Bana getirirsen sahneye takarım."
            }, "Kablo tezgâhta, evlat. Getir de takalım.", false);
        }

        // Kurye
        n += Diyalog("NPC_Kurye", new[] { "Teslimat noktasında ne varsa onu sahneye götürüyorum. Acelem var!" },
                     "Teslimat noktasında ne varsa onu götürüyorum.", false);

        // Etiketler
        n += Etiket("Afis_Etkinlik", "PASAJIN SON GECESİ — Canlı yayın: \"Gece Yarısı Seti\" · 13.12");
        n += Etiket("CD_Yanlis", "CD — \"Gece Yarısı Seti\" · 12.12 (prova kaydı)");
        n += Etiket("CD_Dogru", "CD — \"Gece Yarısı Seti\" · 13.12");

        // Döngü Kaydı kuralı
        LoopLog log = Object.FindAnyObjectByType<LoopLog>(FindObjectsInactive.Include);
        if (log != null)
        {
            SerializedObject so = new SerializedObject(log);
            SerializedProperty v = so.FindProperty("varislar");
            for (int i = 0; i < v.arraySize; i++)
            {
                SerializedProperty m = v.GetArrayElementAtIndex(i).FindPropertyRelative("metin");
                if (m.stringValue.Contains("Teknisyen")) { m.stringValue = m.stringValue.Replace("Teknisyen", "Usta"); n++; }
            }
            so.ApplyModifiedProperties();
        }

        // Eski başlık ekranını kapat (menü artık ayrı sahnede)
        foreach (string ad in new[] { "BaslikPaneli", "TitleScreen" })
        {
            GameObject g = Bul(ad);
            if (g != null && g.activeSelf) { Undo.RecordObject(g, "Hikâye"); g.SetActive(false); n++; }
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        ClaudeKopru.Yaz("Hikâye metinleri: " + n + " değişiklik");
    }

    static int Diyalog(string npc, string[] satirlar, string gorevde, bool? gorevBaslatir)
    {
        GameObject g = Bul(npc);
        if (g == null) return 0;
        NPCDialogue d = g.GetComponent<NPCDialogue>();
        if (d == null) d = Undo.AddComponent<NPCDialogue>(g);
        SerializedObject so = new SerializedObject(d);
        SerializedProperty s = so.FindProperty("satirlar");
        s.arraySize = satirlar.Length;
        for (int i = 0; i < satirlar.Length; i++) s.GetArrayElementAtIndex(i).stringValue = satirlar[i];
        so.FindProperty("gorevSirasindaSatir").stringValue = gorevde;
        if (gorevBaslatir.HasValue) so.FindProperty("gorevBaslatir").boolValue = gorevBaslatir.Value;
        so.ApplyModifiedProperties();
        return 1;
    }

    static int Etiket(string ad, string metin)
    {
        GameObject g = Bul(ad);
        if (g == null) return 0;
        Inspectable ins = g.GetComponent<Inspectable>();
        if (ins == null) return 0;
        Alan(ins, "etiket", metin);
        return 1;
    }

    static void Alan(Object o, string alan, string deger)
    {
        if (o == null) return;
        SerializedObject so = new SerializedObject(o);
        SerializedProperty p = so.FindProperty(alan);
        if (p == null) return;
        p.stringValue = deger;
        so.ApplyModifiedProperties();
    }

    public static GameObject Bul(string ad)
    {
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))
            if (t.name.Trim() == ad && t.gameObject.scene.IsValid()) return t.gameObject;
        return null;
    }
}
