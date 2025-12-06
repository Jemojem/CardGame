using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dequeue : MonoBehaviour
{
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private CardFace cardFacePrefab;
    [SerializeField] private TableManager table;
    [SerializeField] private Transform viewContainer;

    private List<CardData> allCardsData;
    private List<Card> leftCards;
    private List<Card> cards;

    private Card freeCard;
    public int CardsLeft => leftCards.Count;
    public int AllCardsCount => allCardsData.Count;


    private void Awake()    
    {
        var values = Enum.GetValues(typeof(CardData.Value));
        var suits = Enum.GetValues(typeof(CardData.Suit));
        int totalCardsAmount = values.Length * suits.Length;

        allCardsData = new List<CardData>(totalCardsAmount);
        cards = new List<Card>(totalCardsAmount);

        for (int i = 0; i < 2; i++)
        {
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

                    CardFace cardFace = Instantiate(cardFacePrefab, viewContainer);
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
        }

        leftCards = new List<Card>(cards);

        Events.OnRestartGame += ReturnAllCards;
    }

    public void PrepareFreeCard()
    {
        if(leftCards.Count == 0)
            return;

        int index = UnityEngine.Random.Range(0, leftCards.Count - 1);
        freeCard = leftCards[index];
        freeCard.BelongToPlayer = true;
        freeCard.transform.parent.SetAsLastSibling();
    }

    public void FreeCardIsTaken()
    {
        leftCards.Remove(freeCard);
    }

    public Card TakeFreeCard(bool belongToPlayer = true)
    {
        if(leftCards.Count == 0) 
            return null;

        int index = UnityEngine.Random.Range(0, leftCards.Count - 1);
        freeCard = leftCards[index];

        freeCard.BelongToPlayer = belongToPlayer;
        freeCard.InfoIsVisible = belongToPlayer;
        leftCards.Remove(freeCard);

        return freeCard;
    }

    public Card TakeJack()
    {
        if (leftCards.Count == 0)
            return null;

        var jack = leftCards.Find(card => card.data.value == CardData.Value.J);

        jack.BelongToPlayer = false;
        jack.InfoIsVisible = true;
        leftCards.Remove(jack);

        return jack;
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

            card.CanDrag = true;
            card.IsAttached = false;
            card.OnPlayed.RemoveAllListeners();
        }

        leftCards = new List<Card>(cards);
    }

    public void ReturnCardsAsync(List<Card> cards)
    {
        StartCoroutine(ReturningCardsRoutine(cards));
    }

    public IEnumerator ReturningCardsRoutine(List<Card> cards)
    {
        foreach (var card in cards)
        {
            card.SetPlace(transform);
            card.Played = false;
            card.BelongToPlayer = false;
            card.InfoIsVisible = false;
            card.CanDrag = true;
            card.CanBePlaced = true;

            yield return new WaitForSeconds(0.2f);
        }

        leftCards = new List<Card>(cards);
    }
}
