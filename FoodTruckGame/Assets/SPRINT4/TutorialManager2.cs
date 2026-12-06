using DentedPixel;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TutorialManager2 : MonoBehaviour
{
    public static TutorialManager2 Instance;
    public GameObject panelQuest1;
    public TextMeshProUGUI textoTitulo1;
    public TextMeshProUGUI textoContenido1;
    private CanvasGroup canvasGroup1;

    public GameObject panelQuest2;
    public TextMeshProUGUI textoTitulo2;
    public TextMeshProUGUI textoContenido2;
    private CanvasGroup canvasGroup2;

    public GameObject panelRecetarioVisual;
    public GameObject panelEmpaquetadoVisual;
    public GameObject iconoTooltipTeclaN;
    private bool recetarioAbierto = false;
    private bool enFasePedidos = false;

    public float duracionFade = 0.3f;
    public float duracionTipSinLimiteTiempo = 6f;

    public GameObject panelFadeNegro;
    public CanvasGroup canvasGroupFade;
    public Transform puntoInicioPreparacion;
    public TextMeshProUGUI textoPreparate;

    public GameObject panelPopUpConfirmarCarrito;
    public GameObject panelPopUpCocina;

    public GameObject tooltipTeclaP;
    public MonoBehaviour scriptMovimientoJugador;
    private bool popUpCocinaAbierto = false;
    private bool confirmacionCarritoAbierta = false;
    private bool esperandoAbrirFoodTruck = false;

    public GeneradorClientes generadorClientes;
    public Transform jugadorTransform;
    public Transform puntoInicioClientes;

    public List<GameObject> objetosADesactivar = new List<GameObject>();
    public List<GameObject> objetosGuiaOrganizacion = new List<GameObject>(); // pa que no se vea su outline de los fijos

    public int totalVentanas = 2;
    private int ventanasAbiertas = 0;
    [HideInInspector] public bool esperandoAperturaVentanas = false;

    private bool enFaseCocinaActiva = false;
    private bool misionRecetarioActiva = false;
    private bool misionEmpaquetadoActiva = false;

    private bool misionConseguirPescadoActiva = false;
    private bool misionMachacarActiva = false;
    private bool misionServirActiva = false;

    private MorteroController morteroRef;
    private bool transicionIniciada = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        canvasGroup1 = panelQuest1.GetComponent<CanvasGroup>();
        if (canvasGroup1 == null) canvasGroup1 = panelQuest1.AddComponent<CanvasGroup>();

        canvasGroup2 = panelQuest2.GetComponent<CanvasGroup>();
        if (canvasGroup2 == null) canvasGroup2 = panelQuest2.AddComponent<CanvasGroup>();
    }

    void Start()
    {
        Time.timeScale = 1f;
        morteroRef = FindObjectOfType<MorteroController>();

        BloquearObjetoOrganizacion();

        ActivarMisionOrganizacion();
        Invoke("ActivarMisionRecetario", 1.5f);

        if (panelFadeNegro != null)
        {
            panelFadeNegro.SetActive(false);
            if (canvasGroupFade != null) canvasGroupFade.alpha = 0f;
        }
        if (generadorClientes != null) generadorClientes.enabled = false;
        if (textoPreparate != null) textoPreparate.gameObject.SetActive(false);

        if (panelPopUpCocina != null) panelPopUpCocina.SetActive(false);
        if (panelPopUpConfirmarCarrito != null) panelPopUpConfirmarCarrito.SetActive(false);
        if (tooltipTeclaP != null) tooltipTeclaP.SetActive(false);
        if (panelEmpaquetadoVisual != null) panelEmpaquetadoVisual.SetActive(false);
    }

    void Update()
    {
        if (popUpCocinaAbierto)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                CerrarPopUpCocina();
            }
            return;
        }

        if (confirmacionCarritoAbierta)
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                ConfirmarAbrirCarrito();
            }
            else if (Input.GetKeyDown(KeyCode.E))
            {
                CancelarAbrirCarrito();
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.N))
        {
            recetarioAbierto = !recetarioAbierto;

            GameObject panelActivoN = enFasePedidos ? panelEmpaquetadoVisual : panelRecetarioVisual;

            if (panelActivoN != null)
            {
                panelActivoN.SetActive(recetarioAbierto);
            }

            if (recetarioAbierto)
            {
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;

                if (!enFasePedidos && misionRecetarioActiva)
                {
                    misionRecetarioActiva = false;
                    OcultarQuest(2);
                }
                else if (enFasePedidos && misionEmpaquetadoActiva)
                {
                    misionEmpaquetadoActiva = false;
                    OcultarQuest(2);
                }
            }
        }

        if (esperandoAbrirFoodTruck && !recetarioAbierto)
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                AbrirConfirmacionCarrito();
            }
        }

        if (esperandoAperturaVentanas && Input.GetMouseButtonDown(0) && !recetarioAbierto)
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                Ray ray = cam.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 6f))
                {
                    VentanaPedidos ventana = hit.collider.GetComponentInParent<VentanaPedidos>();
                    if (ventana != null && !ventana.estaAbierta)
                    {
                        ventana.AbrirVentana();
                    }
                }
            }
        }

        if (enFaseCocinaActiva && !enFasePedidos)
        {
            ActualizarTooltipsDinamicosCocina();
        }
    }

    void ActualizarTooltipsDinamicosCocina()
    {
        if (misionConseguirPescadoActiva && SosteniendoPescado())
        {
            misionConseguirPescadoActiva = false;
            OcultarQuest(1);
        }

        if (morteroRef == null) morteroRef = FindObjectOfType<MorteroController>();
        if (morteroRef != null)
        {
            if (!misionMachacarActiva && morteroRef.TodosIngredientesListos && !morteroRef.estaMachacando && !morteroRef.pastaLista)
            {
                misionMachacarActiva = true;
                MostrarQuestMachacarIngredientes();
            }
            else if (misionMachacarActiva && (morteroRef.estaMachacando || morteroRef.pastaLista))
            {
                misionMachacarActiva = false;
                OcultarQuestMachacarIngredientes();
            }
        }
    }

    bool SosteniendoPescado()
    {
        if (!ObjectSelected.hayObjetoAgarrado || ObjectSelected.objetoAgarradoActual == null)
            return false;

        Transform actual = ObjectSelected.objetoAgarradoActual.transform;
        while (actual != null)
        {
            if (actual.CompareTag("PescadoCortado")) return true;
            string n = actual.gameObject.name.ToLower();
            if (n.Contains("pescao") || n.Contains("pescado")) return true;
            actual = actual.parent;
        }
        return false;
    }

    void ActivarMisionRecetario()
    {
        misionRecetarioActiva = true;
        MostrarQuest(2, "Recetario", "Revisa tu receta nueva con la tecla N");
    }

    void ActivarMisionOrganizacion()
    {
        MostrarQuest(1, "Organización", "Haz clic en las cestas para sacar tus utensilios y acomodarlos");
    }

    void IniciarMisionesCocina()
    {
        enFaseCocinaActiva = true;

        misionConseguirPescadoActiva = true;
        MostrarQuest(1, "Preparación", "Comienza consiguiendo el pescado");

        MostrarTipTemporal(2, "Tip", "Prepara tu receta sin límite de tiempo", duracionTipSinLimiteTiempo);
    }

    public void MostrarQuestMachacarIngredientes()
    {
        MostrarQuest(2, "Mortero", "No olvides machacar tus ingredientes girando el mouse con click");
    }

    public void OcultarQuestMachacarIngredientes()
    {
        misionMachacarActiva = false;
        OcultarQuest(2);
    }

    public void NotificarIngredienteListoOSostenido()
    {
        if (misionConseguirPescadoActiva)
        {
            misionConseguirPescadoActiva = false;
            OcultarQuest(1);
        }
    }

    public void NotificarPescadoListoParaVoltear()
    {
        MostrarQuest(1, "Cocción", "El pescado está listo para voltear. Haz click al pescado con el cucharón");
    }

    public void OcultarQuestVoltearPescado()
    {
        OcultarQuest(1);
    }

    public void NotificarPlatilloWokListo()
    {
        misionServirActiva = true;
        MostrarQuest(1, "Servir", "Saca el pescado con el cucharón y sírvelo en la vasija");
    }

    public void NotificarSopaServida()
    {
        if (misionServirActiva)
        {
            misionServirActiva = false;
            OcultarQuest(1);
        }
    }

    public void IniciarTransicionDesdeOrganizacion(List<ObjetoEmpacado> objetosAcomodados)
    {
        StartCoroutine(RutinaTransicionDesdeOrganizacion(objetosAcomodados));
    }

    IEnumerator RutinaTransicionDesdeOrganizacion(List<ObjetoEmpacado> objetosAcomodados)
    {
        OcultarQuest(1);
        OcultarQuest(2);

        MostrarQuest(1, "Preparación", "Tu carrito está acomodado. Prepárate para cocinar.");
        yield return new WaitForSecondsRealtime(4f);
        OcultarQuest(1);

        if (panelFadeNegro != null && canvasGroupFade != null)
        {
            panelFadeNegro.SetActive(true);
            canvasGroupFade.alpha = 0f;
            LeanTween.cancel(panelFadeNegro);
            LeanTween.value(panelFadeNegro, 0f, 1f, 1.5f)
                .setIgnoreTimeScale(true)
                .setOnUpdate((float val) => { canvasGroupFade.alpha = val; });
        }

        yield return new WaitForSecondsRealtime(1.6f);

        if (jugadorTransform != null && puntoInicioPreparacion != null)
        {
            CharacterController controller = jugadorTransform.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;

            jugadorTransform.position = puntoInicioPreparacion.position;
            jugadorTransform.rotation = puntoInicioPreparacion.rotation;

            Camera camaraMain = Camera.main;
            if (camaraMain != null && camaraMain.transform.IsChildOf(jugadorTransform))
            {
                camaraMain.transform.rotation = puntoInicioPreparacion.rotation;
                camaraMain.transform.localRotation = Quaternion.identity;
            }

            Physics.SyncTransforms();

            if (controller != null) controller.enabled = true;
        }

        yield return new WaitForSecondsRealtime(0.5f);

        if (panelFadeNegro != null && canvasGroupFade != null)
        {
            LeanTween.cancel(panelFadeNegro);
            LeanTween.value(panelFadeNegro, 1f, 0f, 1.5f)
                .setIgnoreTimeScale(true)
                .setOnUpdate((float val) => { canvasGroupFade.alpha = val; })
                .setOnComplete(() => { panelFadeNegro.SetActive(false); });
        }

        yield return new WaitForSecondsRealtime(1.5f);

        if (objetosAcomodados != null)
        {
            foreach (var obj in objetosAcomodados)
            {
                if (obj != null) obj.ActivarParaCocina();
            }
        }
        HabilitarObjetoPreparacion();

        yield return new WaitForSecondsRealtime(1f);
        AbrirPopUpCocina();
    }

    void AbrirPopUpCocina()
    {
        if (panelPopUpCocina == null)
        {
            FinalizarCierrePopUp();
            return;
        }

        popUpCocinaAbierto = true;
        confirmacionCarritoAbierta = false;

        Time.timeScale = 0f;
        if (scriptMovimientoJugador != null)
        {
            scriptMovimientoJugador.enabled = false;
        }

        panelPopUpCocina.SetActive(true);
        LeanTween.cancel(panelPopUpCocina);
        panelPopUpCocina.transform.localScale = Vector3.zero;
        LeanTween.scale(panelPopUpCocina, Vector3.one, 0.45f)
            .setEaseOutBack()
            .setIgnoreTimeScale(true);
    }

    void CerrarPopUpCocina()
    {
        if (!popUpCocinaAbierto) return;
        popUpCocinaAbierto = false;

        if (panelPopUpCocina != null)
        {
            LeanTween.cancel(panelPopUpCocina);
            panelPopUpCocina.SetActive(false);
        }

        FinalizarCierrePopUp();
    }

    void FinalizarCierrePopUp()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (scriptMovimientoJugador != null)
        {
            scriptMovimientoJugador.enabled = true;
        }

        if (tooltipTeclaP != null)
        {
            tooltipTeclaP.SetActive(true);
        }
        esperandoAbrirFoodTruck = true;

        IniciarMisionesCocina();
    }

    void AbrirConfirmacionCarrito()
    {
        if (panelPopUpConfirmarCarrito == null)
        {
            AlPresionarAbrirFoodTruck();
            return;
        }

        esperandoAbrirFoodTruck = false;
        confirmacionCarritoAbierta = true;

        Time.timeScale = 0f;
        if (scriptMovimientoJugador != null)
        {
            scriptMovimientoJugador.enabled = false;
        }

        panelPopUpConfirmarCarrito.SetActive(true);
        LeanTween.cancel(panelPopUpConfirmarCarrito);
        panelPopUpConfirmarCarrito.transform.localScale = Vector3.zero;
        LeanTween.scale(panelPopUpConfirmarCarrito, Vector3.one, 0.35f)
            .setEaseOutBack()
            .setIgnoreTimeScale(true);
    }

    void ConfirmarAbrirCarrito()
    {
        if (!confirmacionCarritoAbierta) return;
        confirmacionCarritoAbierta = false;

        if (panelPopUpConfirmarCarrito != null)
        {
            LeanTween.cancel(panelPopUpConfirmarCarrito);
            panelPopUpConfirmarCarrito.SetActive(false);
        }

        AlPresionarAbrirFoodTruck();
    }

    void CancelarAbrirCarrito()
    {
        if (!confirmacionCarritoAbierta) return;
        confirmacionCarritoAbierta = false;

        if (panelPopUpConfirmarCarrito != null)
        {
            LeanTween.cancel(panelPopUpConfirmarCarrito);
            panelPopUpConfirmarCarrito.SetActive(false);
        }

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (scriptMovimientoJugador != null)
        {
            scriptMovimientoJugador.enabled = true;
        }

        if (tooltipTeclaP != null)
        {
            tooltipTeclaP.SetActive(true);
        }
        esperandoAbrirFoodTruck = true;
    }

    void BloquearObjetoOrganizacion()
    {
        foreach (GameObject obj in objetosGuiaOrganizacion)
        {
            if (obj == null) continue;

            ObjectSelected objSel = obj.GetComponent<ObjectSelected>();
            if (objSel != null)
            {
                objSel.puedoInteractuar = false;
                objSel.enabled = false;
            }

            Outline[] outlines = obj.GetComponentsInChildren<Outline>(true);
            foreach (Outline outl in outlines)
            {
                if (outl != null)
                {
                    outl.enabled = false;
                }
            }
        }
    }

    void HabilitarObjetoPreparacion()
    {
        foreach (GameObject obj in objetosGuiaOrganizacion)
        {
            if (obj == null) continue;

            ObjectSelected objSel = obj.GetComponent<ObjectSelected>();
            if (objSel != null)
            {
                objSel.enabled = true;
                objSel.puedoInteractuar = true;
            }
        }
    }

    public void NotificarPescadoEnTabla()
    {
        if (misionConseguirPescadoActiva)
        {
            misionConseguirPescadoActiva = false;
            OcultarQuest(1);
        }
    }

    public void AlPresionarAbrirFoodTruck()
    {
        if (transicionIniciada) return;

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (scriptMovimientoJugador != null)
        {
            scriptMovimientoJugador.enabled = true;
        }

        esperandoAbrirFoodTruck = false;
        confirmacionCarritoAbierta = false;

        if (tooltipTeclaP != null)
        {
            tooltipTeclaP.SetActive(false);
        }
        if (iconoTooltipTeclaN != null)
        {
            iconoTooltipTeclaN.SetActive(false);
        }

        if (recetarioAbierto)
        {
            recetarioAbierto = false;
            if (panelRecetarioVisual != null) panelRecetarioVisual.SetActive(false);
            if (panelEmpaquetadoVisual != null) panelEmpaquetadoVisual.SetActive(false);
        }

        transicionIniciada = true;
        StartCoroutine(RutinaTransicionClientes());
    }

    IEnumerator RutinaTransicionClientes()
    {
        Time.timeScale = 1f;
        OcultarQuest(1);
        OcultarQuest(2);

        if (panelFadeNegro != null && canvasGroupFade != null)
        {
            panelFadeNegro.SetActive(true);
            canvasGroupFade.alpha = 0f;
            LeanTween.cancel(panelFadeNegro);
            LeanTween.value(panelFadeNegro, 0f, 1f, 1.5f)
                .setIgnoreTimeScale(true)
                .setOnUpdate((float val) => { canvasGroupFade.alpha = val; });
        }

        yield return new WaitForSecondsRealtime(1.6f);

        if (jugadorTransform != null && puntoInicioClientes != null)
        {
            CharacterController controller = jugadorTransform.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;

            jugadorTransform.position = puntoInicioClientes.position;
            jugadorTransform.rotation = puntoInicioClientes.rotation;

            Camera camaraMain = Camera.main;
            if (camaraMain != null && camaraMain.transform.IsChildOf(jugadorTransform))
            {
                camaraMain.transform.rotation = puntoInicioClientes.rotation;
                camaraMain.transform.localRotation = Quaternion.identity;
            }

            Physics.SyncTransforms();

            if (controller != null) controller.enabled = true;
        }

        if (textoPreparate != null)
        {
            textoPreparate.gameObject.SetActive(true);
        }

        yield return new WaitForSecondsRealtime(1f);

        if (panelFadeNegro != null && canvasGroupFade != null)
        {
            LeanTween.cancel(panelFadeNegro);
            LeanTween.value(panelFadeNegro, 1f, 0f, 1.5f)
                .setIgnoreTimeScale(true)
                .setOnUpdate((float val) => { canvasGroupFade.alpha = val; })
                .setOnComplete(() => { panelFadeNegro.SetActive(false); });
        }

        yield return new WaitForSecondsRealtime(1.5f);

        if (textoPreparate != null)
        {
            textoPreparate.gameObject.SetActive(false);
        }

        enFasePedidos = true;
        enFaseCocinaActiva = false;
        DesactivarScriptFasePedidos();

        if (iconoTooltipTeclaN != null)
        {
            iconoTooltipTeclaN.SetActive(true);
            LeanTween.cancel(iconoTooltipTeclaN);
            iconoTooltipTeclaN.transform.localScale = Vector3.zero;
            LeanTween.scale(iconoTooltipTeclaN, Vector3.one, 0.45f)
                .setEaseOutBack();
        }

        ventanasAbiertas = 0;
        esperandoAperturaVentanas = true;
        MostrarQuest(1, "Apertura", "Abre las ventanas para comenzar a recibir pedidos (0/2)");

        misionEmpaquetadoActiva = true;
        MostrarQuest(2, "Tip", "Presiona N para aprender cómo empaquetar los platillos");
    }

    void DesactivarScriptFasePedidos()
    {
        foreach (GameObject obj in objetosADesactivar)
        {
            if (obj == null) continue;

            ObjectSelected objSel = obj.GetComponent<ObjectSelected>();
            if (objSel != null)
            {
                objSel.puedoInteractuar = false;
                objSel.enabled = false;
            }

            Outline[] outlines = obj.GetComponentsInChildren<Outline>(true);
            foreach (Outline outl in outlines)
            {
                if (outl != null)
                {
                    outl.enabled = false;
                }
            }
        }
    }

    public void NotificarVentanaAbierta()
    {
        if (!esperandoAperturaVentanas) return;

        ventanasAbiertas++;

        if (ventanasAbiertas < totalVentanas)
        {
            MostrarQuest(1, "Apertura", $"Abre las ventanas para comenzar a recibir pedidos ({ventanasAbiertas}/{totalVentanas})");
        }
        else
        {
            esperandoAperturaVentanas = false;
            OcultarQuest(1);

            if (generadorClientes != null)
            {
                generadorClientes.enabled = true;
            }

            TiempoCerrar relojServicio = FindObjectOfType<TiempoCerrar>();
            if (relojServicio != null)
            {
                relojServicio.enabled = true;
                if (relojServicio.textoCronometro != null)
                {
                    relojServicio.textoCronometro.gameObject.SetActive(true);
                }
            }

            MostrarTipTemporal(1, "Tip", "Sírvele a los clientes el platillo correcto para recibir tu pago completo.", 15f);
            MostrarTipTemporal(2, "Entrega", "Sirve los platillos de la vasija usando el cucharón", 15f);
        }
    }

    public void MostrarTipTemporal(int numeroPanel, string titulo, string contenido, float tiempoVisibilidad)
    {
        MostrarQuest(numeroPanel, titulo, contenido);
        StartCoroutine(RutinaOcultarTip(numeroPanel, tiempoVisibilidad));
    }

    IEnumerator RutinaOcultarTip(int numeroPanel, float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        OcultarQuest(numeroPanel);
    }

    public void MostrarQuest(int numeroPanel, string titulo, string contenido)
    {
        GameObject panel = (numeroPanel == 1) ? panelQuest1 : panelQuest2;
        TextMeshProUGUI txtTitulo = (numeroPanel == 1) ? textoTitulo1 : textoTitulo2;
        TextMeshProUGUI txtContenido = (numeroPanel == 1) ? textoContenido1 : textoContenido2;
        CanvasGroup cg = (numeroPanel == 1) ? canvasGroup1 : canvasGroup2;

        txtTitulo.text = titulo;
        txtContenido.text = contenido;
        panel.SetActive(true);

        LeanTween.cancel(panel);
        cg.alpha = 0f;
        LeanTween.value(panel, 0f, 1f, duracionFade)
            .setIgnoreTimeScale(true)
            .setOnUpdate((float val) => { cg.alpha = val; });
    }

    public void OcultarQuest(int numeroPanel)
    {
        GameObject panel = (numeroPanel == 1) ? panelQuest1 : panelQuest2;
        CanvasGroup cg = (numeroPanel == 1) ? canvasGroup1 : canvasGroup2;

        LeanTween.cancel(panel);
        LeanTween.value(panel, cg.alpha, 0f, duracionFade)
            .setIgnoreTimeScale(true)
            .setOnUpdate((float val) => { cg.alpha = val; })
            .setOnComplete(() => { panel.SetActive(false); });
    }
}