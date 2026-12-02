using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Model;
using Games.MainModule.Scripts.UI;
using XFGameFramework;

namespace Games.MainModule
{
    public class MainModule : Module
    { 
        internal TipPanel RecoveryDialog { get; set; }

        // 当前模块所使用的资源模块名称
        public override string ProjectName => "MainModule";
     
        // 是否为基础模块，基础模块不可关闭，如果模块能够关闭，请设置为false
        public override bool BaseModule => false;

        // 默认启动的场景的名称，如果不需要启动场景保持默认即可
        public override string DefaultStartUpScene => "Menu";

        // 当模块启动时触发
        public override void OnStart()
        {
            AddModel(new GameModel());
            AddModel(new TowerModel { Hp = ConfigConst.TowerGradeMaxHp[0] });
            AddModel(new MagicModel());
            AddModel(new ElementModel());
            LoadController<GameController>().StartFlow();
        }

        protected override void OnClose()
        {
            if (RecoveryDialog)
                RecoveryDialog.Hide();
            RecoveryDialog = null;
        }
    }
}
