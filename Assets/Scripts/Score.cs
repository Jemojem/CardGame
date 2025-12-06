using System;
using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI player;
    [SerializeField] TextMeshProUGUI enemy;

    private int playerScore, enemyScore;

    private void Awake()
    {
        Events.OnRestartGame += Restart;
    }

    private void Restart()
    {
        SetPlayerScore(0);
        SetEnemyScore(0);
    }

    public void SetPlayerScore(int score)
    {
        playerScore = score;
        player.text = playerScore.ToString();
    }
    
    public void SetEnemyScore(int score)
    {
        enemyScore = score;
        enemy.text = enemyScore.ToString();
    }

    public void AddPlayerScore(int score)
    {
        playerScore += score;
        player.text = playerScore.ToString();
    }

    public void AddEnemyScore(int score)
    {
        enemyScore += score;
        enemy.text = enemyScore.ToString();
    }

    public string GetWinner()
    {
        if (playerScore == enemyScore)
            return "Friendship";
        else if (playerScore < enemyScore)
            return "Enemy";
        else
            return "Player";
    }
}
