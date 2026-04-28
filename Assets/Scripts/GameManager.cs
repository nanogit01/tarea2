using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int coinCount = 0;
    public Text coinText;

    public int keyCount = 0;
    public Text keyText;

    void Awake()
    {
        if (FindObjectsOfType<GameManager>().Length > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    public void AddCoin()
    {

        coinCount++;
        UpdateUI();
    }

    public void AddKey()
    {
        keyCount++;
        UpdateUI();
    }
        
    

    public void UpdateUI()
    {
        if (coinText != null) coinText.text = "Coins: " + coinCount;
        if (keyText != null) keyText.text = "Keys: " + keyCount;
    }
}
