using UnityEngine;
using System.IO;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using TMPro;



public class CierreController : MonoBehaviour
{

    public VideoPlayer videoPlayerCierre;


    public GameObject contenedorResumenUI;
    public Button botonSiguiente;


    public TextMeshProUGUI textoFinDia;
    public string mensajeFinDia = "Completaste el día!";


    public TextMeshProUGUI textoEtiquetaGanadasDia;
    public TextMeshProUGUI textoMontoGanadasDia;
    public string formatoMontoDia = "{0}";


    public TextMeshProUGUI textoEtiquetaAcumuladas;
    public TextMeshProUGUI textoMontoAcumuladas;
    public string formatoMontoAcumulado = "{0}";

    public string nombreEscenaDestino;
    public bool reiniciarConteoDiaAlAvanzar = true;
    public bool resetearTotalAlIrAInicio = false;

    private bool resumenMostrado = false;

    void Awake()
    {
        if (contenedorResumenUI != null)
            contenedorResumenUI.SetActive(false);

        if (botonSiguiente != null)
        {
            botonSiguiente.onClick.RemoveAllListeners();
            botonSiguiente.onClick.AddListener(AlPresionarBotonSiguiente);
        }
    }

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (videoPlayerCierre != null)
        {
            videoPlayerCierre.isLooping = false;
            videoPlayerCierre.loopPointReached += OnVideoTerminado;
            videoPlayerCierre.Play();
        }
        else
        {
            MostrarResumenFinDia();
        }
    }

    void OnDestroy()
    {
        if (videoPlayerCierre != null)
        {
            videoPlayerCierre.loopPointReached -= OnVideoTerminado;
        }
    }

    private void OnVideoTerminado(VideoPlayer vp)
    {
        MostrarResumenFinDia();
    }

    public void MostrarResumenFinDia()
    {
        if (resumenMostrado) return;
        resumenMostrado = true;

        int ganadasDia = MonedasManager.Instance != null ? MonedasManager.Instance.monedasGanadasDiaActual : 0;
        int acumuladas = MonedasManager.Instance != null ? MonedasManager.Instance.totalMonedas : 0;

        if (textoFinDia != null && !string.IsNullOrEmpty(mensajeFinDia))
        {
            textoFinDia.text = mensajeFinDia;
        }

        if (textoMontoGanadasDia != null)
        {
            textoMontoGanadasDia.text = string.Format(formatoMontoDia, ganadasDia);
        }

        if (textoMontoAcumuladas != null)
        {
            textoMontoAcumuladas.text = string.Format(formatoMontoAcumulado, acumuladas);
        }

        if (contenedorResumenUI != null)
        {
            contenedorResumenUI.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void AlPresionarBotonSiguiente()
    {
        if (MonedasManager.Instance != null)
        {
            if (resetearTotalAlIrAInicio)
            {
                MonedasManager.Instance.ResetearMonedas();
            }
            else if (reiniciarConteoDiaAlAvanzar)
            {
                MonedasManager.Instance.IniciarNuevoDia();
            }
        }

        if (!string.IsNullOrEmpty(nombreEscenaDestino))
        {
            SceneManager.LoadScene(nombreEscenaDestino);
        }
    }
}