using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    public Image infoImage;
    public SuitSprites suitSprites;

    public void SetCardView(CardData card)
    {
        infoImage.sprite = suitSprites.GetSprite(card.suit, card.value);
    }

    public void SetInfoIsVisible(bool isVisible)
    {
        infoImage.enabled = isVisible;
    }
}
