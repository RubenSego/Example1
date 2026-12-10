using Oculus.Haptics;
using UnityEngine;

public class ShootBullet : MonoBehaviour
{
    [Header("Disparo")]
    public GameObject Bullet;
    public float shootForce = 1500f;
    public Transform shootPoint;
    public bool rotar90X = true;
    public float tiempoVidaBala = 1f;

    [Header("Sonido")]
    public AudioSource audioSource;
    public AudioClip shootSound;

    [Header("Vibración háptica")]
    public HapticClip hapticClip;
    private HapticClipPlayer hapticPlayer;

    void Awake()
    {
        if (hapticClip != null)
        {
            hapticPlayer = new HapticClipPlayer(hapticClip);
        }
    }

    void Update()
    {
        if (Bullet == null || shootPoint == null) return;

        if (OVRInput.Get(OVRInput.Button.SecondaryHandTrigger))
        {
            if (OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
            {
                Disparar();
            }
        }
    }

    void Disparar()
    {
        Quaternion rotacion = rotar90X
            ? shootPoint.rotation * Quaternion.Euler(90f, 0f, 0f)
            : shootPoint.rotation;

        GameObject balaInstanciada = Instantiate(Bullet, shootPoint.position, rotacion);
        Destroy(balaInstanciada, tiempoVidaBala);

        Rigidbody rb = balaInstanciada.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(shootPoint.forward * shootForce);
        }

        if (audioSource != null)
        {
            if (shootSound != null)
                audioSource.PlayOneShot(shootSound);
            else if (audioSource.clip != null)
                audioSource.Play();
        }

        if (hapticPlayer != null)
        {
            hapticPlayer.Play(Controller.Right);
        }

        Debug.Log("Shoot!");
    }

    void OnDestroy()
    {
        if (hapticPlayer != null)
        {
            hapticPlayer.Dispose();
        }
    }
}