using System.Collections.Generic;
using UnityEngine;

// 2004'te yapılanların 2026'ya etkisi.
// - Anılar oyuncunun aklındadır: döngü geri sarılsa da kalır.
// - Etkiler (ör. "selim") yalnızca KAZANILAN döngüde yapıldıysa kalıcı olur; R ile geri sarınca silinir.
public static class GecmisEtkisi
{
    public const int ToplamAni = 6;

    private static readonly HashSet<string> kalici = new HashSet<string>();
    private static readonly HashSet<string> buDongu = new HashSet<string>();
    private static readonly HashSet<string> anilar = new HashSet<string>();

    public static int AniSayisi => anilar.Count;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Sifirla()
    {
        kalici.Clear();
        buDongu.Clear();
        anilar.Clear();
    }

    public static bool AniVar(string kimlik) => anilar.Contains(kimlik);
    public static bool AniEkle(string kimlik) => anilar.Add(kimlik);

    public static void Ekle(string etki) => buDongu.Add(etki);
    public static bool Var(string etki) => kalici.Contains(etki) || buDongu.Contains(etki);
    public static void DonguBasladi() => buDongu.Clear();
    public static void Kaydet()
    {
        kalici.UnionWith(buDongu);
        buDongu.Clear();
    }

    // Sinematik adımlarının koşulu: "" her zaman, "selim" etki varsa, "!selim" yoksa, "anilar" hepsi bulunduysa
    public static bool Uygun(string kosul)
    {
        if (string.IsNullOrEmpty(kosul)) return true;
        bool ters = kosul[0] == '!';
        string k = ters ? kosul.Substring(1) : kosul;
        bool var = k == "anilar" ? AniSayisi >= ToplamAni : Var(k);
        return ters ? !var : var;
    }
}
