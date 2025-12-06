using System;
using System.Collections;
using System.Collections.Generic;

public class TurnManager
{
    public event Action<string> OnTurnChanged;
    public int PlayersCount => playersTurnAction.Count;

    public int CurrentPlayer { get; private set; }

    private readonly List<Func<IEnumerator>> playersTurnAction = new List<Func<IEnumerator>>();
    private readonly List<string> playerNames = new List<string>();

    public void AddNewPlayer(Func<IEnumerator> onTurn, string name)
    {
        playersTurnAction.Add(onTurn);
        playerNames.Add(name);
    }

    public IEnumerator Start()
    {
        CurrentPlayer = UnityEngine.Random.Range(0, playersTurnAction.Count);
        while(true)
        {
            OnTurnChanged?.Invoke(playerNames[CurrentPlayer]);

            yield return playersTurnAction[CurrentPlayer]();

            CurrentPlayer = Repeat(CurrentPlayer + 1, PlayersCount - 1);
        }
    }

    private int Repeat(int number, int length)
    {
        if (number <= length)
        {
            return number;
        }
        else
        {
            return number % length;
        }
    }
}
