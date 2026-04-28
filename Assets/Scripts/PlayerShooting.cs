using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public GameObject projectilePrefab;
    public float tiempoDisparos = 0.5f;
    private float tiempoSiguienteDisparo = 0f;

    public AudioClip sonidoDisparo1;
    public AudioClip sonidoDisparo2;
    private AudioSource audioSource;
    private bool usarPrimerSonido = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = 0.5f;
    }

    void Update()
    {
        if (Time.time >= tiempoSiguienteDisparo)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                Disparar(Vector2.up);
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                Disparar(Vector2.down);
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                Disparar(Vector2.left);
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                Disparar(Vector2.right);
            }
        }
    }

    void Disparar(Vector2 direccion)
    {
        tiempoSiguienteDisparo = Time.time + tiempoDisparos;
        GameObject nuevoProyectil = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        nuevoProyectil.GetComponent<Projectile>().DireccionLagrima(direccion);

        if (audioSource != null)
        {
            if (usarPrimerSonido && sonidoDisparo1 != null)
            {
                audioSource.PlayOneShot(sonidoDisparo1);
            }
            else if (!usarPrimerSonido && sonidoDisparo2 != null)
            {
                audioSource.PlayOneShot(sonidoDisparo2);
            }
            usarPrimerSonido = !usarPrimerSonido;
        }
    }
}
