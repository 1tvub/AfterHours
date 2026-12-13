using UnityEngine;

// İncelenebilir nesne: oyuncu yaklaşınca etiketi ekranda görünür.
public class Inspectable : MonoBehaviour
{
    [TextArea(2, 4)]
    [SerializeField] private string etiket;

    public string Etiket => etiket;
}