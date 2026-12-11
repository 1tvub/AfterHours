using System;
using UnityEngine;

// Oyundaki olayların "ilan panosu".
// Bir şey olduğunda Raise... çağrılır, dinleyen herkes haberdar olur.
public static class GameEvents
{
    // Bir NPC bir hedefe vardığında: (hangi NPC, hangi noktaya)
    public static event Action<NPCRoutine, Transform> OnNPCArrived;

    // Bir NPC bir eşyayı teslim aldığında: (kim aldı, hangi eşya)
    public static event Action<ItemReceiver, CarryableObject> OnItemDelivered;

    public static void RaiseNPCArrived(NPCRoutine npc, Transform yer)
    {
        OnNPCArrived?.Invoke(npc, yer);
    }

    public static void RaiseItemDelivered(ItemReceiver alici, CarryableObject esya)
    {
        OnItemDelivered?.Invoke(alici, esya);
    }
}