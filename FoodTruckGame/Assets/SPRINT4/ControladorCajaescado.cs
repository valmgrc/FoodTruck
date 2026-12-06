using UnityEngine;

public class ControladorCajaescado : MonoBehaviour
{
    public GameObject planoPescadoLleno;

    public int porcionesServidas = 0;
    public bool estaLleno => porcionesServidas >= 1;

    void Start()
    {
        ActualizarVisuales();
    }

    void OnMouseDown()
    {
        CucharonSystem cucharon = FindObjectOfType<CucharonSystem>();

        if (cucharon != null && cucharon.tieneSopa && !estaLleno)
        {

            porcionesServidas = 1;
            cucharon.VaciarEnVasija();
            ActualizarVisuales();
        }
    }

    public void ActualizarVisuales()
    {
        if (planoPescadoLleno != null)
        {
            planoPescadoLleno.SetActive(porcionesServidas >= 1);
        }
    }
}