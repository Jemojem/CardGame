using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TableManager : MonoBehaviour
{
    public Draw draw;
    public TurnView turnView;
    public Dequeue dequeue;

    private readonly Stack<Card> cards = new Stack<Card>();
    private readonly TurnManager turnManager = new TurnManager();
    private Coroutine turnsSwitchingCoroutine;

    private void Awake()
    {
        Events.OnEndGame += StopTurnsSwitching;
        Events.OnRestartGame += StartGame;

        turnManager.OnTurnChanged += turnView.OnTurnChange;
    }

    private void Start()
    {
        StartGame();
    }

    public bool CheckCardCanBePlaced(CardData card)
    {
        if (cards.Count == 0)
            return card.value == CardData.Value.J;

        CardData lastCard = cards.Peek().data;
        return lastCard.suit == card.suit && ((int)lastCard.value + 1) == (int)card.value;
    }

    public bool TryPlaceCard(Card card)
    {
        if(CheckCardCanBePlaced(card.data))
        {
            cards.Push(card);
            card.InfoIsVisible = true;
            card.SetPlace(transform);

            if(card.data.value == CardData.Value.K)
            {
                draw.ReturnCardsAsync(cards.ToList());
                cards.Clear();
            }
            return true;
        }
        else
        {
            return false;
        }
    }

    public void AddNewPlayer(Func<IEnumerator> onTurn, string name)
    {
        turnManager.AddNewPlayer(onTurn, name);
    }

    public List<Card> ReturnUnusedCards()
    {
        var list = cards.ToList();

        cards.Clear();

        return list;
    }

    private void StartGame()
    {
        cards.Clear();
        StartCoroutine(StartingGameRoutine());
    }

    private IEnumerator StartingGameRoutine()
    {
        yield return new WaitForSeconds(0.5f);
        
        TryPlaceCard(dequeue.TakeJack());

        yield return new WaitForSeconds(1f);

        Events.OnStartGame?.Invoke();

        yield return new WaitForSeconds(1f);

        turnsSwitchingCoroutine = StartCoroutine(turnManager.Start());
    }

    private void StopTurnsSwitching(string _)
    {
        StopCoroutine(turnsSwitchingCoroutine);
    }
}
