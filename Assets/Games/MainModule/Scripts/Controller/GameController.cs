using Games.MainModule.Scripts.Model;
using Games.MainModule.Scripts.Utility;
using XFABManager;
using XFFSM;

namespace Games.MainModule.Scripts.Controller
{
    public class GameController : XFGameFramework.Controller
    {
        
        public int ReleaseMagicCount => GetGameModel().releaseMagicCount;
        public int KillEnemyCount => GetGameModel().killEnemyCount;
        public int TransCount => GetGameModel().transCount;
        public bool IsFirst => GetGameModel().isFirst;
        
        public bool IsContinue
        {
            get => GetGameModel().isContinue;
            set => GetGameModel().isContinue = value;
        }
        private GameModel GetGameModel()
        {
            GameModel model = Module.GetModel<GameModel>();
            if (model == null)
            {
                model = new GameModel()
                {
                    transCount = 0,
                    killEnemyCount = 0,
                    releaseMagicCount = 0
                };
                Module.AddModel(model);
            }
            
            return model;
        }

        public void InitGameModel()
        {
            var model = GetGameModel();
            model.InitGameModel();
        }

        public void AddReleaseMagicCount()
        {
            GetGameModel().releaseMagicCount += 1;
        }

        public void AddTransCount(int count)
        {
            GetGameModel().transCount += count;
        }

        public void AddKillEnemyCount()
        {
            GetGameModel().killEnemyCount += 1;
        }

        public void SetGameState(GameState gameState)
        {
            GetGameModel().gameState = gameState;
            //装态机的状态修改,并负责启动状态机
            var fsm = FSMController.GetFSM("GameState");
            if (fsm == null)
            {
                RuntimeFSMController RunFsm =
                    AssetBundleManager.LoadAsset<RuntimeFSMController>(Module.ProjectName, "GameState");
                fsm = FSMController.StartupFSM("GameState", RunFsm, Module);
            }

            fsm.SetInt("State", (int)gameState);
        }

        public void SetFirstState(bool b)
        {
            GetGameModel().isFirst = b;
        }


    }

}