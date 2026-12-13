using System;
using TMPro;
using UnityEngine;

// Ekranın altındaki konuşma kutusu. Satırları sırayla gösterir.
public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI isimText;
    [SerializeField] private TextMeshProUGUI satirText;

    private string[] satirlar;
    private int index;
    private Action bitinceYapilacak; // Konuşma bitince çağrılacak fonksiyon

    public bool Acik => panel.activeSelf;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void Baslat(string konusan, string[] yeniSatirlar, Action bitince)
    {
        if (yeniSatirlar == null || yeniSatirlar.Length == 0)
        {
            bitince?.Invoke();
            return;
        }

        satirlar = yeniSatirlar;
        index = 0;
        bitinceYapilacak = bitince;

        isimText.text = konusan;
        satirText.text = satirlar[0];
        panel.SetActive(true);
    }

    public void Ilerle()
    {
        index++;

        if (index < satirlar.Length)
        {
            satirText.text = satirlar[index];
            return;
        }

        // Satırlar bitti: kutuyu kapat ve "bitince" fonksiyonunu çağır
        panel.SetActive(false);
        Action yapilacak = bitinceYapilacak;
        bitinceYapilacak = null;
        yapilacak?.Invoke();
    }
}