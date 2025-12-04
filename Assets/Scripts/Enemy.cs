using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public TableManager tableManager;
    public Dequeue dequeue;
    public CardsLayoutGroup enemyTableLayout;

    private readonly List<Card> cards = new List<Card>();

    private void Awake()
    {
        tableManager.AddNewPlayer(MakeMove);
        Events.OnRestartGame += ClearCards;
        Events.OnStartGame += OnStartGame;
    }

    private void ClearCards()
    {
        cards.Clear();
    }

    private void OnStartGame()
    {
        TakeMissingCards();
    }

    public void TakeMissingCards()
    {
        StartCoroutine(TakeCardsRoutine());
    }

    private IEnumerator TakeCardsRoutine()
    {
        yield return new WaitForSeconds(0.1f);

        while (cards.Count < GameParameters.START_CARDS_AMOUNT)
        {
            TakeCard();

            yield return new WaitForSeconds(0.2f);
        }
    }

    public IEnumerator MakeMove()
    {
        yield return new WaitForSeconds(1f);

        bool placedCard = false;
        foreach (var card in cards)
        {
            if (tableManager.TryPlaceCard(card))
            {
                card.SetPlace(tableManager.transform);
                cards.Remove(card);
                placedCard = true;
                break;
            }
        }

        if(cards.Count == 0)
        {
            Events.OnEndGame?.Invoke("Enemy");
        }

        yield return new WaitForSeconds(1f);

        if (!placedCard)
            TakeCard();
    }

    public void TakeCard()
    {
        StartCoroutine(TakeCardRoutine());
    }

    private IEnumerator TakeCardRoutine()
    {
        yield return dequeue.PrepareCard();

        var newCard = dequeue.TakeFreeCard(false);

        if (newCard != null)
        {
            newCard.SetPlace(enemyTableLayout.transform);
            enemyTableLayout.Cards.Add(newCard.gameObject);

            cards.Add(newCard);
        }
    }
}
