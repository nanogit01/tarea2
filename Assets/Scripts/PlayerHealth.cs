using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerHealth : MonoBehaviour
{
    public AudioClip deathSound;
    private bool isDead = false;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !isDead)
        {
            StartCoroutine(SecuenciaMuerte());
        }
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if(!isDead && (collider.CompareTag("Enemy"))){
            StartCoroutine(SecuenciaMuerte());
        }
    }
   

    IEnumerator SecuenciaMuerte()
    {
        isDead= true;

        if(deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound,transform.position,0.9f);
        }
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }
        GetComponent<PlayerMovement>().enabled = false;
        GetComponent<PlayerShooting>().enabled = false;
        GetComponent<Collider2D> ().enabled = false;

        if (animator != null)
        {
            animator.SetTrigger("Die");
        }
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
 
}
