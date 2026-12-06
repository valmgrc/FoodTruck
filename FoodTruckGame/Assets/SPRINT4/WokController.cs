using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class WokController : MonoBehaviour
{
    public int cantidadPapas = 0;
    public int papasNecesarias = 3;
    public bool tieneMezclaMortero = false;
    public bool tienePescado = false;
    public bool tienePastaFrijol = false;
    public bool estaVertiendoMortero = false;

    public GameObject[] visualesPapasEnWok;
    public GameObject visualPescadoEnWok;
    public GameObject visualPescadoCocidoEnWok;
    public GameObject visualMitadPescadoCocidoEnWok;

    public Animator animatorPescado;
    public string triggerVoltearPescado = "Voltear";
    public float duracionAnimacionVolteo = 0.4f;

    public GameObject planoMezclaAmarillita;
    public GameObject planoMezclaOscurita;

    public GameObject contenedorTimerUI;
    public TextMeshProUGUI textoTimerTMP;
    public Text textoTimerLegacy;
    public float duracionFaseTimer = 15f;

    public int cucharadasExtraidasParaVasija = 0;
    public int cucharadasNecesariasVasija = 2;

    public ParticleSystem particulasPastaFrijol;
    public ParticleSystem particulasMezclaEspesa;
    public float duracionVertidoMortero = 1.5f;

    public float anguloInclinacionLateralMortero = -75f;

    public float distanciaInteraccion = 5f;
    public LayerMask mascaraInteraccion = ~0;

    private Camera camaraJugador;
    private bool secuenciaCoccionIniciada = false;
    private bool esperandoVoltearConCucharon = false;
    private bool pescadoVolteado = false;
    private bool coccionTerminada = false;

    public bool TodosIngredientesEnWokListos =>
        cantidadPapas >= papasNecesarias &&
        tieneMezclaMortero &&
        tienePescado &&
        tienePastaFrijol;

    void Start()
    {
        camaraJugador = Camera.main;
        ReiniciarWok();
    }

    public void ReiniciarWok()
    {
        cantidadPapas = 0;
        tieneMezclaMortero = false;
        tienePescado = false;
        tienePastaFrijol = false;
        estaVertiendoMortero = false;
        secuenciaCoccionIniciada = false;
        esperandoVoltearConCucharon = false;
        pescadoVolteado = false;
        coccionTerminada = false;
        cucharadasExtraidasParaVasija = 0;

        if (visualesPapasEnWok != null)
        {
            foreach (GameObject papaObj in visualesPapasEnWok)
            {
                if (papaObj != null) papaObj.SetActive(false);
            }
        }

        if (visualPescadoEnWok != null) visualPescadoEnWok.SetActive(false);
        if (visualPescadoCocidoEnWok != null) visualPescadoCocidoEnWok.SetActive(false);
        if (visualMitadPescadoCocidoEnWok != null) visualMitadPescadoCocidoEnWok.SetActive(false);
        if (planoMezclaAmarillita != null) planoMezclaAmarillita.SetActive(false);
        if (planoMezclaOscurita != null) planoMezclaOscurita.SetActive(false);
        if (contenedorTimerUI != null) contenedorTimerUI.SetActive(false);

        if (particulasMezclaEspesa != null)
            particulasMezclaEspesa.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        if (particulasPastaFrijol != null)
            particulasPastaFrijol.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    void Update()
    {
        if (estaVertiendoMortero) return;

        if (camaraJugador == null) camaraJugador = Camera.main;
        if (camaraJugador == null) return;

        if (!secuenciaCoccionIniciada && TodosIngredientesEnWokListos)
        {
            secuenciaCoccionIniciada = true;
            StartCoroutine(RutinaCoccionConVolteo());
        }

        if (ObjectSelected.hayObjetoAgarrado && ObjectSelected.objetoAgarradoActual != null)
        {
            Ray ray = camaraJugador.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out RaycastHit hit, distanciaInteraccion, mascaraInteraccion))
            {
                if (hit.collider.gameObject == gameObject || hit.collider.transform.IsChildOf(transform))
                {
                    GameObject objMano = ObjectSelected.objetoAgarradoActual.gameObject;

                    if (coccionTerminada && cucharadasExtraidasParaVasija < cucharadasNecesariasVasija && TieneCucharonEnMano(objMano))
                    {
                        CucharonSystem cucharonSys = ObtenerCucharonSystem(objMano);
                        if (cucharonSys != null && !cucharonSys.tieneSopa)
                        {
                            if (ButtonPromptManager.Instance != null)
                            {
                                ButtonPromptManager.Instance.MostrarPrompt("ClickIzq", "SACAR CON CUCHARÓN");
                            }

                            if (Input.GetMouseButtonDown(0))
                            {
                                ExtraerCucharadaParaVasija(cucharonSys);
                            }
                        }
                        return;
                    }

                    if (esperandoVoltearConCucharon && TieneCucharonEnMano(objMano))
                    {
                        if (ButtonPromptManager.Instance != null)
                        {
                            ButtonPromptManager.Instance.MostrarPrompt("ClickIzq", "VOLTEAR PESCADO");
                        }

                        if (Input.GetMouseButtonDown(0))
                        {
                            esperandoVoltearConCucharon = false;
                            if (TutorialManager2.Instance != null)
                            {
                                TutorialManager2.Instance.OcultarQuestVoltearPescado();
                            }
                            if (ButtonPromptManager.Instance != null)
                            {
                                ButtonPromptManager.Instance.OcultarPrompts();
                            }
                        }
                        return;
                    }

                    MorteroController mortero = objMano.GetComponentInParent<MorteroController>();
                    if (mortero != null)
                    {
                        if (mortero.pastaLista && !tieneMezclaMortero)
                        {
                            if (ButtonPromptManager.Instance != null)
                            {
                                ButtonPromptManager.Instance.MostrarPrompt("ClickIzq", "VACIAR EN WOK");
                            }

                            if (Input.GetMouseButtonDown(0))
                            {
                                StartCoroutine(RutinaVertidoMorteroEnWok(mortero));
                            }
                        }
                        return;
                    }

                    if (PuedeAceptarObjetoEnMano(objMano))
                    {
                        if (ButtonPromptManager.Instance != null)
                        {
                            ButtonPromptManager.Instance.MostrarPrompt("ClickIzq", "PONER EN WOK");
                        }

                        if (Input.GetMouseButtonDown(0))
                        {
                            ProcesarObjetoEnMano(objMano);
                        }
                    }
                }
            }
        }
    }

    private CucharonSystem ObtenerCucharonSystem(GameObject objMano)
    {
        if (objMano == null) return null;
        CucharonSystem cs = objMano.GetComponent<CucharonSystem>();
        if (cs == null) cs = objMano.GetComponentInParent<CucharonSystem>();
        if (cs == null) cs = objMano.GetComponentInChildren<CucharonSystem>(true);
        return cs;
    }

    private void ExtraerCucharadaParaVasija(CucharonSystem cucharonSys)
    {
        if (cucharonSys == null || cucharonSys.tieneSopa) return;
        if (cucharadasExtraidasParaVasija >= cucharadasNecesariasVasija) return;

        bool cargo = cucharonSys.TomarPorcionDeWok();
        if (!cargo) return;

        cucharadasExtraidasParaVasija++;

        if (cucharadasExtraidasParaVasija == 1)
        {
            if (visualPescadoCocidoEnWok != null)
                visualPescadoCocidoEnWok.SetActive(false);

            if (visualMitadPescadoCocidoEnWok != null)
                visualMitadPescadoCocidoEnWok.SetActive(true);
        }
        else if (cucharadasExtraidasParaVasija >= 2)
        {
            if (visualMitadPescadoCocidoEnWok != null)
                visualMitadPescadoCocidoEnWok.SetActive(false);

            if (visualPescadoCocidoEnWok != null)
                visualPescadoCocidoEnWok.SetActive(false);

            if (planoMezclaAmarillita != null)
                planoMezclaAmarillita.SetActive(false);

            if (planoMezclaOscurita != null)
                planoMezclaOscurita.SetActive(false);

            if (visualesPapasEnWok != null)
            {
                foreach (GameObject papaObj in visualesPapasEnWok)
                {
                    if (papaObj != null) papaObj.SetActive(false);
                }
            }
        }

        if (ButtonPromptManager.Instance != null)
        {
            ButtonPromptManager.Instance.OcultarPrompts();
        }
    }

    private bool EsObjetoPescado(GameObject obj)
    {
        if (obj == null) return false;

        Transform actual = obj.transform;
        while (actual != null)
        {
            if (actual.CompareTag("PescadoCortado"))
                return true;

            string n = actual.gameObject.name.ToLower();
            if (n.Contains("pescao") || n.Contains("pescado"))
                return true;

            actual = actual.parent;
        }

        return false;
    }

    private PlatoLargoController ObtenerPlatoDelPescao(GameObject obj)
    {
        if (obj == null) return null;

        PlatoLargoController platoEnPadre = obj.GetComponentInParent<PlatoLargoController>();
        if (platoEnPadre != null && platoEnPadre.pescadoColocadoActual != null && EsMismoObjetoOJerarquia(obj, platoEnPadre.pescadoColocadoActual))
        {
            return platoEnPadre;
        }

        PlatoLargoController[] todosLosPlatos = FindObjectsOfType<PlatoLargoController>();
        foreach (PlatoLargoController p in todosLosPlatos)
        {
            if (p != null && p.pescadoColocadoActual != null && EsMismoObjetoOJerarquia(obj, p.pescadoColocadoActual))
            {
                return p;
            }
        }

        return null;
    }

    private bool EsMismoObjetoOJerarquia(GameObject objMano, GameObject objetivo)
    {
        if (objMano == null || objetivo == null) return false;
        return objMano == objetivo ||
               objMano.transform.IsChildOf(objetivo.transform) ||
               objetivo.transform.IsChildOf(objMano.transform);
    }

    private bool EstaPescaoMarinado(GameObject obj)
    {
        PlatoLargoController plato = ObtenerPlatoDelPescao(obj);
        if (plato == null) return false;

        return plato.pescadoSazonado && plato.estaMarinado;
    }

    bool TieneCucharonEnMano(GameObject objMano)
    {
        if (objMano == null) return false;

        if (objMano.CompareTag("cucharon")) return true;

        string nombreLower = objMano.name.ToLower();
        if (nombreLower.Contains("cucharon") || nombreLower.Contains("cucharón")) return true;

        Transform padre = objMano.transform.parent;
        if (padre != null)
        {
            if (padre.CompareTag("cucharon")) return true;
            string nombrePadre = padre.name.ToLower();
            if (nombrePadre.Contains("cucharon") || nombrePadre.Contains("cucharón")) return true;
        }

        return false;
    }

    private IEnumerator RutinaCoccionConVolteo()
    {
        if (contenedorTimerUI != null)
        {
            contenedorTimerUI.SetActive(true);
        }

        float tiempoRestante = duracionFaseTimer;
        while (tiempoRestante > 0f)
        {
            ActualizarTextoTimer($"Tiempo restante para voltear: {Mathf.CeilToInt(tiempoRestante)} segundos");
            yield return null;
            tiempoRestante -= Time.deltaTime;
        }
        ActualizarTextoTimer("Voltea el pescado");

        if (TutorialManager2.Instance != null)
        {
            TutorialManager2.Instance.NotificarPescadoListoParaVoltear();
        }

        esperandoVoltearConCucharon = true;
        while (esperandoVoltearConCucharon)
        {
            yield return null;
        }

        if (animatorPescado != null && !string.IsNullOrEmpty(triggerVoltearPescado))
        {
            animatorPescado.SetTrigger(triggerVoltearPescado);
            yield return new WaitForSeconds(duracionAnimacionVolteo);
        }

        pescadoVolteado = true;

        tiempoRestante = duracionFaseTimer;
        while (tiempoRestante > 0f)
        {
            ActualizarTextoTimer($"Tiempo restante para voltear: {Mathf.CeilToInt(tiempoRestante)} segundos");
            yield return null;
            tiempoRestante -= Time.deltaTime;
        }
        ActualizarTextoTimer("Tiempo restante para voltear: 0 segundos");

        if (visualPescadoEnWok != null)
        {
            visualPescadoEnWok.SetActive(false);
        }

        if (visualPescadoCocidoEnWok != null)
        {
            visualPescadoCocidoEnWok.SetActive(true);
        }

        if (contenedorTimerUI != null)
        {
            contenedorTimerUI.SetActive(false);
        }

        coccionTerminada = true;

        if (TutorialManager2.Instance != null)
        {
            TutorialManager2.Instance.NotificarPlatilloWokListo();
        }
    }

    void ActualizarTextoTimer(string mensaje)
    {
        if (textoTimerTMP != null)
        {
            textoTimerTMP.text = mensaje;
        }
        if (textoTimerLegacy != null)
        {
            textoTimerLegacy.text = mensaje;
        }
    }

    private IEnumerator RutinaVertidoMorteroEnWok(MorteroController mortero)
    {
        estaVertiendoMortero = true;
        mortero.estaMachacando = true;

        if (ButtonPromptManager.Instance != null)
        {
            ButtonPromptManager.Instance.OcultarPrompts();
        }

        if (camaraJugador == null) camaraJugador = Camera.main;
        Vector3 ejeLateralVista = camaraJugador != null ? camaraJugador.transform.forward : Vector3.forward;

        Transform transMortero = mortero.transform;
        Quaternion rotacionInicialWorld = transMortero.rotation;
        Quaternion rotacionLadeadaWorld = Quaternion.AngleAxis(anguloInclinacionLateralMortero, ejeLateralVista) * rotacionInicialWorld;

        float tiempoInclinacion = Mathf.Min(0.35f, duracionVertidoMortero * 0.25f);
        float t = 0f;

        while (t < tiempoInclinacion)
        {
            t += Time.deltaTime;
            transMortero.rotation = Quaternion.Slerp(rotacionInicialWorld, rotacionLadeadaWorld, t / tiempoInclinacion);
            yield return null;
        }
        transMortero.rotation = rotacionLadeadaWorld;

        if (particulasMezclaEspesa != null)
        {
            particulasMezclaEspesa.Play();
        }

        if (mortero.planoPastaMachacada != null)
        {
            mortero.planoPastaMachacada.SetActive(false);
        }

        float tiempoVertido = Mathf.Max(0.25f, duracionVertidoMortero - (tiempoInclinacion * 2f));
        yield return new WaitForSeconds(tiempoVertido);

        tieneMezclaMortero = true;
        ActualizarVisualMezcla();

        if (tienePastaFrijol)
        {
            ReproducirParticulasFrijol();
        }

        if (particulasMezclaEspesa != null)
        {
            particulasMezclaEspesa.Stop();
        }

        t = 0f;
        while (t < tiempoInclinacion)
        {
            t += Time.deltaTime;
            transMortero.rotation = Quaternion.Slerp(rotacionLadeadaWorld, rotacionInicialWorld, t / tiempoInclinacion);
            yield return null;
        }
        transMortero.rotation = rotacionInicialWorld;

        mortero.tieneJengibre = false;
        mortero.cantidadAjos = 0;
        mortero.tieneCebollin = false;
        mortero.pastaLista = false;
        mortero.estaMachacando = false;

        estaVertiendoMortero = false;
    }

    bool PuedeAceptarObjetoEnMano(GameObject obj)
    {
        string nombreLower = obj.name.ToLower();

        if (nombreLower.Contains("papa") && cantidadPapas < papasNecesarias)
        {
            return true;
        }

        if (EsObjetoPescado(obj) && !tienePescado)
        {
            return EstaPescaoMarinado(obj);
        }

        CucharitaEspecias cuchara = obj.GetComponent<CucharitaEspecias>();
        if (cuchara != null && cuchara.tienePastaFrijolCargada && !tienePastaFrijol)
        {
            return true;
        }

        if (nombreLower.Contains("frijol") && !tienePastaFrijol)
        {
            return true;
        }

        return false;
    }

    void ProcesarObjetoEnMano(GameObject obj)
    {
        string nombreLower = obj.name.ToLower();

        if (nombreLower.Contains("papa") && cantidadPapas < papasNecesarias)
        {
            int indicePapa = cantidadPapas;
            cantidadPapas++;

            if (visualesPapasEnWok != null && indicePapa < visualesPapasEnWok.Length && visualesPapasEnWok[indicePapa] != null)
            {
                visualesPapasEnWok[indicePapa].SetActive(true);
            }

            ConsumirObjetoDeMano(obj);
            ActualizarVisualMezcla();
            return;
        }

        if (EsObjetoPescado(obj) && !tienePescado)
        {
            if (!EstaPescaoMarinado(obj)) return;

            PlatoLargoController plato = ObtenerPlatoDelPescao(obj);
            if (plato != null)
            {
                plato.tienePescado = false;
                plato.tieneVino = false;
                plato.tieneSal = false;
                plato.pescadoSazonado = false;
                plato.estaMarinado = false;
                plato.pescadoColocadoActual = null;
                if (plato.planoVino != null) plato.planoVino.SetActive(false);
            }

            tienePescado = true;
            if (visualPescadoEnWok != null) visualPescadoEnWok.SetActive(true);

            ConsumirObjetoDeMano(obj);
            ActualizarVisualMezcla();
            return;
        }

        CucharitaEspecias cuchara = obj.GetComponent<CucharitaEspecias>();
        if (cuchara != null && cuchara.tienePastaFrijolCargada && !tienePastaFrijol)
        {
            cuchara.VaciarPastaFrijolEnWok(this);
            if (ButtonPromptManager.Instance != null)
            {
                ButtonPromptManager.Instance.OcultarPrompts();
            }
            return;
        }

        if (nombreLower.Contains("frijol") && !tienePastaFrijol)
        {
            tienePastaFrijol = true;
            ReproducirParticulasFrijol();
            ActualizarVisualMezcla();
            ConsumirObjetoDeMano(obj);
        }
    }

    public void RecibirPastaMortero()
    {
        if (tieneMezclaMortero) return;

        tieneMezclaMortero = true;
        if (tienePastaFrijol)
        {
            ReproducirParticulasFrijol();
        }
        ActualizarVisualMezcla();
    }

    public void RecibirPastaFrijolDesdeCuchara()
    {
        if (tienePastaFrijol) return;

        tienePastaFrijol = true;
        ReproducirParticulasFrijol();
        ActualizarVisualMezcla();
    }

    void ReproducirParticulasFrijol()
    {
        if (particulasPastaFrijol != null)
        {
            particulasPastaFrijol.Play();
        }
    }

    void ActualizarVisualMezcla()
    {
        if (!tieneMezclaMortero)
        {
            if (planoMezclaAmarillita != null) planoMezclaAmarillita.SetActive(false);
            if (planoMezclaOscurita != null) planoMezclaOscurita.SetActive(false);
            return;
        }

        if (tienePastaFrijol)
        {
            if (planoMezclaAmarillita != null) planoMezclaAmarillita.SetActive(false);
            if (planoMezclaOscurita != null) planoMezclaOscurita.SetActive(true);
        }
        else
        {
            if (planoMezclaAmarillita != null) planoMezclaAmarillita.SetActive(true);
            if (planoMezclaOscurita != null) planoMezclaOscurita.SetActive(false);
        }
    }

    void ConsumirObjetoDeMano(GameObject obj)
    {
        ObjectSelected.hayObjetoAgarrado = false;
        ObjectSelected.objetoAgarradoActual = null;

        if (ButtonPromptManager.Instance != null)
        {
            ButtonPromptManager.Instance.OcultarPrompts();
        }

        Destroy(obj);
    }

    void LiberarManoSinDestruir()
    {
        ObjectSelected sel = ObjectSelected.objetoAgarradoActual;
        if (sel != null)
        {
            sel.Drop();
        }
        ObjectSelected.hayObjetoAgarrado = false;
        ObjectSelected.objetoAgarradoActual = null;

        if (ButtonPromptManager.Instance != null)
        {
            ButtonPromptManager.Instance.OcultarPrompts();
        }
    }
}