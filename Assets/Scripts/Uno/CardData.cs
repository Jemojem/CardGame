[System.Serializable]
public class CardData
{
    public Value value;
    public Suit suit;

    public CardData(Value value, Suit suit)
    {
        this.value = value;
        this.suit = suit;
    }

    public override string ToString()
    {
        return $"Value: {value}, Suit: {suit}";
    }

    public enum Suit
    {
        Spade = 0,
        Club = 1,
        Diamond = 2,
        Heart = 3
    }

    public enum Value
    {
        One = 1,
        Two = 2,
        Three = 3,
        //Four = 4,
        //Five = 5,
        //Six = 6,
        //Seven = 7,
        //Eight = 8,
        //Nine = 9
    }
}
