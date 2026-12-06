using UnityEngine;
using TMPro;

public class ConectorUIMonedas : MonoBehaviour
{
    public TextMeshProUGUI textoMonedas;

    void Awake()
    {
        if (textoMonedas == null)
            textoMonedas = GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        if (MonedasManager.Instance != null && textoMonedas != null)
        {
            MonedasManager.Instance.RegistrarTextoUI(textoMonedas);
        }
    }
}