using UnityEngine;
using UnityEngine.InputSystem;

// Açılış ekranı. Sadece ilk döngüde görünür, Enter veya Space ile kapanır.
public class TitleScreen : MonoBehaviour
{
    [SerializeField] private GameObject baslikPaneli;

    private void Start()
    {
        baslikPaneli.SetActive(TimeLoopManager.DonguSayisi == 1);
    }

    private void Update()
    {
        if (!baslikPaneli.activeSelf) return;

        Time.timeScale = 0f; // Başlık açıkken dünya dursun

        if (Keyboard.current != null &&
           (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame))
        {
            baslikPaneli.SetActive(false);
            Time.timeScale = 1f;
        }
    }
}