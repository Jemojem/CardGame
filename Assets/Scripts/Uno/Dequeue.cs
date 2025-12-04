using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dequeue : MonoBehaviour
{
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private CardFace cardFacePrefab;
    [SerializeField] private TableManager table;

    private List<CardData> allCardsData;
    private List<Card> leftCards;
    private List<Card> cards;

    private Card freeCard;
    public int CardsLeft => leftCards.Count;

    private void Awake()
    {
        var values = Enum.GetValues(typeof(CardData.Value));
        var suits = Enum.GetValues(typeof(CardData.Suit));
        int totalCardsAmount = values.Length * suits.Length;

        allCardsData = new List<CardData>(totalCardsAmount);
        cards = new List<Card>(totalCardsAmount);

        foreach (CardData.Suit suit in suits)
        {
            foreach (CardData.Value value in values)
            {
                var data = new CardData(value, suit);
                allCardsData.Add(data);

                GameObject card = Instantiate(cardPrefab);
                var cardComponent = card.GetComponentInChildren<Card>();
                cardComponent.BelongToPlayer = false;
                cardComponent.InfoIsVisible = false;
                cardComponent.data = data;
                cardComponent.SetPlace(transform);
                cards.Add(cardComponent);

                CardFace cardFace = Instantiate(cardFacePrefab, transform);
                cardFace.transform.localPosition = Vector3.zero;
                cardFace.target = cardComponent.gameObject;

                CardView cardView = cardFace.GetComponent<CardView>();
                cardView.SetCardView(data);
                cardView.SetInfoIsVisible(cardComponent.InfoIsVisible);

                cardComponent.OnPick.AddListener(cardFace.Grab);
                cardComponent.OnPlace.AddListener(cardFace.Place);
                cardComponent.OnInfoIsVisibleChanged.AddListener(cardView.SetInfoIsVisible);
            }
        }

        leftCards = new List<Card>(cards);

        Events.OnRestartGame += ReturnAllCards;
    }

    public IEnumerator PrepareCard()
    {
        if (leftCards.Count == 0)
        {
            foreach(Card card in table.ReturnUnusedCards())
            {
                ReturnCard(card);
                yield return new WaitForSeconds(0.2f);
            }
        }

        int index = UnityEngine.Random.Range(0, leftCards.Count - 1);
        freeCard = leftCards[index];
    }

    public Card TakeFreeCard(bool belongToPlayer = true)
    {
        freeCard.BelongToPlayer = belongToPlayer;
        freeCard.InfoIsVisible = belongToPlayer;
        leftCards.Remove(freeCard);

        return freeCard;
    }

    public void ReturnCard(Card card)
    {
        card.SetPlace(transform);
        card.InfoIsVisible = false;
        leftCards.Add(card);
    }

    public void ReturnAllCards()
    {
        foreach (var card in cards)
        {
            card.SetPlace(transform);
            card.Played = false;
            card.BelongToPlayer = false;
            card.InfoIsVisible = false;
        }

        leftCards = new List<Card>(cards);
    }
}
