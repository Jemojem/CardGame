using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Draw : MonoBehaviour
{
    public int CardsCount { get; private set; }

    private Coroutine coroutine;

    private void Awake()
    {
        Events.OnRestartGame += Restart;
    }

    private void Restart()
    {
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }
        CardsCount = 0;
    }

    public void ReturnCardsAsync(List<Card> cards)
    {
        coroutine = StartCoroutine(ReturningCardsRoutine(cards));
    }

    public IEnumerator ReturningCardsRoutine(List<Card> cards)
    {
        CardsCount += cards.Count;
        yield return new WaitForSeconds(0.4f);

        foreach (var card in cards)
        {
            yield return new WaitForSeconds(0.2f);

            card.SetPlace(transform);
            card.Played = false;
            card.BelongToPlayer = false;
            card.InfoIsVisible = false;
        }
    }

    
}
