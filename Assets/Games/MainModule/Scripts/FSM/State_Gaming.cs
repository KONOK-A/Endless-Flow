using System.Collections.Generic;
using System.Linq;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFABManager;
using XFFSM;
using XFGameFramework;
using XFGameFramework.SkillSystem;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

namespace Games.MainModule.FSM.States
{
    public class State_Gaming : FSMState
    {
        private Module _mainModule;
        private float _timeCounter;
        private EnemyGenerator _enemyGenerator;

        public override void OnEnter()
        {
            base.OnEnter();
            if (userData is Module mainModule)
            {
                _mainModule = mainModule;
            }
            else
            {
                throw new System.Exception("参数传递异常");
            }

            //清空所有配置
            _mainModule.LoadController<GameController>().InitGameModel();
            _mainModule.LoadController<TowerController>().InitTowerModel();
            _mainModule.LoadController<MagicController>().InitMagicModel();
            _mainModule.LoadController<ElementController>().InitElementModel();

            //加载配置
            // 加载技能配表
            var config = AssetBundleManager.LoadAsset<SkillsConfig>(_mainModule.ProjectName, "SkillsConfig");
            // 添加到技能系统
            SkillManager.AddConfig(config);
            //添加到魔法数据中
            _mainModule.LoadController<MagicController>().SetMagicConfig(config);
            //初始化魔法元素量
            _mainModule.LoadController<ElementController>().InitElements(3);
            //加载游戏场景
            _mainModule.LoadController<SceneController>().LoadScene("Game", InitGameScene);
        }

        private void InitGameScene()
        {
            //加载塔
            var tower = _mainModule.LoadView<MagicTower>("MagicTower").Position2D(new Vector2(3.8f, -0.5f));
            var game = _mainModule.LoadController<GameController>();
            var archive = game.IsContinue ? _mainModule.LoadController<SaveLoadController>().LoadCurrentArchive() : null;
            if (archive == null)
            {
                game.IsContinue = false;
                tower.InitMagic(new List<int> { 1000, 1001, 1002, 1003, 1004, 1005 });
            }
            else
            {
                var ids = archive.items.Select(item => item.magicID).ToList();
                tower.InitMagic(ids);
                _mainModule.LoadController<MagicController>().SetCurMagicItems(archive.items);
            }

            //加载UI
            _mainModule.LoadPanel<GamePanel>();


            //播放BGM
            _mainModule.LoadController<AudioController>().PlayBGM(AduioConst.GameBgm);
            _enemyGenerator = _mainModule.LoadView<EnemyGenerator>().Position2D(Vector2.zero);

            if (_mainModule.LoadController<GameController>().IsFirst)
            {
                _mainModule.LoadController<GameController>().SetFirstState(false);
                _mainModule.LoadPanel<TeachPanel>();
            }

            FightStart();
        }

        private void FightStart()
        {
            _enemyGenerator.Setup();
        }


        public override void OnExit()
        {
            _enemyGenerator?.Pause();
            if (_enemyGenerator != null)
            {
                _enemyGenerator.Close();
            }
        }
    }
}
