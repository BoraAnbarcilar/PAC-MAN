using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using TMPro;  // TextMeshPro için gerekli

public class ScoreManager : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText;      // TextMeshPro objesini buraya sürükle

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score.ToString();
    }
}


