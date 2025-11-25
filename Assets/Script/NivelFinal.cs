using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NivelFinal : MonoBehaviour
{
    public TextMeshProUGUI textoFinal;
    public int monedasRequeridas = 7;
    private bool muestraGanaste = false;

    void Start()
    {
        if(textoFinal != null)
            textoFinal.gameObject.SetActive(false); // Oculta el texto al inicio
    }

    void Update()
    {
        if(!muestraGanaste)
        {
            MonedaUI monedaUI = FindObjectOfType<MonedaUI>();
            
            if(monedaUI != null && monedaUI.ObtenerMonedas() >= monedasRequeridas)
            {
                MostrarGanaste();
            }
        }
    }

    public void MostrarGanaste()
    {
        muestraGanaste = true;
        
        if(textoFinal != null)
        {
            textoFinal.gameObject.SetActive(true);
            textoFinal.text = "¡GANASTE!\n¡FELICIDADES!";
        }
        
        Time.timeScale = 0f; // Pausa el juego
        Debug.Log("¡Ganaste el juego!");
    }
}