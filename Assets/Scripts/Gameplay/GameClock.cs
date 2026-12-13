using UnityEngine;

// Oyunun "görev saati". Serbest keşifte durur, aktif görev başlayınca çalışır.
// Bütün NPC rutinleri saati buradan okur.
public class GameClock : MonoBehaviour
{
    public static GameClock Instance { get; private set; }

    [SerializeField] private bool otomatikBasla = true; // Test için: sahne açılınca saat başlasın

    public float Zaman { get; private set; }     // Görev başlayalı kaç saniye oldu
    public bool Calisiyor { get; private set; }  // Saat şu an ilerliyor mu

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // İlk döngüde görev konuşmayla başlar; sonraki döngülerde (R) saat hemen başlar
        if (otomatikBasla || TimeLoopManager.DonguSayisi > 1) Baslat();
    }

    private void Update()
    {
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