using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlatoLargoController : MonoBehaviour
{
    public Transform puntoPescado;
    public GameObject planoVino;
    public Transform puntoVinoVacio;
    public Transform puntoVinoLleno;
    public float duracionVertido = 4f;

    public float anguloInclinacionVino = -75f;

    public bool tienePescado = false;
    public bool tieneVino = false;
    public bool estaVertiendo = false;
    public GameObject pescadoColocadoActual;

    public bool tieneSal = false;

    public Material materialPescadoSazonado;


    public GameObject panelMinijuegoContainer;
    public Slider sliderProgresoMinijuego;
    public GameObject iconoFlechaGuia;
    public float girosNecesarios = 15f;
    public bool estaFrotando = false;
    public bool pescadoSazonado = false;

    private float progresoActual = 0f;
    private bool estaSiendoMirado = false;
    public bool estaMarinado = false;

    void Start()
    {
        pescadoSazonado = false;
        estaMarinado = false;

        if (planoVino != null)
        {
            planoVino.SetActive(false);
        }

        if (panelMinijuegoContainer != null)
        {
            panelMinijuegoContainer.SetActive(false);
        }

        if (iconoFlechaGuia != null)
        {
            iconoFlechaGuia.SetActive(false);
        }
    }

    private void OnMouseEnter()
    {
        estaSiendoMirado = true;
    }

    private void OnMouseExit()
    {
        estaSiendoMirado = false;

        if (!estaFrotando && ButtonPromptManager.Instance != null)
        {
            ButtonPromptManager.Instance.OcultarPrompts();
        }
    }

    public void ColocarPescado(ObjectSelected pescadoSeleccionado)
    {
        if (tienePescado || pescadoSeleccionado == null) return;

        pescadoSeleccionado.Drop();

        GameObject objPescado = pescadoSeleccionado.gameObject;
        objPescado.transform.SetParent(puntoPescado);
        objPescado.transform.localPosition = Vector3.zero;
        objPescado.transform.localRotation = Quaternion.identity;

        Rigidbody rb = objPescado.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.detectCollisions = false;
        }

        pescadoSeleccionado.puedoInteractuar = false;
        Collider col = objPescado.GetComponent<Collider>();
        if (col != null) col.enabled = false;

        pescadoColocadoActual = objPescado;
        tienePescado = true;
        pescadoSazonado = false;
        estaMarinado = false;

        if (TutorialManager2.Instance != null)
        {
            TutorialManager2.Instance.NotificarPescadoEnTabla();
        }

        if (ButtonPromptManager.Instance != null)
        {
            ButtonPromptManager.Instance.OcultarPrompts();
        }
    }

    public void IniciarVertidoVino(ObjectSelected botellaVino)
    {
        if (!tienePescado || tieneVino || estaVertiendo || botellaVino == null) return;
        StartCoroutine(RutinaVertidoVino(botellaVino.gameObject));
    }

    private IEnumerator RutinaVertidoVino(GameObject botella)
    {
        estaVertiendo = true;

        if (ButtonPromptManager.Instance != null)
        {
            ButtonPromptManager.Instance.OcultarPrompts();
        }

        Camera cam = Camera.main;
        Vector3 ejeLateralVista = cam != null ? cam.transform.forward : Vector3.forward;

        Quaternion rotacionInicialWorld = botella.transform.rotation;
        Quaternion rotacionLadeadaWorld = Quaternion.AngleAxis(anguloInclinacionVino, ejeLateralVista) * rotacionInicialWorld;

        ParticleSystem particulasLiquido = botella.GetComponentInChildren<ParticleSystem>();

        float tInclinacion = 0f;
        while (tInclinacion < 0.4f)
        {
            tInclinacion += Time.deltaTime;
            botella.transform.rotation = Quaternion.Slerp(rotacionInicialWorld, rotacionLadeadaWorld, tInclinacion / 0.4f);
            yield return null;
        }
        botella.transform.rotation = rotacionLadeadaWorld;

        if (particulasLiquido != null) particulasLiquido.Play();

        if (planoVino != null && puntoVinoVacio != null)
        {
            planoVino.transform.position = puntoVinoVacio.position;
            planoVino.SetActive(true);
        }

        float tiempoRestante = duracionVertido - 0.8f;
        float tiempoTranscurrido = 0f;

        while (tiempoTranscurrido < tiempoRestante)
        {
            tiempoTranscurrido += Time.deltaTime;
            float porcentaje = Mathf.Clamp01(tiempoTranscurrido / tiempoRestante);

            if (planoVino != null && puntoVinoVacio != null && puntoVinoLleno != null)
            {
                planoVino.transform.position = Vector3.Lerp(puntoVinoVacio.position, puntoVinoLleno.position, porcentaje);
            }

            yield return null;
        }

        if (planoVino != null && puntoVinoLleno != null)
        {
            planoVino.transform.position = puntoVinoLleno.position;
        }

        if (particulasLiquido != null) particulasLiquido.Stop();

        float tRegreso = 0f;
        while (tRegreso < 0.4f)
        {
            tRegreso += Time.deltaTime;
            botella.transform.rotation = Quaternion.Slerp(rotacionLadeadaWorld, rotacionInicialWorld, tRegreso / 0.4f);
            yield return null;
        }

        botella.transform.rotation = rotacionInicialWorld;
        tieneVino = true;
        estaVertiendo = false;

        RevisarIniciarMinijuegoFrotar();
    }

    public void AplicarSal(ObjectSelected cucharaObj)
    {
        if (!tienePescado || !tieneVino || tieneSal || cucharaObj == null) return;

        CucharitaEspecias cucharaEspecias = cucharaObj.GetComponent<CucharitaEspecias>();
        if (cucharaEspecias != null && cucharaEspecias.tieneSalCargada)
        {
            StartCoroutine(RutinaAplicarSal(cucharaEspecias));
        }
    }

    private IEnumerator RutinaAplicarSal(CucharitaEspecias cuchara)
    {
        yield return StartCoroutine(cuchara.EspolvorearSalRutina());

        tieneSal = true;

        RevisarIniciarMinijuegoFrotar();
    }

    private void RevisarIniciarMinijuegoFrotar()
    {
        if (tienePescado && tieneVino && tieneSal && !estaFrotando && !pescadoSazonado)
        {
            StartCoroutine(RutinaMinijuegoFrotar());
        }
    }

    private IEnumerator RutinaMinijuegoFrotar()
    {
        estaFrotando = true;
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
            bool sinNadaEnMano = !ObjectSelected.hayObjetoAgarrado && ObjectSelected.objetoAgarradoActual == null;

            if (sinNadaEnMano && estaSiendoMirado && Input.GetMouseButton(0))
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
                }
            }

            yield return null;
        }

        estaFrotando = false;
        pescadoSazonado = true;
        estaMarinado = true;

        if (panelMinijuegoContainer != null) panelMinijuegoContainer.SetActive(false);
        if (iconoFlechaGuia != null) iconoFlechaGuia.SetActive(false);

        if (planoVino != null)
        {
            planoVino.SetActive(false);
        }

        if (pescadoColocadoActual != null)
        {
            if (materialPescadoSazonado != null)
            {
                Renderer[] renderers = pescadoColocadoActual.GetComponentsInChildren<Renderer>(true);
                foreach (Renderer r in renderers)
                {
                    r.material = materialPescadoSazonado;
                }
            }

            pescadoColocadoActual.transform.SetParent(null);

            Collider[] cols = pescadoColocadoActual.GetComponentsInChildren<Collider>(true);
            foreach (Collider c in cols)
            {
                c.enabled = true;
            }

            Rigidbody rb = pescadoColocadoActual.GetComponentInChildren<Rigidbody>(true);
            if (rb != null)
            {
                rb.detectCollisions = true;
            }

            ObjectSelected selPescado = pescadoColocadoActual.GetComponentInChildren<ObjectSelected>(true);
            if (selPescado != null)
            {
                selPescado.enabled = true;
                selPescado.puedoInteractuar = true;
            }

            Behaviour[] componentes = pescadoColocadoActual.GetComponentsInChildren<Behaviour>(true);
            foreach (Behaviour comp in componentes)
            {
                if (comp != null && comp.GetType().Name.ToLower().Contains("outline"))
                {
                    comp.enabled = true;
                }
            }
        }

        if (ButtonPromptManager.Instance != null)
        {
            ButtonPromptManager.Instance.OcultarPrompts();
        }
    }
}