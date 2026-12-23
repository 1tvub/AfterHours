using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Geçici geliştirme köprüsü: proje kökündeki Temp/claude_cmd.txt dosyasındaki komutları editörde çalıştırır,
// sonuçları Temp/claude_out.txt dosyasına yazar. Sunumdan önce silinecek.
[InitializeOnLoad]
public static class ClaudeKopru
{
    public static bool Otomatik;   // true iken editör araçları diyalog açmaz

    static readonly string Kok = Path.GetDirectoryName(Application.dataPath);
    static readonly string KomutYolu = Path.Combine(Kok, "Temp", "claude_cmd.txt");
    static readonly string CiktiYolu = Path.Combine(Kok, "Temp", "claude_out.txt");
    static double sonKontrol;

    static ClaudeKopru()
    {
        EditorApplication.update += Tick;
        Yaz("köprü hazır (derleme tamam)");
    }

    static void Tick()
    {
        if (EditorApplication.timeSinceStartup - sonKontrol < 1.0) return;
        sonKontrol = EditorApplication.timeSinceStartup;
        if (!File.Exists(KomutYolu)) return;

        string[] satirlar;
        try { satirlar = File.ReadAllLines(KomutYolu); File.Delete(KomutYolu); }
        catch { return; }

        foreach (string ham in satirlar)
        {
            string s = ham.Trim();
            if (s.Length == 0) continue;
            try { Calistir(s); }
            catch (Exception e) { Yaz("HATA [" + s + "]: " + e); }
        }
    }

    static void Calistir(string s)
    {
        int bosluk = s.IndexOf(' ');
        string komut = bosluk < 0 ? s : s.Substring(0, bosluk);
        string arg = bosluk < 0 ? "" : s.Substring(bosluk + 1).Trim();

        switch (komut)
        {
            case "refresh":
                AssetDatabase.Refresh();
                Yaz("refresh tamam");
                break;
            case "menu":
                Otomatik = true;
                bool ok = EditorApplication.ExecuteMenuItem(arg);
                Otomatik = false;
                Yaz("menu " + arg + " -> " + ok);
                break;
            case "exec":
            {
                int nokta = arg.LastIndexOf('.');
                string tip = arg.Substring(0, nokta), metot = arg.Substring(nokta + 1);
                Type t = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(tip)).FirstOrDefault(x => x != null);
                if (t == null) { Yaz("exec: tip yok " + tip); break; }
                Otomatik = true;
                object r = t.GetMethod(metot, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(null, null);
                Otomatik = false;
                Yaz("exec " + arg + " -> " + (r ?? "ok"));
                break;
            }
            case "open":
                EditorSceneManager.OpenScene(arg, OpenSceneMode.Single);
                Yaz("open " + arg);
                break;
            case "save":
                EditorSceneManager.SaveOpenScenes();
                AssetDatabase.SaveAssets();
                Yaz("save tamam");
                break;
            case "play":
                OyunBaslangic.GeciciAcikSahne(true);
                EditorApplication.isPlaying = true;
                Yaz("play");
                break;
            case "res":
            {
                // Game view çözünürlüğü: "res 1920 1080"
                string[] pa = arg.Split(' ');
                var gvT = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
                var gv = EditorWindow.GetWindow(gvT);
                Yaz("res: game view " + gv.position);
                break;
            }
            case "cam":
            {
                // Oyun kamerasını yakınlaştır: "cam <ortoBoyut> [x z]" (sadece test görüntüsü için)
                KameraYonetmeni.Kapali = true;
                string[] pa = arg.Split(' ');
                Camera c = Camera.main;
                c.orthographicSize = float.Parse(pa[0], System.Globalization.CultureInfo.InvariantCulture);
                if (pa.Length >= 3)
                {
                    Transform rig = c.transform.parent != null ? c.transform.parent : c.transform;
                    rig.position = new Vector3(float.Parse(pa[1], System.Globalization.CultureInfo.InvariantCulture), rig.position.y, float.Parse(pa[2], System.Globalization.CultureInfo.InvariantCulture));
                }
                Yaz("cam " + arg);
                break;
            }
            case "talk":
                GameObject.Find(arg).GetComponent<NPCDialogue>().Konus();
                Yaz("talk " + arg);
                break;
            case "e":
                DialogueUI.Instance.Ilerle();
                Yaz("e");
                break;
            case "introe":
                IntroSinematik.DisaridanIlerle = true;
                Yaz("introe");
                break;
            case "move":
            {
                string[] pa = arg.Split(' ');
                var ci = System.Globalization.CultureInfo.InvariantCulture;
                GameObject.Find(pa[0]).transform.position = new Vector3(float.Parse(pa[1], ci), float.Parse(pa[2], ci), float.Parse(pa[3], ci));
                Yaz("move " + arg);
                break;
            }
            case "yerlestir":
            {
                // "yerlestir <eşya> <yuva>": eşyayı yuvaya koyar (oyuncunun F ile yerleştirmesi gibi)
                string[] pa = arg.Split(' ');
                CarryableObject es = null;
                foreach (var c in UnityEngine.Object.FindObjectsByType<CarryableObject>(FindObjectsSortMode.None)) if (c.name.Trim() == pa[0]) es = c;
                PlacementSlot sl = null;
                foreach (var c in UnityEngine.Object.FindObjectsByType<PlacementSlot>(FindObjectsSortMode.None)) if (c.name.Trim() == pa[1]) sl = c;
                GameObject el = new GameObject("_el");
                es.Tut(el.transform);      // önceki yuvadan çıkar (oyuncu eline almış gibi)
                sl.Yerlestir(es);
                UnityEngine.Object.Destroy(el);
                Yaz("yerlestir " + arg);
                break;
            }
            case "isinla":
            {
                // "isinla <x> <z>": oyuncuyu taşır
                string[] pa = arg.Split(' ');
                var ci = System.Globalization.CultureInfo.InvariantCulture;
                GameObject pl = GameObject.Find("Player");
                CharacterController cc = pl.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;
                pl.transform.position = new Vector3(float.Parse(pa[0], ci), pl.transform.position.y, float.Parse(pa[1], ci));
                if (cc != null) cc.enabled = true;
                Yaz("isinla " + arg);
                break;
            }
            case "konus":
            {
                // "konus <NPC>": konuşmayı başlatıp sonuna kadar ilerletir
                GameObject.Find(arg).GetComponent<NPCDialogue>().Konus();
                for (int i = 0; i < 12 && DialogueUI.Instance.Acik; i++) { DialogueUI.Instance.Ilerle(); DialogueUI.Instance.Ilerle(); }
                Yaz("konus " + arg);
                break;
            }
            case "durum":
                Yaz("durum playing=" + EditorApplication.isPlaying + " paused=" + EditorApplication.isPaused + " frame=" + Time.frameCount + " t=" + Time.time.ToString("0.0") + " ts=" + Time.timeScale + " focus=" + UnityEditorInternal.InternalEditorUtility.isApplicationActive);
                break;
            case "ver":
            {
                string[] pa = arg.Split(' ');
                CarryableObject es = GameObject.Find(pa[0]).GetComponent<CarryableObject>();
                GameObject.Find(pa[1]).GetComponent<ItemReceiver>().TeslimAl(es);
                Yaz("ver " + arg);
                break;
            }
            case "ipucuekle":
                IpucuDefteri.Ekle(arg);
                Yaz("ipucuekle " + arg);
                break;
            case "rehber":
                Rehber.Ilerlet(int.Parse(arg));
                Yaz("rehber " + arg);
                break;
            case "ipucu":
                TimeLoopManager.Instance.IpucuAcKapa();
                Yaz("ipucu");
                break;
            case "takip":
            {
                string[] pa = arg.Split(' ');
                KameraYonetmeni.Kapali = true;
                KameraTakip.Baslat(pa[0], float.Parse(pa[1], System.Globalization.CultureInfo.InvariantCulture));
                Yaz("takip " + arg);
                break;
            }
            case "rec":
            {
                string[] pa = arg.Split(' ');
                Kaydedici.Baslat(pa[0], int.Parse(pa[1]), pa.Length > 2 ? int.Parse(pa[2]) : 24, pa.Length > 3 ? int.Parse(pa[3]) : 3);
                Yaz("rec " + arg);
                break;
            }
            case "stop":
                EditorApplication.isPlaying = false;
                EditorApplication.delayCall += OyunBaslangic.Uygula;
                Yaz("stop");
                break;
            case "shot":
                {
                    string[] pa = arg.Split(' ');
                    ScreenCapture.CaptureScreenshot(pa[0], pa.Length > 1 ? int.Parse(pa[1]) : 1);
                }
                Yaz("shot " + arg);
                break;
            case "build":
            {
                string[] sahneler = EditorBuildSettings.scenes.Where(x => x.enabled).Select(x => x.path).ToArray();
                var rapor = BuildPipeline.BuildPlayer(sahneler, arg, BuildTarget.StandaloneWindows64, BuildOptions.None);
                Yaz("build " + rapor.summary.result + " hata:" + rapor.summary.totalErrors + " boyut:" + rapor.summary.totalSize);
                break;
            }
            default:
                Yaz("bilinmeyen komut: " + s);
                break;
        }
    }

    public static void Yaz(string m)
    {
        try { File.AppendAllText(CiktiYolu, DateTime.Now.ToString("HH:mm:ss") + " " + m + "\n"); } catch { }
        Debug.Log("[Köprü] " + m);
    }
}
