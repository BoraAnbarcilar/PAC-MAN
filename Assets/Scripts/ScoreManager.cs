using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using TMPro;  

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public int score = 0;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI endScore;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score.ToString();
        endScore.text = "Score: " + score.ToString();
    }
    public void ResetScore()
    {
        score = 0;
        if (scoreText != null)
            scoreText.text = "Score: 0";
        if (endScore != null)
            endScore.text = "Score: 0";

    }
}


