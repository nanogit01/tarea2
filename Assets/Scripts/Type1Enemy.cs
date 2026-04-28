using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Type1Enemy : MonoBehaviour
{
    public float speed = 3f;
    private int direction = 1;
    private Rigidbody2D rb;
    public GameObject enemyTearPrefab;
    public float bulletSpeed = 5f;

    public float fireRate = 2f;
    private float timer;

    public AudioClip shootSound;
    private AudioSource audioSource;
    public AudioClip deathSound;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        timer = fireRate;
    }
    
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            EnemyShoot();
            timer = fireRate;
        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(direction * speed, rb.velocity.y);
    } 
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Walltag"))
        {
            direction *= -1;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
            
        }
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Projectile")){
            if(deathSound!= null)
            {
                AudioSource.PlayClipAtPoint(deathSound, transform.position, 1.0f);
            }
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
    void EnemyShoot()
    {
        if(shootSound!= null && audioSource!=null)
        {
            audioSource.PlayOneShot(shootSound,0.9f);
        }
        Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        Collider2D enemyCollider = GetComponent<Collider2D>();
        foreach (Vector2 direction in directions)
        {
            Vector3 spawnPosition = transform.position + (Vector3)(direction * 0.5f);
            GameObject bullet = Instantiate(enemyTearPrefab, spawnPosition, Quaternion.identity);
            Collider2D bulletCollider = bullet.GetComponent<Collider2D>();
            if(enemyCollider != null && bulletCollider != null)
            {
                Physics2D.IgnoreCollision(enemyCollider, bulletCollider);
            }

            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            if(rb != null)
            {
                rb.velocity = direction * bulletSpeed;
            }
        }
    }
}
