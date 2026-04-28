using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float velocidad = 5f;
    private Rigidbody2D rb;
    private Vector2 movimiento;
    public Animator animator;
    private SpriteRenderer spriteRenderer;
    

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    
    void Update()
    {
        movimiento = Vector2.zero;
        if(Input.GetKey(KeyCode.W))
        {
            movimiento.y = 1f;
        }
        if(Input.GetKey(KeyCode.S))
        {
            movimiento.y = -1f;
        }
        if(Input.GetKey(KeyCode.A))
        {
            movimiento.x = -1f;
        }
        if(Input.GetKey(KeyCode.D))
        {
            movimiento.x = 1f;
        }
        if (animator != null)
        {
            animator.SetBool("runningX", movimiento.x != 0);
            animator.SetBool("runningY", movimiento.y != 0);
        }
        if(spriteRenderer != null)
        {
            if(movimiento.x < 0)
            {
                spriteRenderer.flipX = true;
            }else if (movimiento.x > 0)
            {
                spriteRenderer.flipX = false;
            }
        }
        
    }
    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movimiento.normalized * velocidad * Time.fixedDeltaTime);
    }
}
