using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moneda : MonoBehaviour
{
   private void OnTriggerEnter2D(Collider2D collision){
    if (collision.CompareTag("Player")){
        // MODIFICACIÓN: Añade una moneda al contador
        FindObjectOfType<MonedaUI>().AñadirMoneda(1);
        
        Destroy(gameObject);
    }
   }
}