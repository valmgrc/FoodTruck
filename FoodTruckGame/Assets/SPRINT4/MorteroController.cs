using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public enum TipoIngredienteMortero
{
    Ninguno,
    JengibrePicado,
    AjoPicado,
    CebollinPicado
}

public class MorteroController : MonoBehaviour
{
    public bool tieneJengibre = false;
    public int cantidadAjos = 0;
    public int ajosNecesarios = 3;
    public bool tieneCebollin = false;

    public bool estaMachacando = false;
    public bool pastaLista = false;
    public bool estaVaciando = false;

    public GameObject visualJengibreEnMortero;

    public GameObject[] visualesAjosEnMortero;
    public GameObject visualCebollinEnMortero;

    public GameObject planoPastaMachacada;

    public GameObject panelMinijuegoContainer;
    public Slider sliderProgresoMinijuego;
    public GameObject iconoFlechaGuia;
    public Transform puntoCentroMortero;
    public float girosNecesarios = 15f;
    public float velocidadRotacionPiedra = 300f;
    private float progresoActual = 0f;

    public ParticleSystem particulasMezclaEspesa;
    public float duracionVertido = 1.5f;

    public float anguloInclinacionLateral = -75f;
    public float distanciaInteraccion = 5f;
    public LayerMask mascaraWok = ~0;

    private ObjectSelected miObjectSelected;
    private Camera camaraJugador;
    private bool estaSiendoMirado = false;

    public bool TodosIngredientesListos => tieneJengibre && cantidadAjos >= ajosNecesarios && tieneCebollin;

    void Start()
    {
        camaraJugador = Camera.main;
        miObjectSelected = GetComponent<ObjectSelected>();

        ReiniciarMorteroCompleto();
    }

    void ReiniciarMorteroCompleto()
    {
        tieneJengibre = false;
        cantidadAjos = 0;
        tieneCebollin = false;
        estaMachacando = false;
        pastaLista = false;
        estaVaciando = false;
        progresoActual = 0f;

        ApagarTodosIngredientesCrudos();

        if (planoPastaMachacada != null) planoPastaMachacada.SetActive(false);
        if (panelMinijuegoContainer != null) panelMinijuegoContainer.SetActive(false);
        if (iconoFlechaGuia != null) iconoFlechaGuia.SetActive(false);

        if (miObjectSelected != null)
        {
            miObjectSelected.puedoInteractuar = true;
        }
    }

    void ApagarTodosIngredientesCrudos()
    {
        if (visualJengibreEnMortero != null) visualJengibreEnMortero.SetActive(false);
        if (visualCebollinEnMortero != null) visualCebollinEnMortero.SetActive(false);

        if (visualesAjosEnMortero != null)
        {
            foreach (GameObject ajoObj in visualesAjosEnMortero)
            {
                if (ajoObj != null) ajoObj.SetActive(false);
            }
        }
    }

    private void OnMouseEnter()
    {
        estaSiendoMirado = true;
    }

    private void OnMouseExit()
    {
        estaSiendoMirado = false;
    }

    void Update()
    {
        if (pastaLista && !estaMachacando && !estaVaciando && EsMorteroAgarrado())
        {
            DetectarYVaciarEnWok();
        }
    }

    bool EsMorteroAgarrado()
    {
        return miObjectSelected != null &&
               ObjectSelected.hayObjetoAgarrado &&
               ObjectSelected.objetoAgarradoActual == miObjectSelected;
    }

    void OnMouseDown()
    {
        if (estaMachacando || pastaLista || estaVaciando) return;

        if (ObjectSelected.hayObjetoAgarrado && ObjectSelected.objetoAgarradoActual != null)
        {
            GameObject objMano = ObjectSelected.objetoAgarradoActual.gameObject;
            TipoIngredienteMortero tipoDetectado = IdentificarIngrediente(objMano);

            if (tipoDetectado != TipoIngredienteMortero.Ninguno)
            {
                if (IntentarAgregarIngrediente(tipoDetectado))
                {
                    ObjectSelected.hayObjetoAgarrado = false;
                    ObjectSelected.objetoAgarradoActual = null;
                    Destroy(objMano);
                }
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (estaMachacando || pastaLista || estaVaciando) return;

        TipoIngredienteMortero tipoDetectado = IdentificarIngrediente(other.gameObject);
        if (tipoDetectado != TipoIngredienteMortero.Ninguno)
        {
            if (IntentarAgregarIngrediente(tipoDetectado))
            {
                ObjectSelected sel = other.GetComponent<ObjectSelected>();
                if (sel != null && ObjectSelected.objetoAgarradoActual == sel)
                {
                    ObjectSelected.hayObjetoAgarrado = false;
                    ObjectSelected.objetoAgarradoActual = null;
                }
                Destroy(other.gameObject);
            }
        }
    }

    TipoIngredienteMortero IdentificarIngrediente(GameObject obj)
    {
        string nombreLower = obj.name.ToLower();

        if (nombreLower.Contains("jengibre")) return TipoIngredienteMortero.JengibrePicado;
        if (nombreLower.Contains("ajo")) return TipoIngredienteMortero.AjoPicado;
        if (nombreLower.Contains("cebollin") || nombreLower.Contains("cebollin")) return TipoIngredienteMortero.CebollinPicado;

        return TipoIngredienteMortero.Ninguno;
    }

    bool IntentarAgregarIngrediente(TipoIngredienteMortero tipo)
    {
        if (tipo == TipoIngredienteMortero.JengibrePicado && !tieneJengibre)
        {
            tieneJengibre = true;
            if (visualJengibreEnMortero != null) visualJengibreEnMortero.SetActive(true);
            RevisarSiPuedeMachacar();
            return true;
        }

        if (tipo == TipoIngredienteMortero.AjoPicado && cantidadAjos < ajosNecesarios)
        {
            int indiceActual = cantidadAjos;
            cantidadAjos++;

            if (visualesAjosEnMortero != null && indiceActual < visualesAjosEnMortero.Length)
            {
                if (visualesAjosEnMortero[indiceActual] != null)
                {
                    visualesAjosEnMortero[indiceActual].SetActive(true);
                }
            }

            RevisarSiPuedeMachacar();
            return true;
        }

        if (tipo == TipoIngredienteMortero.CebollinPicado && !tieneCebollin)
        {
            tieneCebollin = true;
            if (visualCebollinEnMortero != null) visualCebollinEnMortero.SetActive(true);
            RevisarSiPuedeMachacar();
            return true;
        }

        return false;
    }

    void RevisarSiPuedeMachacar()
    {
        if (TodosIngredientesListos && !estaMachacando && !pastaLista)
        {
            StartCoroutine(RutinaMinijuegoMachacar());
        }
    }

    IEnumerator RutinaMinijuegoMachacar()
    {
        estaMachacando = true;
        progresoActual = 0f;

        if (panelMinijuegoContainer != null) panelMinijuegoContainer.SetActive(true);
        if (sliderProgresoMinijuego != null)
        {
            sliderProgresoMinijuego.minValue = 0f;
            sliderProgresoMinijuego.maxValue = girosNecesarios;
            sliderProgresoMinijuego.value = 0f;
        }
        if (iconoFlechaGuia != null) iconoFlechaGuia.SetActive(true);

        bool primerGiroHecho = false;

        while (progresoActual < girosNecesarios)
        {
            if (PiedraMortero.piedraEnMano && estaSiendoMirado && Input.GetMouseButton(0))
            {
                float deltaMouseX = Input.GetAxis("Mouse X");
                float deltaMouseY = Input.GetAxis("Mouse Y");
                float movimientoMagnitud = Mathf.Abs(deltaMouseX) + Mathf.Abs(deltaMouseY);

                if (movimientoMagnitud > 0.1f)
                {
                    progresoActual += movimientoMagnitud * Time.deltaTime * 5f;
                    if (sliderProgresoMinijuego != null) sliderProgresoMinijuego.value = progresoActual;

                    if (!primerGiroHecho)
                    {
                        primerGiroHecho = true;
                        if (iconoFlechaGuia != null) iconoFlechaGuia.SetActive(false);
                    }

                    PiedraMortero piedra = FindObjectOfType<PiedraMortero>();
                    if (piedra != null && puntoCentroMortero != null)
                    {
                        piedra.transform.RotateAround(puntoCentroMortero.position, Vector3.up, velocidadRotacionPiedra * Time.deltaTime);
                    }
                }
            }

            yield return null;
        }

        estaMachacando = false;
        pastaLista = true;

        if (panelMinijuegoContainer != null) panelMinijuegoContainer.SetActive(false);
        if (iconoFlechaGuia != null) iconoFlechaGuia.SetActive(false);

        ApagarTodosIngredientesCrudos();
        if (planoPastaMachacada != null) planoPastaMachacada.SetActive(true);
    }

    void DetectarYVaciarEnWok()
    {
        if (camaraJugador == null) camaraJugador = Camera.main;
        if (camaraJugador == null) return;

        Ray ray = camaraJugador.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, distanciaInteraccion, mascaraWok))
        {
            WokController wokDetectado = hit.collider.GetComponentInParent<WokController>();
            bool esWok = hit.collider.CompareTag("Wok") ||
                         hit.collider.name.ToLower().Contains("wok") ||
                         wokDetectado != null;

            if (esWok)
            {
                if (ButtonPromptManager.Instance != null)
                {
                    ButtonPromptManager.Instance.MostrarPrompt("ClickIzq", "VACIAR EN WOK");
                }

                if (Input.GetMouseButtonDown(0))
                {
                    StartCoroutine(RutinaVaciarEnWok(hit.collider.gameObject, wokDetectado));
                }
            }
        }
    }

    IEnumerator RutinaVaciarEnWok(GameObject objetoWok, WokController wokScript)
    {
        estaVaciando = true;

        if (ButtonPromptManager.Instance != null)
        {
            ButtonPromptManager.Instance.OcultarPrompts();
        }

        if (camaraJugador == null) camaraJugador = Camera.main;
        Vector3 ejeLateralVista = camaraJugador != null ? camaraJugador.transform.forward : Vector3.forward;

        Quaternion rotacionInicialWorld = transform.rotation;
        Quaternion rotacionLadeadaWorld = Quaternion.AngleAxis(anguloInclinacionLateral, ejeLateralVista) * rotacionInicialWorld;

        float tiempoInclinacion = Mathf.Min(0.35f, duracionVertido * 0.25f);
        float t = 0f;
        while (t < tiempoInclinacion)
        {
            t += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(rotacionInicialWorld, rotacionLadeadaWorld, t / tiempoInclinacion);
            yield return null;
        }
        transform.rotation = rotacionLadeadaWorld;

        if (particulasMezclaEspesa != null)
        {
            particulasMezclaEspesa.Play();
        }

        float tiempoVertiendo = Mathf.Max(0.2f, duracionVertido - (tiempoInclinacion * 2f));
        yield return new WaitForSeconds(tiempoVertiendo);

        if (planoPastaMachacada != null)
        {
            planoPastaMachacada.SetActive(false);
        }

        if (wokScript != null)
        {
            wokScript.RecibirPastaMortero();
        }
        else if (objetoWok != null)
        {
            objetoWok.SendMessage("RecibirPastaMortero", SendMessageOptions.DontRequireReceiver);
        }

        if (particulasMezclaEspesa != null)
        {
            particulasMezclaEspesa.Stop();
        }

        t = 0f;
        while (t < tiempoInclinacion)
        {
            t += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(rotacionLadeadaWorld, rotacionInicialWorld, t / tiempoInclinacion);
            yield return null;
        }
        transform.rotation = rotacionInicialWorld;

        ReiniciarMorteroCompleto();
    }
}