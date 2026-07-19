using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    
    public static int score = 0;

    public bool gameOver = false;

    public TMP_Text scoreText;

    public void AddScore()
    {
        score++;
        scoreText.text = "Score:" + score;

        if(score >= 3)
        {
            gameOver = true;
            scoreText.text = "You Win";
        }
    }
        
    
}
