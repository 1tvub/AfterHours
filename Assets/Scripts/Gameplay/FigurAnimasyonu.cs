using UnityEngine;

// Diorama figürünün kodla yapılan yürüyüş animasyonu.
// - Adım ritmi yürünen MESAFEYE bağlı: ayaklar yerde kaymaz.
// - Figür, gidiş yönüne yumuşakça döner (ajan yan yan kayarken bile yüzü yola bakar).
// - Yürürken gövde hafifçe öne eğilir ve iki yana salınır; dururken nefes alır.
public class FigurAnimasyonu : MonoBehaviour
{
    [SerializeField] private Transform bacakSol, bacakSag, kolSol, kolSag, govde, kafa;
    [SerializeField] private Transform dizSol, dizSag;
    [SerializeField] private float dizAcisi = 48f;
    [SerializeField] private float adimSikligi = 2.2f;   // (eski alan, artık kullanılmıyor)
    [SerializeField] private float bacakAcisi = 26f;
    [SerializeField] private float kolAcisi = 20f;
    [SerializeField] private float tamHiz = 3f;          // Bu hızda tam salınım
    [SerializeField] private float adimBoyu = 0.75f;     // Bir adımda alınan yol (m)
    [SerializeField] private float donusHizi = 12f;

    private Vector3 oncekiKonum;
    private float faz;
    private float yumusakHiz;
    private Vector3 govdeBaslangic;
    private Vector3 kafaBaslangic;
    private Quaternion kafaBaslangicDonus;
    private Vector3 yumusakYon;

    private void Start()
    {
        oncekiKonum = transform.position;
        if (govde != null) govdeBaslangic = govde.localPosition;
        if (kafa != null) { kafaBaslangic = kafa.localPosition; kafaBaslangicDonus = kafa.localRotation; }
        yumusakYon = transform.forward;
    }

    private void LateUpdate()
    {
        float dt = Mathf.Max(Time.deltaTime, 0.0001f);
        Vector3 fark = transform.position - oncekiKonum;
        fark.y = 0f;
        oncekiKonum = transform.position;

        float mesafe = fark.magnitude;
        float hiz = mesafe / dt;
        yumusakHiz = Mathf.Lerp(yumusakHiz, hiz, 1f - Mathf.Exp(-8f * dt));
        float oran = Mathf.Clamp01(yumusakHiz / tamHiz);
        float oranYumusak = oran * oran * (3f - 2f * oran);

        // Gidiş yönüne dön (sadece figür; NPC ajanı/oyuncu kendi işine devam eder)
        if (mesafe > 0.0005f)
        {
            yumusakYon = Vector3.Slerp(yumusakYon, fark.normalized, 1f - Mathf.Exp(-donusHizi * dt));
            if (yumusakYon.sqrMagnitude > 0.0001f && transform.parent != null)
                transform.rotation = Quaternion.LookRotation(yumusakYon, Vector3.up);
        }

        // Adım fazı: her adımBoyu metrede yarım salınım
        faz += mesafe / adimBoyu;
        float s = Mathf.Sin(faz * Mathf.PI);
        float c = Mathf.Cos(faz * Mathf.PI);
        // Pozitif açı bacağı geriye atar. Öne giden bacak biraz daha açılır.
        float sol = s < 0 ? s : s * 0.8f;
        float sag = -s < 0 ? -s : -s * 0.8f;

        Dondur(bacakSol, sol * bacakAcisi * oranYumusak);
        Dondur(bacakSag, sag * bacakAcisi * oranYumusak);
        // Diz: bacak öne savrulurken (salınım evresi) bükülür, yere basarken hafif kırık kalır
        Dondur(dizSol, (Mathf.Max(0f, -c) * dizAcisi + 5f) * oranYumusak);
        Dondur(dizSag, (Mathf.Max(0f, c) * dizAcisi + 5f) * oranYumusak);
        DondurKol(kolSol, -s * kolAcisi * oranYumusak, -4f);
        DondurKol(kolSag, s * kolAcisi * oranYumusak, 4f);

        // Gövde: hafif öne eğilme, iki yana salınım, adımda inip kalkma; dururken nefes
        float nefes = Mathf.Sin(Time.time * 1.6f) * 0.010f * (1f - oranYumusak);
        float ziplama = (Mathf.Abs(Mathf.Cos(faz * Mathf.PI)) - 0.5f) * 0.035f * oranYumusak;
        if (govde != null)
        {
            govde.localPosition = govdeBaslangic + Vector3.up * (ziplama + nefes);
            govde.localRotation = Quaternion.Euler(4f * oranYumusak, s * 3f * oranYumusak, -s * 1.5f * oranYumusak);
        }
        if (kafa != null)
        {
            kafa.localPosition = kafaBaslangic + Vector3.up * nefes * 0.3f;
            // Baş, gövdenin salınımını dengeler (sabit bakış)
            kafa.localRotation = kafaBaslangicDonus * Quaternion.Euler(-3f * oranYumusak, -s * 2.5f * oranYumusak, 0f);
        }
    }

    private static void Dondur(Transform t, float aci)
    {
        if (t != null) t.localRotation = Quaternion.Euler(aci, 0f, 0f);
    }

    private static void DondurKol(Transform t, float aci, float acilma)
    {
        if (t != null) t.localRotation = Quaternion.Euler(aci, 0f, acilma);
    }
}
