using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTear : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Debug.Log("Enemy Tear hit the player!");
            Destroy(gameObject);
                
        }
        else if (collision.CompareTag("Walltag"))
        {
            Destroy(gameObject); 
        }
    }
}
