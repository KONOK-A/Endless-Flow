using System;
using Games.MainModule.Scripts.Utility;

namespace Games.MainModule.Scripts.Model
{
    [Serializable]
    public class GameModel : XFGameFramework.Model
    {
        public bool isContinue;
        /// <summary>
        /// 当前游戏游玩的关卡ID
        /// </summary>
        public bool isFirst = true;
        public GameState gameState = GameState.Start;
        public int releaseMagicCount;
        public int killEnemyCount;
        public int transCount;

        public void InitGameModel()
        {
            releaseMagicCount = 0;
            killEnemyCount = 0;
            transCount = 0;
        }
    }
}
