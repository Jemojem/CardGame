using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public TableManager tableManager;
    public Dequeue dequeue;
    public CardsLayoutGroup enemyTableLayout;
    public Score score;

    public int CardsLeft => cards.Count;
    private readonly List<Card> cards = new List<Card>();

    private void Awake()
    {
        tableManager.AddNewPlayer(MakeMove, "Enemy");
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
                cards.Remove(card);
                placedCard = true;

                score.AddEnemyScore(card.data.GetScore());
                break;
            }
        }

        yield return new WaitForSeconds(1f);

        if (!placedCard)
        {
            TakeCard();

            yield return new WaitForSeconds(0.3f);

            if (cards.Count != 0)
            {
                var newCard = cards[cards.Count - 1];
                if (tableManager.TryPlaceCard(newCard))
                {
                    score.AddEnemyScore(newCard.data.GetScore());
                    cards.RemoveAt(cards.Count - 1);
                }
            }
        }
    }

    public void TakeCard()
    {
        StartCoroutine(TakeCardRoutine());
    }

    private IEnumerator TakeCardRoutine()
    {
        var newCard = dequeue.TakeFreeCard(false);

        if (newCard != null)
        {
            newCard.SetPlace(enemyTableLayout.transform);
            enemyTableLayout.Cards.Add(newCard.gameObject);

            cards.Add(newCard);
        }

        yield return null;
    }
}
