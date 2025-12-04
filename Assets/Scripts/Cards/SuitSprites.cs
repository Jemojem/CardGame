using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SuitSprites", menuName = "Scriptable Objects/SuitSprites")]
public class SuitSprites : ScriptableObject
{
    //public List<Binding> bindings;

    //public Sprite GetSuitSprite(CardData.Suit suit)
    //{
    //    return bindings.Find(binding => binding.suit == suit).sprite;
    //}

    //[System.Serializable]
    //public struct Binding
    //{
    //    public CardData.Suit suit;
    //    public Sprite sprite;
    //}

    public List<Binding> bindings;

    public Color GetSuitColor(CardData.Suit suit)
    {
        return bindings.Find(binding => binding.suit == suit).color;
    }

    [System.Serializable]
    public struct Binding
    {
        public CardData.Suit suit;
        public Color color;
    }
}
