using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TableManager : MonoBehaviour
{
    private readonly Stack<Card> cards = new Stack<Card>();
    private readonly TurnManager turnManager = new TurnManager();

    private Coroutine turnsSwitchingCoroutine;

    private void Awake()
    {
        Events.OnEndGame += StopTurnsSwitching;
        Events.OnRestartGame += StartGame;
    }

    private void Start()
    {
        StartGame();
    }

    public bool CheckCardCanBePlaced(CardData card)
    {
        if(cards.Count == 0) return true;

        CardData lastCard = cards.Peek().data;
        return lastCard.suit == card.suit || lastCard.value == card.value;
    }

    public bool TryPlaceCard(Card card)
    {
        if(CheckCardCanBePlaced(card.data))
        {
            cards.Push(card);
            card.InfoIsVisible = true;

            return true;
        }
        else
        {
            return false;
        }
    }

    public void AddNewPlayer(Func<IEnumerator> onTurn)
    {
        turnManager.AddNewPlayer(onTurn);
    }

    public List<Card> ReturnUnusedCards()
    {
        var firstCard = cards.Pop();

        var list = cards.ToList();

        cards.Clear();
        cards.Push(firstCard);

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
        
        Events.OnStartGame?.Invoke();

        yield return new WaitForSeconds(2f);

        turnsSwitchingCoroutine = StartCoroutine(turnManager.Start());
    }

    private void StopTurnsSwitching(string _)
    {
        StopCoroutine(turnsSwitchingCoroutine);
    }
}
