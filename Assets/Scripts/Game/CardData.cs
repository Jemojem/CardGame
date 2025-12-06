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

    public int GetScore()
    {
        switch(value)
        {
            case Value.J:
                return 2;
            case Value.Q:
                return 1;
            case Value.K:
                return 2;
        }

        return 0;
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
        J = 1,
        Q = 2,
        K = 3,
    }
}
