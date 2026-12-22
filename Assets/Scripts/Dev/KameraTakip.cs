using UnityEngine;

// Sadece geliştirme/video için: kamera düzeneğini bir karakterin üzerinde tutar.
public class KameraTakip : MonoBehaviour
{
    public Transform hedef;
    private Vector3 fark;

    public static void Baslat(string ad, float orto)
    {
        Camera c = Camera.main;
        Transform rig = c.transform.parent != null ? c.transform.parent : c.transform;
        var t = rig.GetComponent<KameraTakip>() ?? rig.gameObject.AddComponent<KameraTakip>();
        GameObject h = GameObject.Find(ad);
        t.hedef = h != null ? h.transform : null;
        c.orthographicSize = orto;
        t.fark = Vector3.zero;
    }

    private void LateUpdate()
    {
        if (hedef == null) return;
        Vector3 p = transform.position;
        Vector3 h = hedef.position;
        transform.position = Vector3.Lerp(p, new Vector3(h.x, p.y, h.z), 1f - Mathf.Exp(-6f * Time.deltaTime));
    }
}
