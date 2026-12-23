using System.Collections;
using System.IO;
using UnityEngine;

// Sunum videosu için: oyun zamanını sabit adımla ilerletip her kareyi JPG olarak kaydeder.
// Sadece geliştirme amaçlı; editör köprüsünden "rec" komutuyla eklenir.
public class Kaydedici : MonoBehaviour
{
    public static Kaydedici Aktif;
    public string klasor;
    public int kalanKare;
    public int fps = 24;
    public int buyutme = 3;
    private int sayac;
    public int Sayac => sayac;

    public static void Baslat(string klasor, int kare, int fps, int buyutme)
    {
        if (Aktif != null) Destroy(Aktif.gameObject);
        var go = new GameObject("_Kaydedici");
        DontDestroyOnLoad(go);
        var k = go.AddComponent<Kaydedici>();
        k.klasor = klasor; k.kalanKare = kare; k.fps = fps; k.buyutme = buyutme;
        Directory.CreateDirectory(klasor);
        k.sayac = Directory.GetFiles(klasor, "*.jpg").Length;
        Aktif = k;
        Time.captureFramerate = fps;
        k.StartCoroutine(k.Kaydet());
    }

    private IEnumerator Kaydet()
    {
        var bekle = new WaitForEndOfFrame();
        while (kalanKare > 0)
        {
            yield return bekle;
            Texture2D t = ScreenCapture.CaptureScreenshotAsTexture(buyutme);
            File.WriteAllBytes(Path.Combine(klasor, "f" + sayac.ToString("00000") + ".jpg"), t.EncodeToJPG(92));
            Destroy(t);
            sayac++;
            kalanKare--;
        }
        Time.captureFramerate = 0;
        Debug.Log("[Kaydedici] bitti, toplam kare: " + sayac);
        Aktif = null;
        Destroy(gameObject);
    }
}
