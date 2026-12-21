using UnityEngine;

// Diorama figürünün basit, kodla yapılan animasyonu:
// yürürken bacaklar ve kollar sallanır, gövde hafifçe zıplar; dururken yavaşça nefes alır.
// Hızı, bağlı olduğu karakterin (NPC ya da oyuncu) konum değişiminden hesaplar.
public class FigurAnimasyonu : MonoBehaviour
{
    [SerializeField] private Transform bacakSol, bacakSag, kolSol, kolSag, govde, kafa;
    [SerializeField] private float adimSikligi = 2.2f;   // Hız başına adım döngüsü
    [SerializeField] private float bacakAcisi = 32f;
    [SerializeField] private float kolAcisi = 26f;
    [SerializeField] private float tamHiz = 3f;          // Bu hızda tam salınım

    private Vector3 oncekiKonum;
    private float faz;
    private float yumusakHiz;
    private Vector3 govdeBaslangic;
    private Vector3 kafaBaslangic;

    private void Start()
    {
        oncekiKonum = transform.position;
        if (govde != null) govdeBaslangic = govde.localPosition;
        if (kafa != null) kafaBaslangic = kafa.localPosition;
    }

    private void LateUpdate()
    {
        float dt = Mathf.Max(Time.deltaTime, 0.0001f);
        Vector3 fark = transform.position - oncekiKonum;
        fark.y = 0f;
        oncekiKonum = transform.position;

        float hiz = fark.magnitude / dt;
        yumusakHiz = Mathf.Lerp(yumusakHiz, hiz, 1f - Mathf.Exp(-10f * dt));
        float oran = Mathf.Clamp01(yumusakHiz / tamHiz);

        faz += yumusakHiz * adimSikligi * dt;
        float s = Mathf.Sin(faz * Mathf.PI);

        Dondur(bacakSol, s * bacakAcisi * oran);
        Dondur(bacakSag, -s * bacakAcisi * oran);
        Dondur(kolSol, -s * kolAcisi * oran);
        Dondur(kolSag, s * kolAcisi * oran);

        // Yürürken her adımda hafif zıplama, dururken nefes
        float nefes = Mathf.Sin(Time.time * 1.6f) * 0.012f * (1f - oran);
        float ziplama = Mathf.Abs(Mathf.Cos(faz * Mathf.PI)) * 0.045f * oran;
        if (govde != null) govde.localPosition = govdeBaslangic + Vector3.up * (ziplama + nefes);
        if (kafa != null) kafa.localPosition = kafaBaslangic + Vector3.up * (ziplama + nefes * 1.3f);
    }

    private static void Dondur(Transform t, float aci)
    {
        if (t != null) t.localRotation = Quaternion.Euler(aci, 0f, 0f);
    }
}
