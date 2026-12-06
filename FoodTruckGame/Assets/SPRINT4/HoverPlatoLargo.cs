using UnityEngine;

public class HoverPlatoLargo : MonoBehaviour
{
    public PlatoLargoController platoLargo;

    void Awake()
    {
        if (platoLargo == null)
        {
            platoLargo = GetComponent<PlatoLargoController>();
            if (platoLargo == null)
                platoLargo = GetComponentInParent<PlatoLargoController>();
        }
    }

    private void OnMouseEnter()
    {
        if (platoLargo == null || ButtonPromptManager.Instance == null) return;

        if (ObjectSelected.hayObjetoAgarrado && ObjectSelected.objetoAgarradoActual != null)
        {
            GameObject objMano = ObjectSelected.objetoAgarradoActual.gameObject;

            bool esVino = EsVinoDeArroz(objMano);
            bool puedeServirVino = platoLargo.tienePescado && !platoLargo.tieneVino && !platoLargo.estaVertiendo && esVino;

            if (puedeServirVino)
            {
                ButtonPromptManager.Instance.MostrarDoblePrompt("E", "SOLTAR", "ClickIzq", "SERVIR");
            }
        }
    }

    private void OnMouseExit()
    {
        if (ButtonPromptManager.Instance == null) return;

        if (ObjectSelected.hayObjetoAgarrado && ObjectSelected.objetoAgarradoActual != null)
        {
            GameObject objMano = ObjectSelected.objetoAgarradoActual.gameObject;
            bool esRotable = !objMano.CompareTag("Cuchillo") && !objMano.CompareTag("Cucharon") && !objMano.CompareTag("CucharaEspecias")
                             && !objMano.name.Contains("Cuchillo") && !objMano.name.Contains("Cucharon") && !objMano.name.Contains("Cucharita");

            if (esRotable)
            {
                ButtonPromptManager.Instance.MostrarDoblePrompt("E", "SOLTAR", "Rueda", "ROTAR");
            }
            else
            {
                ButtonPromptManager.Instance.MostrarPrompt("E", "SOLTAR");
            }
        }
        else
        {
            ButtonPromptManager.Instance.OcultarPrompts();
        }
    }

    private bool EsVinoDeArroz(GameObject obj)
    {
        Transform actual = obj != null ? obj.transform : null;
        while (actual != null)
        {
            if (actual.CompareTag("VinoArroz") || actual.name.Contains("VinoArroz") || actual.name.Contains("Vino"))
                return true;
            actual = actual.parent;
        }
        return false;
    }
}