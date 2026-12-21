using UnityEngine;
using UnityEngine.EventSystems;

// Fare bir butonun üstüne gelince onu "seçili" yapar.
// Böylece fare ve klavye aynı seçimi paylaşır (menüdeki amber çizgi fareyi de takip eder).
public class HoverSelect : MonoBehaviour, IPointerEnterHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(gameObject);
    }
}
