using UnityEngine;

public class MiraAxisTouch : MonoBehaviour
{
    [Header("Referencia de la mira")]
    public GameObject objetoMira;
    public Transform piezaAjustableMira; // Hijo con el SpriteRenderer

    [Header("Proyección sobre el escenario")]
    public Transform puntoDisparo; // Punta del cañón (eje +Z hacia delante)
    public float distanciaMaxima = 50f;
    public float separacionSuperficie = 0.02f;
    public LayerMask capasImpacto = ~0; // Todas las capas por defecto

    [Header("Controles Meta Quest (OVRInput)")]
    public OVRInput.Touch sensorTouch = OVRInput.Touch.SecondaryIndexTrigger;
    public OVRInput.Axis1D ejeAjuste = OVRInput.Axis1D.SecondaryIndexTrigger;
    public bool alternarConTouch = false;

    [Header("Ajuste con Axis1D")]
    public Vector3 escalaMinima = new Vector3(1f, 1f, 1f);
    public Vector3 escalaMaxima = new Vector3(0.4f, 0.4f, 0.4f);

    private bool estadoMira = false;

    private void Start()
    {
        if (objetoMira != null)
        {
            objetoMira.SetActive(false);
        }
    }

    private void Update()
    {
        ActualizarVisibilidadTouch();

        if (objetoMira != null && objetoMira.activeSelf)
        {
            ProyectarMiraEnEscenario();
            ActualizarAjusteAxis1D();
        }
    }

    private void ActualizarVisibilidadTouch()
    {
        if (objetoMira == null) return;

        if (alternarConTouch)
        {
            if (OVRInput.GetDown(sensorTouch))
            {
                estadoMira = !estadoMira;
                objetoMira.SetActive(estadoMira);
            }
        }
        else
        {
            objetoMira.SetActive(OVRInput.Get(sensorTouch));
        }
    }

    private void ProyectarMiraEnEscenario()
    {
        if (puntoDisparo == null) return;

        Ray rayo = new Ray(puntoDisparo.position, puntoDisparo.forward);

        if (Physics.Raycast(rayo, out RaycastHit hit, distanciaMaxima, capasImpacto, QueryTriggerInteraction.Ignore))
        {
            // Se coloca ligeramente separado de la superficie para evitar parpadeos (z-fighting)
            objetoMira.transform.position = hit.point + hit.normal * separacionSuperficie;
            // Orienta el sprite mirando hacia el punto de disparo para que siempre se vea de frente
            objetoMira.transform.rotation = Quaternion.LookRotation(rayo.direction);
        }
        else
        {
            // Si apunta al cielo o al vacío, se coloca a la distancia máxima
            objetoMira.transform.position = rayo.GetPoint(distanciaMaxima);
            objetoMira.transform.rotation = Quaternion.LookRotation(rayo.direction);
        }
    }

    private void ActualizarAjusteAxis1D()
    {
        if (piezaAjustableMira == null) return;

        float valor = Mathf.Clamp01(OVRInput.Get(ejeAjuste));
        piezaAjustableMira.localScale = Vector3.Lerp(escalaMinima, escalaMaxima, valor);
    }
}