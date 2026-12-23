using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Geliştirme testi: oyunu açılıştan ana menüye kadar kendi oynar, her aşamada Temp/tur içine görüntü alır.
public class TumOyunTest : MonoBehaviour
{
    private int no;
    private static bool video;          // Video çekimi: okuma süresi bırak, yürüyerek git

    // Oyunu oynarken kareleri de kaydeder (Temp/rec4)
    public static void Video()
    {
        video = true;
        Kaydedici.Baslat("Temp/rec4", 20000, 24, 1);
        Basla();
    }

    private static int Kare => Kaydedici.Aktif != null ? Kaydedici.Aktif.Sayac : -1;

    // Kayıtta zaman sabit adımla ilerler: beklemeleri kare sayısıyla ölç
    private static IEnumerator Bekle(float s)
    {
        if (Time.captureFramerate > 0) { for (int i = 0; i < s * Time.captureFramerate; i++) yield return null; }
        else yield return new WaitForSecondsRealtime(s);
    }

    private static IEnumerator Yuru(Vector3 hedef)
    {
        if (!video) { Isinla(hedef); yield break; }
        Transform pl = GameObject.Find("Player").transform;
        CharacterController cc = pl.GetComponent<CharacterController>();
        NavMeshPath yol = new NavMeshPath();
        NavMeshObstacle eng = pl.GetComponentInChildren<NavMeshObstacle>();
        if (eng != null) { eng.enabled = false; yield return null; yield return null; yield return null; }
        Vector3 b = pl.position, h = hedef;
        if (NavMesh.SamplePosition(b, out NavMeshHit n1, 2.5f, NavMesh.AllAreas)) b = n1.position;
        if (NavMesh.SamplePosition(h, out NavMeshHit n2, 2.5f, NavMesh.AllAreas)) h = n2.position;
        if (NavMesh.CalculatePath(b, h, NavMesh.AllAreas, yol))
            foreach (Vector3 k in yol.corners)
                for (float t = 0f; t < 5f; t += Time.deltaTime)
                {
                    Vector3 d = k - pl.position; d.y = 0f;
                    if (d.magnitude < 0.12f) break;
                    cc.Move(d.normalized * Mathf.Min(4.2f * Time.deltaTime, d.magnitude));
                    yield return null;
                }
        if (eng != null) eng.enabled = true;
        Vector3 f = pl.position - h; f.y = 0f;
        if (f.magnitude > 2f) Isinla(hedef);
    }
    private string sonSahne = "";

    public static void Basla()
    {
        Directory.CreateDirectory("Temp/tur");
        DontDestroyOnLoad(new GameObject("TumOyunTest", typeof(TumOyunTest)));
    }

    private void Start()
    {
        StartCoroutine(Diyalog());
        StartCoroutine(Oyna());
    }

    private void Cek(string ad)
    {
        no++;
        if (!video) ScreenCapture.CaptureScreenshot("Temp/tur/" + no.ToString("00") + "_" + ad + ".png");
        Debug.Log("[Tur] kare=" + Kare + " " + no + " " + ad + " · sahne " + SceneManager.GetActiveScene().name + " · anı " + GecmisEtkisi.AniSayisi);
    }

    private IEnumerator Diyalog()
    {
        while (true)
        {
            if (DialogueUI.Instance != null && DialogueUI.Instance.Acik && Time.timeScale > 0f)
            {
                yield return Bekle(video ? 2.5f : 0.9f);
                if (DialogueUI.Instance != null && DialogueUI.Instance.Acik) { DialogueUI.Instance.Ilerle(); DialogueUI.Instance.Ilerle(); }
            }
            yield return null;
        }
    }

    private static T Al<T>(string ad) where T : Component => GameObject.Find(ad).GetComponent<T>();

    private static void Isinla(Vector3 v)
    {
        GameObject pl = GameObject.Find("Player");
        CharacterController cc = pl.GetComponent<CharacterController>();
        cc.enabled = false;
        pl.transform.position = new Vector3(v.x, pl.transform.position.y, v.z);
        cc.enabled = true;
    }

    private IEnumerator DiyalogBitsin()
    {
        yield return Bekle(0.3f);
        while (DialogueUI.Instance.Acik) yield return null;
    }

    private IEnumerator Anilar()
    {
        foreach (Ani a in FindObjectsByType<Ani>(FindObjectsSortMode.InstanceID))
        {
            Vector3 p = a.transform.position;
            yield return Yuru(new Vector3(Mathf.Clamp(p.x, -11f, 11f), 0f, p.z > 6f ? 6.9f : p.z < -6f ? p.z + 0.9f : p.z - 1.15f));
            yield return Bekle(1.6f);
            Cek("ani");
            a.Incele();
            yield return DiyalogBitsin();
        }
    }

    private IEnumerator Oyna()
    {
        while (true)
        {
            string s = SceneManager.GetActiveScene().name;
            if (s == sonSahne) { yield return null; continue; }
            sonSahne = s;
            yield return Bekle(1.2f);

            if (FindAnyObjectByType<IntroSinematik>() != null)
            {
                float t = 0f;
                while (SceneManager.GetActiveScene().name == s)
                {
                    yield return Bekle(3.4f);
                    if (SceneManager.GetActiveScene().name != s) break;
                    Cek("sinematik");
                    yield return null;
                    IntroSinematik.DisaridanIlerle = true;
                    t += 3.4f;
                    if (t > 120f) { Debug.LogError("[Tur] sinematik takıldı: " + s); yield break; }
                }
            }
            else if (TimeLoopManager.Instance != null)
            {
                yield return DiyalogBitsin();
                yield return Anilar();
                yield return Yuru(new Vector3(-8.6f, 0, 2.9f));
                Al<NPCDialogue>("NPC_DJ").Konus();
                yield return DiyalogBitsin();
                yield return Bekle(1f);
                Cek("gorev");

                if (s == "Level_SonYayin")
                {
                    Al<ItemReceiver>("NPC_DJ").TeslimAl(Al<CarryableObject>("CD_Dogru"));
                    Gun2Test.EkipmanVer();
                }
                else if (s == "Level_Sabotaj")
                {
                    CarryableObject k = Al<CarryableObject>("Kilit");
                    if (video) yield return Yuru(new Vector3(6.2f, 0, 2.6f));
                    k.Tut(GameObject.Find("Player").transform.Find("TutmaNoktasi"));
                    if (video) yield return Yuru(new Vector3(10.6f, 0, 0.6f));
                    Al<PlacementSlot>("Slot_PanoKilidi").Yerlestir(k);
                    Cek("kilit");
                    Al<NPCDialogue>("NPC_Teknisyen").Konus(); yield return DiyalogBitsin();
                    Al<NPCDialogue>("NPC_Kurye").Konus(); yield return DiyalogBitsin();
                    Transform se = GameObject.Find("NPC_Sabotajci").transform;
                    yield return Yuru(se.position + new Vector3(-1.4f, 0, 0.4f));
                    Al<NPCDialogue>("NPC_Sabotajci").Konus(); yield return DiyalogBitsin();
                    Cek("selimkonusma");
                    yield return Yuru(new Vector3(2f, 0, -1.8f));
                }
                else
                {
                    CarryableObject d = Al<CarryableObject>("Selim_Demo");
                    if (video) yield return Yuru(new Vector3(7.6f, 0, 2.7f));
                    d.Tut(GameObject.Find("Player").transform.Find("TutmaNoktasi"));
                    yield return Yuru(new Vector3(7.9f, 0, -4.6f));
                    ItemReceiver sel = Al<ItemReceiver>("NPC_Sabotajci");
                    while (!sel.KabulEderMi(d)) yield return null;
                    sel.TeslimAl(d);
                    yield return Bekle(1.2f);
                    Cek("selim");
                }

                float t = 0f; bool final = false;
                while (Time.timeScale > 0f && t < 130f)
                {
                    t += Time.deltaTime;
                    if (!final && KameraYonetmeni.GeciciHedef != null) { final = true; yield return Bekle(3.5f); Cek("final"); }
                    yield return null;
                }
                yield return Bekle(1f);
                Cek("sonuc");
                yield return Bekle(0.6f);
                TimeLoopManager.Instance.SonrakiBolum();
            }
            else
            {
                Cek("menu");
                Debug.Log("[Tur] BİTTİ · anı " + GecmisEtkisi.AniSayisi + " · selim " + GecmisEtkisi.Var("selim"));
                yield break;
            }
        }
    }
}
