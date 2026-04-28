using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float velocidadProyectil = 10f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void DireccionLagrima(Vector2 direccion)
    {
        rb.velocity = direccion.normalized * velocidadProyectil;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Walltag"))
        {
            Destroy(gameObject);
        }
    }
  
}
