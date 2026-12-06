using UnityEngine;
using System.Collections;

public class CucharitaEspecias : MonoBehaviour
{
    public static bool cucharaEspeciasEnMano = false;

    public GameObject objetoSalEnCuchara;
    public ParticleSystem particulasSal;
    public bool tieneSalCargada = false;

    public GameObject planoPastaFrijolEnCuchara;
    public ParticleSystem particulasPasta;
    public float duracionParticulaPasta = 1.2f;
    public bool tienePastaFrijolCargada = false;

    private Coroutine rutinaPastaActual;

    void Awake()
    {
        if (particulasPasta == null)
        {
            ParticleSystem[] sistemas = GetComponentsInChildren<ParticleSystem>(true);
            foreach (ParticleSystem ps in sistemas)
            {
                if (ps == particulasSal) continue;
                string nombreMinuscula = ps.gameObject.name.ToLower();
                if (nombreMinuscula.Contains("particulapasta") || (nombreMinuscula.Contains("particula") && nombreMinuscula.Contains("pasta")))
                {
                    particulasPasta = ps;
                    break;
                }
            }
        }
    }

    void Start()
    {
        if (objetoSalEnCuchara != null)
            objetoSalEnCuchara.SetActive(false);

        if (planoPastaFrijolEnCuchara != null)
            planoPastaFrijolEnCuchara.SetActive(false);

        if (particulasSal != null)
            particulasSal.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        if (particulasPasta != null)
            particulasPasta.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    public void OnGrab()
    {
        cucharaEspeciasEnMano = true;
    }

    public void OnDrop()
    {
        cucharaEspeciasEnMano = false;
    }

    public void CargarSal()
    {
        if (tieneSalCargada || tienePastaFrijolCargada) return;

        tieneSalCargada = true;
        if (objetoSalEnCuchara != null)
        {
            objetoSalEnCuchara.SetActive(true);
        }
    }

    public void CargarPastaFrijol()
    {
        if (tienePastaFrijolCargada || tieneSalCargada) return;

        tienePastaFrijolCargada = true;
        if (planoPastaFrijolEnCuchara != null)
        {
            planoPastaFrijolEnCuchara.SetActive(true);
        }
    }

    public void VaciarPastaFrijolEnWok(WokController wok)
    {
        if (!tienePastaFrijolCargada) return;

        tienePastaFrijolCargada = false;
        if (planoPastaFrijolEnCuchara != null)
        {
            planoPastaFrijolEnCuchara.SetActive(false);
        }

        if (wok != null)
        {
            wok.RecibirPastaFrijolDesdeCuchara();
        }

        if (rutinaPastaActual != null)
        {
            StopCoroutine(rutinaPastaActual);
        }
        rutinaPastaActual = StartCoroutine(RutinaParticulasPasta());
    }

    private IEnumerator RutinaParticulasPasta()
    {
        if (particulasPasta != null)
        {
            if (!particulasPasta.gameObject.activeInHierarchy)
                particulasPasta.gameObject.SetActive(true);

            particulasPasta.Play(true);
            yield return new WaitForSeconds(duracionParticulaPasta);
            particulasPasta.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        rutinaPastaActual = null;
    }

    public IEnumerator EspolvorearSalRutina()
    {
        if (!tieneSalCargada) yield break;

        tieneSalCargada = false;
        if (objetoSalEnCuchara != null)
        {
            objetoSalEnCuchara.SetActive(false);
        }

        if (particulasSal != null)
        {
            particulasSal.Play(true);
            yield return new WaitForSeconds(1.5f);
            particulasSal.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}