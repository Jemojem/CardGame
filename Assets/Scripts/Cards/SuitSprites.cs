using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SuitSprites", menuName = "Scriptable Objects/SuitSprites")]
public class SuitSprites : ScriptableObject
{
    public List<Binding> bindings;

    public Sprite GetSprite(CardData.Suit suit, CardData.Value value)
    {
        return bindings.Find(binding => binding.suit == suit && binding.value == value).sprite;
    }

    [System.Serializable]
    public struct Binding
    {
        public CardData.Suit suit;
        public CardData.Value value;
        public Sprite sprite;
    }
}
