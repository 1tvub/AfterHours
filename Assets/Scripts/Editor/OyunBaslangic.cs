using UnityEditor;
using UnityEditor.SceneManagement;

// Unity'de Play'e basınca oyun, o an hangi sahne açık olursa olsun ana menüden başlar.
// (Bir bölümü tek başına denemek için: AfterHours > Play açık sahneden başlasın)
[InitializeOnLoad]
public static class OyunBaslangic
{
    private const string MenuYolu = "Assets/Scenes/00_MainMenu.unity";
    private const string Anahtar = "AfterHours_PlayAcikSahneden";
    private const string SecenekMenu = "AfterHours/Play açık sahneden başlasın";

    static OyunBaslangic()
    {
        EditorApplication.delayCall += Uygula;
    }

    public static void Uygula()
    {
        bool acikSahneden = EditorPrefs.GetBool(Anahtar, false);
        EditorSceneManager.playModeStartScene = acikSahneden ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuYolu);
        Menu.SetChecked(SecenekMenu, acikSahneden);
    }

    // Test köprüsü için: geçici olarak açık sahneden başlat
    public static void GeciciAcikSahne(bool acik)
    {
        EditorSceneManager.playModeStartScene = acik ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuYolu);
    }

    public static void ArkaPlan()
    {
        PlayerSettings.runInBackground = true;
        ClaudeKopru.Yaz("runInBackground = " + PlayerSettings.runInBackground);
    }

    [MenuItem(SecenekMenu)]
    private static void Degistir()
    {
        EditorPrefs.SetBool(Anahtar, !EditorPrefs.GetBool(Anahtar, false));
        Uygula();
    }
}
