namespace Games.MainModule.Scripts.Utility
{
    public enum GameState
    {
        Start,
        Game,
        GameEnd
    }

    public enum BattleEndReason
    {
        None,
        Victory,
        Defeat,
        Anchor
    }
    public enum AudioType
    {
        BGM,
        Sound
    }
    

    public enum OperationType
    {
        None,ReleaseMagic,SummonControl
    }
}
