using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Crouch : MonoBehaviour
{

    public KeyCode teclaAgacharse = KeyCode.LeftControl;
    public float alturaNormal = 2.0f;
    public float alturaAgachado = 1.0f;
    public float velocidadTransicion = 10f;


    public Transform camaraHija;
    private float camaraYNormal;
    private float camaraYAgachado;

    private CharacterController controller;
    private Vector3 centroNormal;
    private Vector3 centroAgachado;
    private bool estaAgachado = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        alturaNormal = controller.height;
        centroNormal = controller.center;

        float diferenciaAltura = alturaNormal - alturaAgachado;
        centroAgachado = new Vector3(centroNormal.x, centroNormal.y - (diferenciaAltura * 0.5f), centroNormal.z);

        if (camaraHija == null && Camera.main != null)
        {
            camaraHija = Camera.main.transform;
        }

        if (camaraHija != null)
        {
            camaraYNormal = camaraHija.localPosition.y;
            camaraYAgachado = camaraYNormal - diferenciaAltura;
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        bool quiereAgacharse = Input.GetKey(teclaAgacharse);

        if (quiereAgacharse)
        {
            estaAgachado = true;
        }
        else if (estaAgachado)
        {
            if (!HayObstaculoArriba())
            {
                estaAgachado = false;
            }
        }

        float alturaObjetivo = estaAgachado ? alturaAgachado : alturaNormal;
        Vector3 centroObjetivo = estaAgachado ? centroAgachado : centroNormal;

        controller.height = Mathf.Lerp(controller.height, alturaObjetivo, Time.deltaTime * velocidadTransicion);
        controller.center = Vector3.Lerp(controller.center, centroObjetivo, Time.deltaTime * velocidadTransicion);

        if (camaraHija != null)
        {
            Vector3 posCam = camaraHija.localPosition;
            float yObjetivo = estaAgachado ? camaraYAgachado : camaraYNormal;
            posCam.y = Mathf.Lerp(posCam.y, yObjetivo, Time.deltaTime * velocidadTransicion);
            camaraHija.localPosition = posCam;
        }
    }

    bool HayObstaculoArriba()
    {
        float distanciaCheck = (alturaNormal - alturaAgachado);
        Vector3 origen = transform.position + controller.center + Vector3.up * (controller.height * 0.5f);
        return Physics.SphereCast(origen, controller.radius * 0.9f, Vector3.up, out _, distanciaCheck);
    }
}