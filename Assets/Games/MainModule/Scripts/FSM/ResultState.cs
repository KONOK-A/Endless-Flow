using Games.MainModule.Scripts.Controller;
using XFFSM;

namespace Games.MainModule.FSM.States
{
    public class ResultState : FSMState
    {
        private GameController Game => (GameController)userData;
        private WindUpPanel _resultPanel;

        public override void OnEnter()
        {
            if (Game.LeavingForMenu)
                return;

            Game.RetryResultSave();
            OpenResult();
        }

        private void OpenResult()
        {
            _resultPanel = PanelLoadRecovery.TryOpen<WindUpPanel>(Game.Module);
            if (_resultPanel) return;

            var dialog = Game.RecoveryDialog;
            var message = Game.ResultSaveFailed
                ? "本次胜利未保存。可以重试保存和结算，或返回主菜单保留上次存档。"
                : "可以重试打开结算界面，或返回主菜单。";
            dialog.ShowTips("结算界面加载失败", message, () =>
            {
                dialog.Hide();
                if (Game.ResultSaveFailed)
                    Game.RetryResultSave();
                OpenResult();
            }, () =>
            {
                dialog.Hide();
                Game.ReturnToMenu();
            }, btnConfirmText: "重试", btnCancelText: "返回主菜单");
        }

        public override void OnExit()
        {
            if (_resultPanel)
                _resultPanel.Close();
            _resultPanel = null;
            if (Game.FlowRunning)
            {
                if (Game.RecoveryDialog && Game.RecoveryDialog.gameObject.activeSelf)
                    Game.RecoveryDialog.Hide();
                BattleScene.Close(Game.Module);
            }
        }
    }
}
