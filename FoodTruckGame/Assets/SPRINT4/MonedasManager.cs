using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MonedasManager : MonoBehaviour
{
    public static MonedasManager Instance;

    public int monedasPagoBien = 50;
    public int monedasPagoMal = 20;

    public int totalMonedas = 0;
    public int monedasGanadasDiaActual = 0;

    public bool guardarEnPlayerPrefs = true;
    private const string KEY_MONEDAS = "TotalMonedasGuardadas";

    public TextMeshProUGUI textoMonedasUI;
    public string formatoTexto = "{0}";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (guardarEnPlayerPrefs)
            {
                totalMonedas = PlayerPrefs.GetInt(KEY_MONEDAS, 0);
            }
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnEscenaCargada;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnEscenaCargada;
    }

    private void Start()
    {
        BuscarTextoUIEnEscenaSiFalta();
        ActualizarUI();
    }

    private void OnEscenaCargada(Scene scene, LoadSceneMode mode)
    {
        BuscarTextoUIEnEscenaSiFalta();
        ActualizarUI();
    }

    public void IniciarNuevoDia()
    {
        monedasGanadasDiaActual = 0;
    }

    public void RegistrarTextoUI(TextMeshProUGUI nuevoTexto)
    {
        textoMonedasUI = nuevoTexto;
        ActualizarUI();
    }

    private void BuscarTextoUIEnEscenaSiFalta()
    {
        if (textoMonedasUI != null) return;

        GameObject objTexto = GameObject.Find("TextoMonedas");
        if (objTexto != null)
        {
            textoMonedasUI = objTexto.GetComponent<TextMeshProUGUI>();
        }
    }

    public void AgregarMonedasPorEntrega(bool pagoBien)
    {
        int cantidad = pagoBien ? monedasPagoBien : monedasPagoMal;
        AgregarMonedas(cantidad);
    }

    public void AgregarMonedas(int cantidad)
    {
        if (cantidad <= 0) return;

        totalMonedas += cantidad;
        monedasGanadasDiaActual += cantidad;

        if (guardarEnPlayerPrefs)
        {
            PlayerPrefs.SetInt(KEY_MONEDAS, totalMonedas);
            PlayerPrefs.Save();
        }

        ActualizarUI();
    }

    public void ActualizarUI()
    {
        if (textoMonedasUI != null)
        {
            textoMonedasUI.text = string.Format(formatoTexto, totalMonedas);
        }
    }

    public void ResetearMonedas()
    {
        totalMonedas = 0;
        monedasGanadasDiaActual = 0;
        if (guardarEnPlayerPrefs)
        {
            PlayerPrefs.DeleteKey(KEY_MONEDAS);
            PlayerPrefs.Save();
        }
        ActualizarUI();
    }
}