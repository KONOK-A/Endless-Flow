using System;

namespace Games.MainModule.Scripts.Model
{
    [Serializable]
    public class GameModel : XFGameFramework.Model
    {
        public bool isFirst = true;
        public int releaseMagicCount;
        public int killEnemyCount;
        public int transCount;

        public void ResetBattleCounters()
        {
            releaseMagicCount = 0;
            killEnemyCount = 0;
            transCount = 0;
        }
    }
}
