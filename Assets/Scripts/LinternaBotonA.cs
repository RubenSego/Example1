using UnityEngine;

public class LinternaBotonA : MonoBehaviour
{
    [Header("Referencia de la luz")]
    public Light luzLinterna;
    public bool encendidaAlInicio = false;

    private void Start()
    {
        if (luzLinterna != null)
        {
            luzLinterna.enabled = encendidaAlInicio;
        }
    }

    private void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.One, OVRInput.Controller.RTouch))
        {
            AlternarLinterna();
        }
    }

    public void AlternarLinterna()
    {
        if (luzLinterna == null) return;

        luzLinterna.enabled = !luzLinterna.enabled;
    }
}