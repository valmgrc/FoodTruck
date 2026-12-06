using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class ClienteController : MonoBehaviour
{
    private Vector3 destinoActual;
    private bool esperandoEnPunto = false;
    public float velocidadCaminata = 2.5f;

    [Header("Eje del Modelo")]
    [Tooltip("Déjalo en 0 si el modelo ya está de pie; cámbialo solo si el mesh base requiere rotación en X")]
    public float rotacionBaseX = 0f;

    private float anguloYawActual = 0f;

    [Header("Audio de Llegada")]
    public AudioSource audioSourceCliente;
    public AudioClip sonidoCampanaDestino;
    [Range(0f, 1f)] public float volumenCampana = 1f;

    [Header("UI de Pedido")]
    public GameObject panelPedidoUI;
    public Image imagenPlato;
    public Image imagenModalidad;
    public TextMeshProUGUI textoContemporizador;
    public Vector3 offsetPantalla = new Vector3(0, 2f, 0);
    private Camera camaraJugador;

    [HideInInspector] public int idPuntoAsignado;
    [HideInInspector] public GeneradorClientes generadorRef;
    [HideInInspector] public Transform puntoSalidaAsignado;

    public Sprite[] spritesPlatos;
    public Sprite spritePescado;
    public Sprite[] spritesModalidades;

    private Sprite spritePlatoElegido;
    private int modalidadSeleccionadaIndex = 0; // 0 = Bowl, 1 = Caja

    public float tiempoMaximoEspera = 30f;
    private float tiempoRestante;
    private Coroutine corutinaTemporizador;

    private Outline outline;

    private bool intentoFallidoPrevio = false;

    [Header("Prefabs de Recompensa")]
    public GameObject prefabMuchasMonedas;
    public GameObject prefabPocasMonedas;

    private void Awake()
    {
        camaraJugador = Camera.main;
        outline = GetComponent<Outline>();
        if (outline != null) outline.enabled = false;

        if (audioSourceCliente == null)
        {
            audioSourceCliente = GetComponent<AudioSource>();
            if (audioSourceCliente == null)
            {
                audioSourceCliente = gameObject.AddComponent<AudioSource>();
                audioSourceCliente.playOnAwake = false;
            }
        }
    }

    public void InicializarCliente(Vector3 puntoDestino)
    {
        destinoActual = puntoDestino;

        Vector3 dirInicial = destinoActual - transform.position;
        dirInicial.y = 0f;
        if (dirInicial.sqrMagnitude > 0.001f)
        {
            anguloYawActual = Quaternion.LookRotation(dirInicial.normalized).eulerAngles.y;
        }
        AplicarRotacionVertical(anguloYawActual);

        if (panelPedidoUI != null) panelPedidoUI.SetActive(false);

        ElegirPedidoSegunEscena();
        StartCoroutine(RutinaMoverAlDestino());
    }

    void AplicarRotacionVertical(float yaw)
    {
        anguloYawActual = yaw;
        transform.rotation = Quaternion.Euler(rotacionBaseX, anguloYawActual, 0f);
    }

    void LateUpdate()
    {
        transform.rotation = Quaternion.Euler(rotacionBaseX, anguloYawActual, 0f);
    }

    void ObtenerContenedoresEnMano(
        out ControladorBowl bowl,
        out ControladorBowlPescado bowlPescado,
        out ControladorCajaLlevar caja,
        out ControladorCajaescado cajaPescado,
        out bool tieneBowlLleno,
        out bool tieneCajaLlena)
    {
        bowl = null;
        bowlPescado = null;
        caja = null;
        cajaPescado = null;
        tieneBowlLleno = false;
        tieneCajaLlena = false;

        if (!ObjectSelected.hayObjetoAgarrado || ObjectSelected.objetoAgarradoActual == null) return;

        GameObject objMano = ObjectSelected.objetoAgarradoActual.gameObject;
        bowl = objMano.GetComponent<ControladorBowl>();
        bowlPescado = objMano.GetComponent<ControladorBowlPescado>();
        caja = objMano.GetComponent<ControladorCajaLlevar>();
        cajaPescado = objMano.GetComponent<ControladorCajaescado>();

        tieneBowlLleno = (bowl != null && bowl.estaLleno) || (bowlPescado != null && bowlPescado.estaLleno);
        tieneCajaLlena = (caja != null && caja.estaLleno) || (cajaPescado != null && cajaPescado.estaLleno);
    }

    void Update()
    {
        if (camaraJugador == null) camaraJugador = Camera.main;

        if (esperandoEnPunto && panelPedidoUI != null && panelPedidoUI.activeSelf && camaraJugador != null)
        {
            Vector3 posicionPantalla = camaraJugador.WorldToScreenPoint(transform.position + offsetPantalla);
            if (posicionPantalla.z > 0)
            {
                panelPedidoUI.transform.position = posicionPantalla;
            }
        }

        if (esperandoEnPunto && camaraJugador != null)
        {
            Ray ray = camaraJugador.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 6f))
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform))
                {
                    if (outline != null) outline.enabled = true;

                    ControladorBowl bowl;
                    ControladorBowlPescado bowlPescado;
                    ControladorCajaLlevar caja;
                    ControladorCajaescado cajaPescado;
                    bool tieneBowlLleno;
                    bool tieneCajaLlena;

                    ObtenerContenedoresEnMano(
                        out bowl,
                        out bowlPescado,
                        out caja,
                        out cajaPescado,
                        out tieneBowlLleno,
                        out tieneCajaLlena
                    );

                    if (tieneBowlLleno || tieneCajaLlena)
                    {
                        if (ButtonPromptManager.Instance != null)
                        {
                            ButtonPromptManager.Instance.MostrarPrompt("ClickIzq", "ENTREGAR");
                        }

                        if (Input.GetMouseButtonDown(0))
                        {
                            ProcesarEntrega(bowl, bowlPescado, caja, cajaPescado);
                        }
                    }
                    return;
                }
            }

            if (outline != null) outline.enabled = false;
        }
    }

    void ProcesarEntrega(
        ControladorBowl bowl,
        ControladorBowlPescado bowlPescado,
        ControladorCajaLlevar caja,
        ControladorCajaescado cajaPescado)
    {
        bool esBowlValido = (bowl != null && bowl.estaLleno) || (bowlPescado != null && bowlPescado.estaLleno);
        bool esCajaValida = (caja != null && caja.estaLleno) || (cajaPescado != null && cajaPescado.estaLleno);

        bool entregaCorrecta = false;

        if (modalidadSeleccionadaIndex == 0 && esBowlValido) entregaCorrecta = true;
        else if (modalidadSeleccionadaIndex == 1 && esCajaValida) entregaCorrecta = true;

        if (entregaCorrecta)
        {
            ObjectSelected objEntregadoSel = ObjectSelected.objetoAgarradoActual;
            GameObject objetoComida = null;

            if (modalidadSeleccionadaIndex == 0)
            {
                if (bowl != null && bowl.estaLleno) objetoComida = bowl.gameObject;
                else if (bowlPescado != null && bowlPescado.estaLleno) objetoComida = bowlPescado.gameObject;
            }
            else if (modalidadSeleccionadaIndex == 1)
            {
                if (caja != null && caja.estaLleno) objetoComida = caja.gameObject;
                else if (cajaPescado != null && cajaPescado.estaLleno) objetoComida = cajaPescado.gameObject;
            }

            if (objEntregadoSel != null)
            {
                objEntregadoSel.LimpiarAgarreEntrega();
            }

            ObjectSelected.hayObjetoAgarrado = false;
            ObjectSelected.objetoAgarradoActual = null;

            if (objetoComida != null)
            {
                Destroy(objetoComida);
            }

            FinalizarAtencionConEntrega();
        }
        else
        {
            intentoFallidoPrevio = true;
            tiempoRestante -= 5f;

            if (textoContemporizador != null)
            {
                textoContemporizador.text = Mathf.Max(0, Mathf.CeilToInt(tiempoRestante)).ToString() + "s";
            }

            if (tiempoRestante <= 0f)
            {
                FinalizarPorTiempoAgotado();
            }
        }
    }

    void ElegirPedidoSegunEscena()
    {
        bool hayWokEnEscena = FindObjectOfType<WokController>() != null;

        if (hayWokEnEscena && spritePescado != null)
        {
            spritePlatoElegido = spritePescado;
        }
        else if (spritesPlatos != null && spritesPlatos.Length > 0)
        {
            spritePlatoElegido = spritesPlatos[0];
        }
        else
        {
            spritePlatoElegido = spritePescado;
        }

        if (spritesModalidades != null && spritesModalidades.Length > 0)
        {
            modalidadSeleccionadaIndex = Random.Range(0, spritesModalidades.Length);
        }
    }

    void ReproducirCampanaDestino()
    {
        if (sonidoCampanaDestino == null) return;

        if (audioSourceCliente != null)
        {
            audioSourceCliente.PlayOneShot(sonidoCampanaDestino, volumenCampana);
        }
        else
        {
            AudioSource.PlayClipAtPoint(sonidoCampanaDestino, transform.position, volumenCampana);
        }
    }

    IEnumerator RutinaMoverAlDestino()
    {
        esperandoEnPunto = false;

        yield return StartCoroutine(CaminarHaciaPunto(destinoActual));

        transform.position = new Vector3(destinoActual.x, transform.position.y, destinoActual.z);
        AplicarRotacionVertical(anguloYawActual);
        esperandoEnPunto = true;

        ReproducirCampanaDestino();
        MostrarPedido();

        corutinaTemporizador = StartCoroutine(RutinaContadorPaciencia());
    }

    void MostrarPedido()
    {
        if (panelPedidoUI != null)
        {
            panelPedidoUI.SetActive(true);
            tiempoRestante = tiempoMaximoEspera;

            if (imagenPlato != null && spritePlatoElegido != null)
            {
                imagenPlato.sprite = spritePlatoElegido;
            }

            if (imagenModalidad != null && spritesModalidades != null && spritesModalidades.Length > 0)
            {
                imagenModalidad.sprite = spritesModalidades[modalidadSeleccionadaIndex];
            }
        }
    }

    IEnumerator RutinaContadorPaciencia()
    {
        while (esperandoEnPunto && tiempoRestante > 0f)
        {
            tiempoRestante -= Time.deltaTime;

            if (textoContemporizador != null)
            {
                textoContemporizador.text = Mathf.Max(0, Mathf.CeilToInt(tiempoRestante)).ToString() + "s";
            }

            yield return null;
        }

        if (esperandoEnPunto)
        {
            FinalizarPorTiempoAgotado();
        }
    }

    private void OnMouseEnter()
    {
        if (!esperandoEnPunto) return;

        if (outline != null) outline.enabled = true;

        ControladorBowl bowl;
        ControladorBowlPescado bowlPescado;
        ControladorCajaLlevar caja;
        ControladorCajaescado cajaPescado;
        bool tieneBowlLleno;
        bool tieneCajaLlena;

        ObtenerContenedoresEnMano(
            out bowl,
            out bowlPescado,
            out caja,
            out cajaPescado,
            out tieneBowlLleno,
            out tieneCajaLlena
        );

        if (ButtonPromptManager.Instance != null && (tieneBowlLleno || tieneCajaLlena))
        {
            ButtonPromptManager.Instance.MostrarPrompt("ClickIzq", "ENTREGAR");
        }
    }

    private void OnMouseExit()
    {
        if (outline != null) outline.enabled = false;

        if (ButtonPromptManager.Instance != null)
        {
            ButtonPromptManager.Instance.OcultarPrompts();
        }
    }

    void CerrarUIAtencion()
    {
        esperandoEnPunto = false;

        if (corutinaTemporizador != null)
        {
            StopCoroutine(corutinaTemporizador);
        }

        if (panelPedidoUI != null) panelPedidoUI.SetActive(false);
        if (outline != null) outline.enabled = false;

        if (ButtonPromptManager.Instance != null)
        {
            ButtonPromptManager.Instance.OcultarPrompts();
        }
    }

    void FinalizarPorTiempoAgotado()
    {
        CerrarUIAtencion();

        if (generadorRef != null)
        {
            generadorRef.LiberarPunto(idPuntoAsignado);
        }

        StartCoroutine(RutinaRetiroCliente());
    }

    void FinalizarAtencionConEntrega()
    {
        CerrarUIAtencion();
        StartCoroutine(RutinaPostEntrega());
    }

    IEnumerator RutinaPostEntrega()
    {
        bool aciertoAlPrimerIntento = !intentoFallidoPrevio;
        AplicarRotacionVertical(anguloYawActual);

        if (MonedasManager.Instance != null)
        {
            MonedasManager.Instance.AgregarMonedasPorEntrega(aciertoAlPrimerIntento);
        }

        if (generadorRef != null)
        {
            Transform puntoDondeDejarMonedas = (idPuntoAsignado == 1) ? generadorRef.puntoMonedas1 : generadorRef.puntoMonedas2;
            GameObject prefabAUsar = aciertoAlPrimerIntento ? prefabMuchasMonedas : prefabPocasMonedas;

            if (puntoDondeDejarMonedas != null && prefabAUsar != null)
            {
                Instantiate(prefabAUsar, puntoDondeDejarMonedas.position, puntoDondeDejarMonedas.rotation);
            }

            generadorRef.LiberarPunto(idPuntoAsignado);
        }

        yield return StartCoroutine(RutinaRetiroCliente());
    }

    IEnumerator CaminarHaciaPunto(Vector3 objetivo)
    {
        Vector3 objetivoPlano = new Vector3(objetivo.x, transform.position.y, objetivo.z);

        while (Vector3.Distance(transform.position, objetivoPlano) > 0.1f)
        {
            Vector3 direccion = objetivoPlano - transform.position;
            direccion.y = 0f;

            if (direccion.sqrMagnitude > 0.0001f)
            {
                float yawObjetivo = Quaternion.LookRotation(direccion.normalized).eulerAngles.y;
                float yawSuave = Mathf.LerpAngle(anguloYawActual, yawObjetivo, Time.deltaTime * 8f);
                AplicarRotacionVertical(yawSuave);
            }

            transform.position = Vector3.MoveTowards(transform.position, objetivoPlano, velocidadCaminata * Time.deltaTime);
            yield return null;
        }

        transform.position = objetivoPlano;
        AplicarRotacionVertical(anguloYawActual);
    }

    IEnumerator RutinaRetiroCliente()
    {
        AplicarRotacionVertical(anguloYawActual);

        if (puntoSalidaAsignado != null)
        {
            yield return StartCoroutine(CaminarHaciaPunto(puntoSalidaAsignado.position));
            Destroy(gameObject);
            yield break;
        }

        float tiempoRotacion = 0.5f;
        float transcurridos = 0f;
        float yawInicial = anguloYawActual;
        float yawFinal = yawInicial + 180f;

        while (transcurridos < tiempoRotacion)
        {
            transcurridos += Time.deltaTime;
            float yawActual = Mathf.LerpAngle(yawInicial, yawFinal, transcurridos / tiempoRotacion);
            AplicarRotacionVertical(yawActual);
            yield return null;
        }

        AplicarRotacionVertical(yawFinal);
        Vector3 direccionSalida = Quaternion.Euler(0f, yawFinal, 0f) * Vector3.forward;

        float tiempoCaminata = 5f;
        transcurridos = 0f;
        while (transcurridos < tiempoCaminata)
        {
            transcurridos += Time.deltaTime;
            transform.position += direccionSalida * (velocidadCaminata * Time.deltaTime);
            yield return null;
        }

        Destroy(gameObject);
    }
}