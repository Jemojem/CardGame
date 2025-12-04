using System;
using System.Collections;
using System.Collections.Generic;

public class TurnManager
{
    public int PlayersCount => playersTurnAction.Count;

    public int CurrentPlayer { get; private set; }

    private readonly List<Func<IEnumerator>> playersTurnAction = new List<Func<IEnumerator>>();

    public void AddNewPlayer(Func<IEnumerator> onTurn)
    {
        playersTurnAction.Add(onTurn);
    }

    public IEnumerator Start()
    {
        while(true)
        {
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
