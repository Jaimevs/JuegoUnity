using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UILevelComplete : MonoBehaviour
{
    public static UILevelComplete instance;
    public GameObject panelLevelComplete;

    void Awake()
    {
        if(instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        // Oculta el panel al inicio
        panelLevelComplete.SetActive(false);
    }

    public void MostrarLevelComplete()
    {
        panelLevelComplete.SetActive(true);
        Time.timeScale = 0f; // Pausa el juego
    }

    public void SiguientNivel()
    {
        Time.timeScale = 1f; // Reanuda el juego
        int nivelActual = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(nivelActual + 1);
    }
}