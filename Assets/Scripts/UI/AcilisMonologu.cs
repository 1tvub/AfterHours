using UnityEngine;

// Günün ilk döngüsünde çırağın iç sesi: neden yine buradayız, bu kez ne arıyoruz?
public class AcilisMonologu : MonoBehaviour
{
    [TextArea(2, 4)] [SerializeField] private string[] satirlar;

    private void Start()
    {
        if (TimeLoopManager.DonguSayisi == 1) Invoke(nameof(Konus), 0.9f);
    }

    private void Konus()
    {
        if (DialogueUI.Instance != null && !DialogueUI.Instance.Acik)
            DialogueUI.Instance.Baslat("Sen", satirlar, null);
    }
}
