using System;
using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    public static int playerHealth;
    public static bool gemaOver;
    [SerializeField] public TMP_Text playerHealthText;

    private void Start()
    {
        playerHealth = 100;
        gemaOver = false;
    }

    private void Update()
    {
        playerHealthText.text = "" +  playerHealth;
        if (gemaOver)
        {
            SceneManager.LoadScene("SampleScene");
        }
    }

    public static void TakeDamage(int damageCount)
    {
        playerHealth -= damageCount;
        if (playerHealth <= 0)
        {
            gemaOver = true;
        }
    }
}
