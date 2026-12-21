using UnityEngine;
using UnityEngine.InputSystem;

// Oyuncunun izometrik kameraya göre hareketini sağlar.
// W = ekranın yukarısı, A = ekranın solu (dünya eksenlerinden bağımsız).
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Hız Ayarları")]
    [SerializeField] private float yurumeHizi = 4f;
    [SerializeField] private float kosmaHizi = 7f;
    [SerializeField] private float donmeHizi = 12f;
    [SerializeField] private float yerCekimi = -20f;

    [Header("Girdiler")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference sprintAction;

    [Header("Kamera")]
    [SerializeField] private Transform kamera;

    private CharacterController controller;
    private float dikeyHiz;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        // Kamera atanmadıysa sahnedeki ana kamerayı kullan
        if (kamera == null && Camera.main != null)
        {
            kamera = Camera.main.transform;
        }
    }

    private void OnEnable()
    {
        if (moveAction != null) moveAction.action.Enable();
        if (sprintAction != null) sprintAction.action.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null) moveAction.action.Disable();
        if (sprintAction != null) sprintAction.action.Disable();
    }

    private void Update()
    {
        Vector2 girdi = Vector2.zero;
        if (moveAction != null) girdi = moveAction.action.ReadValue<Vector2>();
        if (DialogueUI.Instance != null && DialogueUI.Instance.Acik) girdi = Vector2.zero; // Konuşurken yürüme

        // Kameranın ileri ve sağ yönlerini yere yatır (Y'yi sıfırla)
        Vector3 ileri = kamera.forward;
        ileri.y = 0f;
        ileri.Normalize();

        Vector3 sag = kamera.right;
        sag.y = 0f;
        sag.Normalize();

        // Girdiyi kameraya göre dünya yönüne çevir
        Vector3 yon = ileri * girdi.y + sag * girdi.x;
        if (yon.magnitude > 1f) yon.Normalize(); // Çapraz giderken hızlanmasın

        bool kosuyor = sprintAction != null && sprintAction.action.IsPressed();
        float hiz = kosuyor ? kosmaHizi : yurumeHizi;

        // Yer çekimi: yerdeyken karakteri hafifçe yere bastır
        if (controller.isGrounded && dikeyHiz < 0f)
        {
            dikeyHiz = -2f;
        }
        dikeyHiz += yerCekimi * Time.deltaTime;

        Vector3 hareket = yon * hiz;
        hareket.y = dikeyHiz;
        controller.Move(hareket * Time.deltaTime);

        // Hareket ettiği yöne doğru yumuşakça dön
        if (yon.sqrMagnitude > 0.01f)
        {
            Quaternion hedefDonus = Quaternion.LookRotation(yon);
            transform.rotation = Quaternion.Slerp(transform.rotation, hedefDonus, donmeHizi * Time.deltaTime);
        }
    }
}