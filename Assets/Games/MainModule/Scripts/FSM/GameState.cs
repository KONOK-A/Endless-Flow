namespace Games.MainModule.FSM.States
{
    public enum GameState
    {
        Menu = 0,
        Preparing = 1,
        Playing = 2,
        Finishing = 3,
        Result = 4
    }

    public enum BattleEndReason
    {
        None,
        Victory,
        Defeat,
        Anchor
    }

    internal enum BattleStart
    {
        New,
        Continue,
        Restart
    }
}
