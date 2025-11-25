using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PuertaNivel : MonoBehaviour
{
    public int monedasRequeridas = 5;
    private MonedaUI monedaUI;
    private SpriteRenderer spriteRenderer;
    private bool puertaAbierta = false;

    void Start()
    {
        monedaUI = FindObjectOfType<MonedaUI>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if(!puertaAbierta && monedaUI.ObtenerMonedas() >= monedasRequeridas)
        {
            AbrirPuerta();
        }
    }

    public void AbrirPuerta()
    {
        puertaAbierta = true;
        Color color = spriteRenderer.color;
        color.a = 0.5f;
        spriteRenderer.color = color;
        
        Debug.Log("¡Puerta abierta!");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && puertaAbierta)
        {
            CambiarNivel();
        }
    }

    void CambiarNivel()
    {
        int nivelActual = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(nivelActual + 1);
    }
}