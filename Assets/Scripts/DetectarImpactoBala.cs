using UnityEngine;

public class DetectarImpactoBala : MonoBehaviour
{
    public string tagObjetivo = "Cans";
    public bool destruirBalaAlChocar = true;

    [Header("Efecto visual (VFX) al impactar")]
    public GameObject vfxImpactoPrefab;
    public float duracionVfx = 2f;

    void OnCollisionEnter(Collision collision)
    {
        if (vfxImpactoPrefab != null)
        {
            ContactPoint contacto = collision.GetContact(0);
            Quaternion rotacionImpacto = Quaternion.LookRotation(contacto.normal);
            GameObject vfx = Instantiate(vfxImpactoPrefab, contacto.point, rotacionImpacto);
            Destroy(vfx, duracionVfx);
        }

        GameObject objetivo = BuscarObjetivoConTag(collision.transform, tagObjetivo);

        if (objetivo != null)
        {
            GameController controller = FindFirstObjectByType<GameController>();
            if (controller != null)
            {
                controller.TargetHit(objetivo);
            }
        }

        if (destruirBalaAlChocar)
        {
            Destroy(gameObject);
        }
    }

    private GameObject BuscarObjetivoConTag(Transform actual, string tagBuscado)
    {
        while (actual != null)
        {
            if (actual.CompareTag(tagBuscado))
            {
                return actual.gameObject;
            }
            actual = actual.parent;
        }
        return null;
    }
}