using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    public Transform player;
    public GameObject enemyTearPrefab;
    public float fireRate = 2f;
    public float bulletSpeed = 5f;
    private float timer;
    public Vector2 shootDirection = Vector2.left;
    public AudioClip shootSound;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (player != null)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                Shoot();
                timer = fireRate;
            }
        }
    }
    void Shoot()
    {
        GameObject bullet = Instantiate(enemyTearPrefab, transform.position, Quaternion.identity);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = shootDirection.normalized  * bulletSpeed;
        }
        if(shootSound != null && audioSource !=null )
        {
            audioSource.PlayOneShot(shootSound, 0.7f);
        }
    }
}