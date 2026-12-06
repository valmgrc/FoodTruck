using UnityEngine;

public class ControladorBowlPescado : MonoBehaviour
{
    public GameObject planoPescadoLleno;

    public int porcionesServidas = 0;
    public bool estaLleno => porcionesServidas >= 2;

    void Start()
    {
        ActualizarVisuales();
    }

    void OnMouseDown()
    {
        CucharonSystem cucharon = FindObjectOfType<CucharonSystem>();

        if (cucharon != null && cucharon.tieneSopa && !estaLleno)
        {

            porcionesServidas = 2;
            cucharon.VaciarEnVasija();
            ActualizarVisuales();
        }
    }

    public void ActualizarVisuales()
    {
        if (planoPescadoLleno != null)
        {
            planoPescadoLleno.SetActive(porcionesServidas >= 2);
        }
    }

    public void VaciarBowlEnMesa()
    {
        porcionesServidas = 0;
        ActualizarVisuales();
    }
}