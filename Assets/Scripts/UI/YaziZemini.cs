using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Yazının arkasına, yazının gerçek boyutuna göre ayarlanan koyu bir zemin koyar.
// Yazı boşken ve sonuç ekranında kaybolur. Birden çok yazıyı tek zeminde toplayabilir.
public class YaziZemini : MonoBehaviour
{
    private TextMeshProUGUI[] yazilar;
    private Vector2 pay;
    private RectTransform zemin;
    private Image resim;
    private float koyuluk;

    public static void Ekle(Vector2 pay, float koyuluk, params TextMeshProUGUI[] yazilar)
    {
        if (yazilar == null || yazilar.Length == 0 || yazilar[0] == null) return;
        Transform kap = yazilar[0].canvas.transform;
        GameObject g = new GameObject("YaziZemini", typeof(RectTransform), typeof(Image));
        g.transform.SetParent(kap, false);
        g.transform.SetAsFirstSibling();   // bütün arayüzün arkasında
        YaziZemini z = g.AddComponent<YaziZemini>();
        z.yazilar = yazilar; z.pay = pay; z.koyuluk = koyuluk;
        z.zemin = (RectTransform)g.transform;
        z.zemin.anchorMin = z.zemin.anchorMax = z.zemin.pivot = new Vector2(0.5f, 0.5f);
        z.resim = g.GetComponent<Image>();
        z.resim.raycastTarget = false;
        z.resim.color = Color.clear;
    }

    private void LateUpdate()
    {
        bool var = false;
        Bounds b = new Bounds();
        if (Time.timeScale > 0f)
            foreach (TextMeshProUGUI t in yazilar)
            {
                if (t == null || !t.isActiveAndEnabled || string.IsNullOrEmpty(t.text)) continue;
                Bounds y = t.textBounds;
                if (y.size.x < 1f || y.size.x > 5000f) continue;
                Vector3 a = zemin.parent.InverseTransformPoint(t.transform.TransformPoint(y.min));
                Vector3 c = zemin.parent.InverseTransformPoint(t.transform.TransformPoint(y.max));
                if (!var) { b = new Bounds((a + c) * 0.5f, Vector3.zero); var = true; }
                b.Encapsulate(a); b.Encapsulate(c);
            }
        if (var)
        {
            zemin.localPosition = b.center;
            zemin.sizeDelta = (Vector2)b.size + pay * 2f;
        }
        float hedef = var ? koyuluk : 0f;
        Color r = new Color(0.075f, 0.062f, 0.058f, Mathf.MoveTowards(resim.color.a, hedef, Time.unscaledDeltaTime * 6f));
        resim.color = r;
    }
}
