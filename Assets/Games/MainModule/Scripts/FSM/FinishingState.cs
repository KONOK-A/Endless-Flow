using Games.MainModule.Scripts.Controller;
using XFFSM;
using XFGameFramework;

namespace Games.MainModule.FSM.States
{
    public class FinishingState : FSMState
    {
        private GameController Game => (GameController)userData;
        private Timer _anchorTimer;
        private int _entry;

        public override void OnEnter()
        {
            var entry = ++_entry;
            switch (Game.EndReason)
            {
                case BattleEndReason.Anchor:
                    _anchorTimer = TimerManager.DelayInvoke(() =>
                    {
                        if (entry != _entry)
                            return;

                        _anchorTimer = null;
                        Game.CompleteAnchorEnd();
                    }, 1.5f, ignoreTimeScale: true);
                    break;
                case BattleEndReason.Victory:
                    Game.CompleteVictory();
                    break;
            }
        }

        public override void OnExit()
        {
            _entry++;
            _anchorTimer?.Abort();
            _anchorTimer = null;
            if (!Game.FlowRunning)
                return;

            BattleScene.ClearRewardsAndPauses(Game);
            if (nextState != nameof(GameState.Result))
                BattleScene.Close(Game.Module);
        }
    }
}
