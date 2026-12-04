using Oculus.Interaction.HandGrab;
using UnityEngine;
public class LinternaUse : MonoBehaviour
{
    [SerializeField] HandGrabUseInteractable detectorDeUso;
    [SerializeField] GameObject luzLinterna;

    void Update()
    {
        // Si flexionas el índice más del 50% (0.5), la luz se enciende.
        // Si lo sueltas, se apaga.
        bool botonApretado = detectorDeUso.UseProgress > 0.5f;
        luzLinterna.SetActive(botonApretado);
    }
}