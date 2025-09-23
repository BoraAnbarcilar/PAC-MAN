using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject wlPanel;
    
    public void endGame()
    {
        wlPanel.SetActive(true);
        Time.timeScale = 0f;
        
    }
    public void RestartGame()
    {
        ScoreManager.instance.ResetScore();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);


    }
}
