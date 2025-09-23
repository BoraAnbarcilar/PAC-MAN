using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class pelletManager : MonoBehaviour
{
    public static int totalPellets;



    public void Start()
    {
        totalPellets = GameObject.FindGameObjectsWithTag("pellet").Length;
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        
        


        if (collision.CompareTag("Player"))
        {
            FindObjectOfType<ScoreManager>().AddScore(10);
            Destroy(gameObject);

            pelletManager.totalPellets--;
            if (pelletManager.totalPellets <= 0)
            {


                FindObjectOfType<GameManager>().endGame();

                Debug.Log("You WÝN !!");


            }

        }
    }
}
