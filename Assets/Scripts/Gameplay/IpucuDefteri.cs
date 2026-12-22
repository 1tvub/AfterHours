using System;
using System.Collections.Generic;
using UnityEngine;

// Döngüler arasında hatırlanan bilgiler. Sahne yeniden yüklense de silinmez (static).
// Oyuncu bir şeyi GÖRDÜĞÜNDE ya da biri ona SÖYLEDİĞİNDE eklenir; [H] panelinde ve sonuç ekranında gösterilir.
public static class IpucuDefteri
{
    private static readonly List<string> liste = new List<string>();
    private static readonly List<string> buDongudeYeni = new List<string>();

    public static IReadOnlyList<string> Liste => liste;
    public static IReadOnlyList<string> BuDongudeYeni => buDongudeYeni;
    public static event Action<string> OnYeniIpucu;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void StaticSifirla()
    {
        liste.Clear();
        buDongudeYeni.Clear();
        OnYeniIpucu = null;
    }

    public static bool Var(string ipucu) => liste.Contains(ipucu);

    public static void Ekle(string ipucu)
    {
        if (string.IsNullOrEmpty(ipucu) || liste.Contains(ipucu)) return;
        liste.Add(ipucu);
        buDongudeYeni.Add(ipucu);
        Debug.Log("[İpucu] " + ipucu);
        OnYeniIpucu?.Invoke(ipucu);
    }

    // Her döngü başında: "bu döngüde öğrendiklerin" listesini boşalt (defter kalır)
    public static void DonguBasladi() => buDongudeYeni.Clear();

    // Ana menüye dönünce ya da yeni bölüme geçince
    public static void Temizle()
    {
        liste.Clear();
        buDongudeYeni.Clear();
    }
}
