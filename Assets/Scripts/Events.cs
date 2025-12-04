using System;

public static class Events
{
    public static Action OnStartGame;
    public static Action<string> OnEndGame;
    public static Action OnRestartGame;
}
