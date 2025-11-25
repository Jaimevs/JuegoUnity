using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float velocidad = 5f;
    public int vida = 3;

    public float fuerzaSalto = 10f;
    public float fuerzaRebote = 10f;
    public float longitudRaycast = 0.1f;
    public LayerMask capaSuelo;

    private bool enSuelo;
    private bool recibiendoDanio;
    private Rigidbody2D rb;
    public bool muerto;    
    public Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        float velocidadX = Input.GetAxis("Horizontal") * velocidad * Time.deltaTime;

        

        animator.SetFloat("movement", velocidadX*velocidad);

        if(velocidadX < 0){
            transform.localScale = new Vector3(-1, 1, 1);
        } else if(velocidadX > 0){
            transform.localScale = new Vector3(1, 1, 1);
        }

        Vector3 posicion = transform.position;
        if(!recibiendoDanio)
            transform.position = new Vector3(posicion.x + velocidadX, posicion.y, posicion.z);

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, longitudRaycast, capaSuelo);
        enSuelo = hit.collider != null;

        if (enSuelo && Input.GetKeyDown(KeyCode.Space)  && !recibiendoDanio){
            rb.AddForce(new Vector2(0f, fuerzaSalto), ForceMode2D.Impulse); 
        }

        animator.SetBool("ensuelo", enSuelo);
        animator.SetBool("recibeDanio", recibiendoDanio);
        animator.SetBool("muerto", muerto); 
    }

    public void RecibeDanio(Vector2 direccion, int cantDanio){
        if(!recibiendoDanio){

            recibiendoDanio = true;
            vida -= cantDanio;
            
            // MODIFICACIÓN: Actualiza la UI de vidas
            FindObjectOfType<VidasUI>().ActualizarVidas();
            
            if(vida<=0){
                muerto = true;
            }
            if(!muerto){
            Vector2 rebote = new Vector2(transform.position.x - direccion.x, 1).normalized;
            rb.AddForce(rebote*fuerzaRebote, ForceMode2D.Impulse);
            }
        }
    }

    public void DesactivaDanio(){
        recibiendoDanio = false;
        rb.velocity = Vector2.zero;
    }

    void OnDrawGizmos(){
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * longitudRaycast);
    }
}