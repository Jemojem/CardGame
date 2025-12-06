using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CardsManager : MonoBehaviour
{
    public GameObject SelectedCard;
    public GameObject HoveringMenu;
    public Score Score;

    public CardsLayoutGroup cardsLayoutGroup;
    public TableManager tableManager;
    public Dequeue dequeue;

    public UnityEvent OnCardPlayed;

    private bool cardsCanBePlaced;
    public bool CardsCanBePlaced
    {
        get => cardsCanBePlaced;
        set
        {
            cardsCanBePlaced = value;

            foreach (var card in cards)
            {
                card.CanBePlaced = value;
            }
        }
    }

    public int CardsAmount => cards.Count;
    public List<Card> Cards => cards;
    private readonly List<Card> cards = new List<Card>(GameParameters.START_CARDS_AMOUNT);

    private void Awake()
    {
        Events.OnRestartGame += ClearCards;
    }

    private void ClearCards()
    {
        cards.Clear();
    }

    public void TakeStartAmountCards()
    {
        StartCoroutine(TakeCardsRoutine());
    }

    private IEnumerator TakeCardsRoutine()
    {
        while (cards.Count < GameParameters.START_CARDS_AMOUNT)
        {
            TakeCard();

            yield return new WaitForSeconds(0.2f);
        }
    }

    public void TakeCard()
    {
        StartCoroutine(TakeCardRoutine());
    }

    private IEnumerator TakeCardRoutine()
    {
        var newCard = dequeue.TakeFreeCard();

        if (newCard != null)
        {
            newCard.SetPlace(cardsLayoutGroup.transform);
            newCard.OnPlayed.AddListener(OnCardPlayed.Invoke);
            newCard.OnPlayed.AddListener(() => cards.Remove(newCard));
            newCard.OnPlayed.AddListener(() => Score.AddPlayerScore(newCard.data.GetScore()));
            newCard.IsAttached = true;
            cardsLayoutGroup.Cards.Add(newCard.gameObject);

            cards.Add(newCard);
        }

        yield return null;
    }

    public void AttachCard(Card card)
    {
        card.OnPlayed.AddListener(OnCardPlayed.Invoke);
        card.OnPlayed.AddListener(() => cards.Remove(card));
        card.OnPlayed.AddListener(() => Score.AddPlayerScore(card.data.GetScore()));

        card.IsAttached = true;
        dequeue.FreeCardIsTaken();
    }

    public void AddCard(Card newCard)
    {
        if (newCard != null && !cards.Contains(newCard))
        {
            newCard.SetPlace(cardsLayoutGroup.transform);

            cardsLayoutGroup.Cards.Add(newCard.gameObject);

            cards.Add(newCard);
        }
    }
}
