using UnityEngine;

// Oyunun "görev saati". Serbest keşifte durur, aktif görev başlayınca çalışır.
// Bütün NPC rutinleri saati buradan okur.
public class GameClock : MonoBehaviour
{
    public static GameClock Instance { get; private set; }

    [SerializeField] private bool otomatikBasla = false;
    [SerializeField] private float donguBaslangicBeklemesi = 3f; // R sonrası geri sayım

    public float Zaman { get; private set; }       // Görev başlayalı kaç saniye oldu
    public bool Calisiyor { get; private set; }    // Saat şu an ilerliyor mu
    public float GeriSayim { get; private set; }   // Döngü başındaki geri sayımdan kalan süre

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (otomatikBasla)
        {
            Baslat();
        }
        else if (TimeLoopManager.DonguSayisi > 1)
        {
            // İlk döngüde görev DJ konuşmasıyla başlar; sonraki döngülerde 3 sn geri sayımla
            GeriSayim = donguBaslangicBeklemesi;
        }
    }

    private void Update()
    {
        if (GeriSayim > 0f)
        {
            GeriSayim -= Time.deltaTime;
            if (GeriSayim <= 0f)
            {
                GeriSayim = 0f;
                Baslat();
            }
        }

        if (Calisiyor) Zaman += Time.deltaTime;
    }

    public void Baslat()
    {
        Calisiyor = true;
    }

    public void Durdur()
    {
        Calisiyor = false;
    }
}