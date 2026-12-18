using UnityEngine;

// Oyuncu belirli bir yüksekliğin altına düşerse döngüyü kaybettirir (oyun takılmasın diye).
public class FallGuard : MonoBehaviour
{
    [SerializeField] private float altSinir = -3f;
    [SerializeField] private TimeLoopManager dongu;

    private bool tetiklendi = false;

    private void Update()
    {
        if (tetiklendi) return;

        if (transform.position.y < altSinir)
        {
            tetiklendi = true;
            dongu.OyuncuDustu();
        }
    }
}