using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloquesMuerte : MonoBehaviour
{
    private PlayerController playerController;
    private Vector3 posicionRespawn;

    void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
        // Guarda la posición inicial del jugador como punto de respawn
        posicionRespawn = playerController.transform.position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            // Reinicia al jugador en el punto de respawn
            playerController.transform.position = posicionRespawn;
            
            // Opcional: puedes hacer que pierda una vida
            Vector2 direccion = new Vector2(playerController.transform.position.x, 0);
            playerController.RecibeDanio(direccion, 1);
            
            Debug.Log("¡Jugador murió! Reaparece en el punto de inicio");
        }
    }
}
