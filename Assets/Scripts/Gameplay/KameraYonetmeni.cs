using UnityEngine;
using UnityEngine.InputSystem;

// Kamera düzeneği (CameraRig) üzerinde çalışır.
// Bölüm geniş planla açılır, birkaç saniye sonra (ya da oyuncu yürümeye başlayınca) oyuncuya
// yaklaşıp onu yumuşakça takip eder. Tab basılı tutulunca yeniden genel görünüme geçer.
public class KameraYonetmeni : MonoBehaviour
{
    public static bool Kapali = false;   // Test/video araçları kamerayı kendisi yönetirken
    public static Transform GeciciHedef;  // Final sahnesinde kamera DJ'i izler

    [SerializeField] private Transform oyuncu;
    [SerializeField] private float yakinBoyut = 4.4f;
    [SerializeField] private float acilisBeklemesi = 2.5f;
    [SerializeField] private float takipYumusakligi = 4f;
    [SerializeField] private float zoomYumusakligi = 2.2f;
    [SerializeField] private Vector2 sinirX = new Vector2(-7.5f, 8.5f);
    [SerializeField] private Vector2 sinirZ = new Vector2(-4.5f, 5.5f);

    private Camera kamera;
    private Vector3 genelKonum;
    private float genelBoyut;
    private float sayac;
    private bool yakinda;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Sifirla() { Kapali = false; GeciciHedef = null; }

    private void Start()
    {
        kamera = GetComponentInChildren<Camera>();
        if (kamera == null) kamera = Camera.main;
        genelKonum = transform.position;
        genelBoyut = kamera.orthographicSize;
        if (oyuncu == null)
        {
            GameObject p = GameObject.Find("Player");
            if (p != null) oyuncu = p.transform;
        }
    }

    private void LateUpdate()
    {
        if (Kapali || kamera == null || oyuncu == null) return;
        float dt = Time.unscaledDeltaTime;

        // Ne zaman yakın plana geçilsin?
        if (!yakinda)
        {
            sayac += dt;
            bool geriSayimda = GameClock.Instance != null && GameClock.Instance.GeriSayim > 0f;
            bool yurudu = Keyboard.current != null &&
                (Keyboard.current.wKey.isPressed || Keyboard.current.aKey.isPressed ||
                 Keyboard.current.sKey.isPressed || Keyboard.current.dKey.isPressed);
            if (!geriSayimda && (sayac >= acilisBeklemesi || (yurudu && sayac > 0.6f))) yakinda = true;
        }

        bool genelIste = !yakinda || (Keyboard.current != null && Keyboard.current.tabKey.isPressed);

        Vector3 hedefKonum;
        float hedefBoyut;
        if (genelIste)
        {
            hedefKonum = genelKonum;
            hedefBoyut = genelBoyut;
        }
        else
        {
            Vector3 p = (GeciciHedef != null ? GeciciHedef : oyuncu).position;
            hedefKonum = new Vector3(Mathf.Clamp(p.x, sinirX.x, sinirX.y), genelKonum.y, Mathf.Clamp(p.z, sinirZ.x, sinirZ.y));
            hedefBoyut = yakinBoyut;
        }

        float k1 = 1f - Mathf.Exp(-(genelIste ? zoomYumusakligi : takipYumusakligi) * dt);
        float k2 = 1f - Mathf.Exp(-zoomYumusakligi * dt);
        transform.position = Vector3.Lerp(transform.position, hedefKonum, k1);
        kamera.orthographicSize = Mathf.Lerp(kamera.orthographicSize, hedefBoyut, k2);
    }
}
