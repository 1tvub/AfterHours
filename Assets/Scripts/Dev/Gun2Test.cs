using System.Collections;
using UnityEngine;

// Geliştirme testi: Gün 2'yi oyuncu gibi oynar (köprüden exec Gun2Test.Kazan / Gun2Test.Bilmeden).
public class Gun2Test : MonoBehaviour
{
    private bool fisiltiyiDinle;
    public static float Bekle = 0.4f;

    public static void Kazan() => Baslat(true);
    public static void Bilmeden() => Baslat(false);
    public static void Selim() { Bekle = 0.4f; new GameObject("SelimTest").AddComponent<Gun2Test>().selimYolu = true; }
    public static void KayitSelim() { Bekle = 2.4f; new GameObject("SelimTest").AddComponent<Gun2Test>().selimYolu = true; }
    private bool selimYolu;

    // Usta'nın tezgâhından demoyu al, buluşma bitince Selim'e ver
    IEnumerator SelimYolu()
    {
        Isinla(9.0f, 2.7f);
        yield return new WaitForSeconds(2.5f);
        CarryableObject demo = GameObject.Find("Selim_Demo").GetComponent<CarryableObject>();
        Isinla(8.6f, -5.4f);
        demo.Tut(GameObject.Find("Player").transform.Find("TutmaNoktasi"));
        ItemReceiver s = GameObject.Find("NPC_Sabotajci").GetComponent<ItemReceiver>();
        Log("buluşma öncesi kabul=" + s.KabulEderMi(demo));
        while (!s.KabulEderMi(demo) && GameClock.Instance.Zaman < 60f) yield return null;
        yield return new WaitForSeconds(0.8f);
        Log("Selim'e veriliyor");
        s.TeslimAl(demo);
        yield return new WaitForSeconds(6f);
        Log("etki selim=" + GecmisEtkisi.Var("selim"));
    }

    public static void KayitKazan() { Bekle = 2.6f; Baslat(true); }
    public static void KayitBilmeden() { Bekle = 2.6f; Baslat(false); }

    static void Baslat(bool dinle)
    {
        Gun2Test t = new GameObject("Gun2Test").AddComponent<Gun2Test>();
        t.fisiltiyiDinle = dinle;
    }

    public static void EkipmanVer()
    {
        foreach (CarryableObject c in FindObjectsByType<CarryableObject>(FindObjectsSortMode.None))
            if (c.EsyaAdi == "Ekipman") { GameObject.Find("NPC_Teknisyen").GetComponent<ItemReceiver>().TeslimAl(c); return; }
    }

    void Log(string s) => Debug.Log("[Gun2Test] t=" + (GameClock.Instance != null ? GameClock.Instance.Zaman.ToString("0.0") : "-") + " " + s);

    void Isinla(float x, float z)
    {
        GameObject pl = GameObject.Find("Player");
        CharacterController cc = pl.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        pl.transform.position = new Vector3(x, pl.transform.position.y, z);
        if (cc != null) cc.enabled = true;
    }

    IEnumerator Diyaloglar()
    {
        while (true)
        {
            if (DialogueUI.Instance != null && DialogueUI.Instance.Acik)
            {
                yield return new WaitForSeconds(Bekle);
                if (DialogueUI.Instance.Acik) { DialogueUI.Instance.Ilerle(); DialogueUI.Instance.Ilerle(); }
            }
            yield return null;
        }
    }

    IEnumerator Start()
    {
        StartCoroutine(Diyaloglar());
        GameObject.Find("NPC_DJ").GetComponent<NPCDialogue>().Konus();
        while (!GameClock.Instance.Calisiyor) yield return null;
        Log("saat başladı");
        if (selimYolu) { yield return SelimYolu(); yield break; }
        if (fisiltiyiDinle) Isinla(7.5f, -4.2f);
        while (GameClock.Instance.Zaman < 14f) yield return null;
        if (fisiltiyiDinle) while (DialogueUI.Instance.Acik) yield return null;
        yield return new WaitForSeconds(1f);
        Isinla(-4f, -7.6f);
        Log("banka gidildi");
        PlacementSlot bank = GameObject.Find("Slot_Bank").GetComponent<PlacementSlot>();
        while (bank.Bos && GameClock.Instance.Zaman < 40f) yield return null;
        Log("bankta: " + (bank.Icerik != null ? bank.Icerik.name : "yok"));
        if (bank.Icerik == null) yield break;
        yield return new WaitForSeconds(1f);
        CarryableObject k = bank.Icerik;
        GameObject.Find("NPC_DJ").GetComponent<ItemReceiver>().TeslimAl(k);
        Log("DJ'e verildi");
        yield return new WaitForSeconds(10f);
        Log("defter: " + string.Join(" | ", IpucuDefteri.Liste));
    }
}
