using TMPro;
using UnityEngine;

// Sahnedeki "YAYINDA" levhası: yayın başlayınca kırmızı yanar, sahne ışıkları canlanır.
public class YayinTabelasi : MonoBehaviour
{
    [SerializeField] private TextMeshPro yazi;
    [SerializeField] private Renderer kutu;
    [SerializeField] private Light[] isiklar;
    [SerializeField] private float acikGuc = 6f;

    private bool yandi;
    private float gecen;

    public static void HepsiniYak()
    {
        foreach (YayinTabelasi t in FindObjectsByType<YayinTabelasi>(FindObjectsSortMode.None)) t.yandi = true;
    }

    private void Start() => Uygula(0f);

    private void Update()
    {
        if (!yandi) return;
        gecen += Time.deltaTime;
        // İlk yanışta kısa bir titreme, sonra sabit
        float g = gecen < 0.35f ? (Mathf.FloorToInt(gecen * 20f) % 2 == 0 ? 1f : 0.25f) : 0.9f + 0.1f * Mathf.Sin(Time.time * 9f);
        Uygula(g);
    }

    private void Uygula(float g)
    {
        if (yazi != null) yazi.color = Color.Lerp(new Color(0.62f, 0.3f, 0.26f), new Color(1f, 0.93f, 0.88f), g);
        if (kutu != null)
        {
            MaterialPropertyBlock b = new MaterialPropertyBlock();
            b.SetColor("_EmissionColor", new Color(1f, 0.1f, 0.06f) * (2.4f * g));
            kutu.SetPropertyBlock(b);
        }
        if (isiklar != null) foreach (Light l in isiklar) if (l != null) l.intensity = acikGuc * g;
    }
}
