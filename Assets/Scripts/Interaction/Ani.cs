using UnityEngine;

// Pasajdaki bir anı: oyuncu yaklaşıp E ile inceler, çırağın iç sesi konuşur.
// Bulunan anılar döngüler ve bölümler arasında kalır, 2026'daki sonu etkiler.
[RequireComponent(typeof(Inspectable))]
public class Ani : MonoBehaviour
{
    [SerializeField] private string kimlik;
    [TextArea(2, 4)] [SerializeField] private string[] satirlar;
    [SerializeField] private string verilenIpucu;   // Bu bölümdeki konuşmaları açabilir
    [SerializeField] private Transform isaret;      // Üstünde süzülen ışıltı
    [SerializeField] private Light isik;

    private Vector3 isaretYeri;

    private void Start()
    {
        if (isaret != null) isaretYeri = isaret.localPosition;
        IsaretiGuncelle();
    }

    private void Update()
    {
        if (isaret == null || !isaret.gameObject.activeSelf) return;
        float s = Mathf.Sin(Time.time * 2.4f);
        isaret.localPosition = isaretYeri + Vector3.up * s * 0.06f;
        isaret.Rotate(0f, 70f * Time.deltaTime, 0f, Space.World);
        if (isik != null) isik.intensity = 0.7f + s * 0.2f;
    }

    public void Incele()
    {
        DialogueUI.Instance.Baslat("Sen", satirlar, () =>
        {
            bool yeni = GecmisEtkisi.AniEkle(kimlik);
            IpucuDefteri.Ekle(verilenIpucu);
            IsaretiGuncelle();
            if (yeni && TimeLoopManager.Instance != null) TimeLoopManager.Instance.AniBulundu();
        });
    }

    private void IsaretiGuncelle()
    {
        bool goster = !GecmisEtkisi.AniVar(kimlik);
        if (isaret != null) isaret.gameObject.SetActive(goster);
        if (isik != null) isik.enabled = goster;
    }
}
