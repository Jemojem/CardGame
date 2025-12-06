using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public CardsManager cardsManager;
    public TableManager tableManager;
    public Dequeue dequeue;

    private bool turnIsOver = false;

    private void Awake()
    {
        tableManager.AddNewPlayer(WaitForPlayerMove, "Player");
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

        bool needNewCard = true;
        foreach (var card in cardsManager.Cards)
        {
            if (tableManager.CheckCardCanBePlaced(card.data))
            {
                needNewCard = false;
                break;
            }
        }

        if (needNewCard)
        {
            dequeue.PrepareFreeCard();
        }

        yield return new WaitUntil(TurnIsOver);

        cardsManager.CardsCanBePlaced = false;
    }

    public void SkipTurn()
    {
        if (turnIsOver)
            return;

        turnIsOver = true;

        cardsManager.TakeCard();
    }

    private void OnCardPlayed()
    {
        turnIsOver = true;
    }

    private bool TurnIsOver()
    {
        return turnIsOver;
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            turnIsOver = true;
        }
    }
}
