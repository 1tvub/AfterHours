using UnityEngine;

// NPC'nin konuşma satırları. İsteğe bağlı olarak konuşma bitince görevi başlatır.
[RequireComponent(typeof(NPCRoutine))]
public class NPCDialogue : MonoBehaviour
{
    [TextArea(2, 4)]
    [SerializeField] private string[] satirlar;
    [SerializeField] private bool gorevBaslatir = false;

    [TextArea(1, 3)]
    [SerializeField] private string gorevSirasindaSatir; // Görev başladıktan sonra konuşulunca söylenecek tek cümle

    [SerializeField] private Sprite sinematikGorsel;     // Varsa ana konuşma tam ekran bu görselle gösterilir

    private NPCRoutine rutin;

    private void Awake()
    {
        rutin = GetComponent<NPCRoutine>();
    }

    public void Konus()
    {
        // Görev zaten başladıysa başlangıç konuşmasını tekrarlama, kısa bir hatırlatma yap
        if (gorevBaslatir && GameClock.Instance != null && GameClock.Instance.Calisiyor)
        {
            if (!string.IsNullOrEmpty(gorevSirasindaSatir))
            {
                DialogueUI.Instance.Baslat(rutin.NpcAdi, new string[] { gorevSirasindaSatir }, null);
            }
            return;
        }

        DialogueUI.Instance.Baslat(rutin.NpcAdi, satirlar, KonusmaBitti, sinematikGorsel);
    }

    private void KonusmaBitti()
    {
        if (gorevBaslatir && GameClock.Instance != null && !GameClock.Instance.Calisiyor)
        {
            GameClock.Instance.Baslat();
            Debug.Log("Görev başladı!");
        }
    }
}