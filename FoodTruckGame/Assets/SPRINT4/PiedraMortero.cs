using UnityEngine;

public class PiedraMortero : MonoBehaviour
{
    public static bool piedraEnMano = false;
    private ObjectSelected objSel;

    void Awake()
    {
        objSel = GetComponent<ObjectSelected>();
    }

    void Update()
    {
        if (objSel != null)
        {
            piedraEnMano = ObjectSelected.hayObjetoAgarrado && ObjectSelected.objetoAgarradoActual == objSel;
        }
    }

    void OnDisable()
    {
        if (piedraEnMano)
        {
            piedraEnMano = false;
        }
    }
}