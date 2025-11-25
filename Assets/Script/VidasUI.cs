using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VidasUI : MonoBehaviour
{
    public Image[] vidasImagenes; // Array de imágenes de corazones
    private PlayerController playerController;

    void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
        ActualizarVidas();
    }

    void Update()
    {
        ActualizarVidas();
    }

    public void ActualizarVidas()
    {
        // Desactiva todos los corazones
        for(int i = 0; i < vidasImagenes.Length; i++)
        {
            if(i < playerController.vida)
            {
                vidasImagenes[i].enabled = true; // Mostrar corazón
            }
            else
            {
                vidasImagenes[i].enabled = false; // Ocultar corazón
            }
        }
    }
}