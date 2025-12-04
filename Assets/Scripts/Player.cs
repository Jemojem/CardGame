using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public CardsManager cardsManager;
    public TableManager tableManager;

    private bool turnIsOver = false;

    private void Awake()
    {
        tableManager.AddNewPlayer(WaitForPlayerMove);
        cardsManager.OnCardPlayed.AddListener(OnCardPlayed);

        Events.OnStartGame += OnStartGame;
    }

    private void OnStartGame()
    {
        cardsManager.TakeStartAmountCards();
    }

    private IEnumerator WaitForPlayerMove()
    {
        cardsManager.CardsCanBePlaced = true;
        turnIsOver = false;

        yield return new WaitUntil(TurnIsOver);

        if (cardsManager.CardsAmount == 0)
        {
            Events.OnEndGame?.Invoke("Player");
        }

        cardsManager.CardsCanBePlaced = false;
    }

    public void SkipTurn()
    {
        if (turnIsOver)
            return;

        turnIsOver = true;

        cardsManager.TakeCard();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SkipTurn();
        }
    }

    private void OnCardPlayed()
    {
        turnIsOver = true;
    }

    private bool TurnIsOver()
    {
        return turnIsOver;
    }
}
