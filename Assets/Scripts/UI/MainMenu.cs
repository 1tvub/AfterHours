using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ana menü: "Hikâyeye başla" ve "Çıkış".
// Klavye (↑ ↓ Enter) ve fare ile çalışır; seçili satırın solundaki amber çizgi seçime kayar.
public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button baslaButonu;
    [SerializeField] private Button cikisButonu;
    [SerializeField] private RectTransform secimCizgisi;
    [SerializeField] private CanvasGroup karartma;          // Siyah perde: açılışta kaybolur, başlarken kararır

    [Tooltip("Sırayla denenir; build listesinde olan ilk sahne yüklenir.")]
    [SerializeField] private string[] siradakiSahneler = { "01_Intro_2026", "Level_SonYayin" };
    [SerializeField] private float karartmaSuresi = 0.35f;

    private GameObject sonSecili;
    private bool geciliyor = false;

    private void Awake()
    {
        Time.timeScale = 1f;
        baslaButonu.onClick.AddListener(Basla);
        cikisButonu.onClick.AddListener(Cik);
    }

    private void Start()
    {
        Sec(baslaButonu.gameObject);
        StartCoroutine(Karart(1f, 0f)); // Siyahtan açıl
    }

    private void Update()
    {
        if (EventSystem.current == null) return;

        // Boş bir yere tıklanınca seçim kaybolmasın
        GameObject secili = EventSystem.current.currentSelectedGameObject;
        if (secili == null && sonSecili != null)
        {
            Sec(sonSecili);
            secili = sonSecili;
        }
        if (secili != null) sonSecili = secili;

        // Amber çizgi seçili satıra yumuşakça kaysın
        if (secili != null && secimCizgisi != null)
        {
            RectTransform hedef = (RectTransform)secili.transform;
            Vector2 p = secimCizgisi.anchoredPosition;
            p.y = Mathf.Lerp(p.y, hedef.anchoredPosition.y, 1f - Mathf.Exp(-20f * Time.unscaledDeltaTime));
            secimCizgisi.anchoredPosition = p;
        }
    }

    private void Sec(GameObject go)
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(go);
        sonSecili = go;
    }

    private void Basla()
    {
        if (geciliyor) return;
        geciliyor = true;
        TimeLoopManager.DonguSayisi = 1; // Yeni hikâye: döngü sayacı baştan
        StartCoroutine(SahneyeGec());
    }

    private IEnumerator SahneyeGec()
    {
        yield return Karart(0f, 1f);

        foreach (string ad in siradakiSahneler)
        {
            if (Application.CanStreamedLevelBeLoaded(ad))
            {
                SceneManager.LoadScene(ad);
                yield break;
            }
        }

        Debug.LogError("Ana menü: yüklenecek sahne bulunamadı. File > Build Profiles > Scene List'i kontrol et.");
        geciliyor = false;
        yield return Karart(1f, 0f);
    }

    private IEnumerator Karart(float bas, float son)
    {
        if (karartma == null) yield break;

        karartma.alpha = bas;
        float t = 0f;
        while (t < karartmaSuresi)
        {
            t += Time.unscaledDeltaTime;
            karartma.alpha = Mathf.Lerp(bas, son, t / karartmaSuresi);
            yield return null;
        }
        karartma.alpha = son;
    }

    private void Cik()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
