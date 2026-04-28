using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyItem : MonoBehaviour
{
    public AudioClip keySound;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if(keySound != null)
            {
                AudioSource.PlayClipAtPoint(keySound, transform.position, 1.0f);
            }
            FindObjectOfType<GameManager>().AddKey();
            Debug.Log("Llave recogida!!!!!");
            Destroy(gameObject);
        }
    }
}
