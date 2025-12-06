using UnityEngine;

public class GameOver : MonoBehaviour
{
    public Dequeue dequeue;
    public Score score;
    public Draw draw;

    private bool GameIsOver = false;

    private void Awake()
    {
        Events.OnRestartGame += Restart;
    }

    private void Update()
    {
        if (!GameIsOver)
        {
            if(draw.CardsCount == dequeue.AllCardsCount)
            {
                Events.OnEndGame?.Invoke(score.GetWinner());
            }
        }
    }

    private void Restart()
    {
        GameIsOver = false;
    }
}
