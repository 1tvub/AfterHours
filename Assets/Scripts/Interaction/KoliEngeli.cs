using UnityEngine;
using UnityEngine.AI;

// Taşınabilir koli: yerdeyken NavMesh'i oyarak yolu kapatır, oyuncu taşırken engel kalkar.
// NPC'ler yollarını NavMesh üzerinde kendiliğinden yeniden hesaplar.
[RequireComponent(typeof(CarryableObject), typeof(NavMeshObstacle))]
public class KoliEngeli : MonoBehaviour
{
    private CarryableObject esya;
    private NavMeshObstacle engel;

    private void Awake()
    {
        esya = GetComponent<CarryableObject>();
        engel = GetComponent<NavMeshObstacle>();
    }

    private void Update()
    {
        bool yerde = !esya.TutuluyorMu;
        if (engel.enabled != yerde) engel.enabled = yerde;
    }
}
