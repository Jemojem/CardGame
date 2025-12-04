using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    public Image suitImage;
    public TextMeshProUGUI valueLabel;

    public SuitSprites suitSprites;

    public void SetCardView(CardData card)
    {
        Color color = suitSprites.GetSuitColor(card.suit);
        suitImage.color = color;
        valueLabel.color = color;
        valueLabel.text = ((int)card.value).ToString();
    }

    public void SetInfoIsVisible(bool isVisible)
    {
        suitImage.enabled = isVisible;
        valueLabel.enabled = isVisible;
    }
}
