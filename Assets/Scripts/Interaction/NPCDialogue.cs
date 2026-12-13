using UnityEngine;

// NPC'nin konuşma satırları. İsteğe bağlı olarak konuşma bitince görevi başlatır.
[RequireComponent(typeof(NPCRoutine))]
public class NPCDialogue : MonoBehaviour
{
    [TextArea(2, 4)]
    [SerializeField] private string[] satirlar;
    [SerializeField] private bool gorevBaslatir = false;

    private NPCRoutine rutin;

    private void Awake()
    {
        rutin = GetComponent<NPCRoutine>();
    }

    public void Konus()
    {
        DialogueUI.Instance.Baslat(rutin.NpcAdi, satirlar, KonusmaBitti);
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