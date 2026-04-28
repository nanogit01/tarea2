using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    public string nextLevelName;
    public AudioClip doorSound;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null && gm.keyCount > 0)
            {

                Debug.Log("Player has keys, opening door.");
                gm.keyCount--;
                gm.UpdateUI();
                StartCoroutine(AbrirPuerta());
            }
        }
    }
    IEnumerator AbrirPuerta()
    {
        if(doorSound != null)
        {
            AudioSource.PlayClipAtPoint(doorSound,transform.position, 1.0f);
        }
        yield return new WaitForSeconds(0.6f);
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextLevelName);
    }
}
