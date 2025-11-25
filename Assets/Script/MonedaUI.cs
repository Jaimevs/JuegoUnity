using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MonedaUI : MonoBehaviour
{
    public static MonedaUI instance;
    public TextMeshProUGUI textoMonedas;
    private int monedasTotal = 0;

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        ActualizarMonedas();
    }

    public void AñadirMoneda(int cantidad = 1)
    {
        monedasTotal += cantidad;
        ActualizarMonedas();
    }

    public void ActualizarMonedas()
    {
        if(textoMonedas != null)
            textoMonedas.text = monedasTotal.ToString();
    }

    public int ObtenerMonedas()
    {
        return monedasTotal;
    }

    public void ReiniciarMonedas()
    {
        monedasTotal = 0;
        ActualizarMonedas();
    }
}