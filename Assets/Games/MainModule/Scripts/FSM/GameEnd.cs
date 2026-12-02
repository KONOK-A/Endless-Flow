using XFFSM;
using XFGameFramework;

namespace Games.MainModule.FSM.States
{
    public class GameEnd : FSMState
    {
        private Module _mainModule;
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

            _mainModule.LoadPanel<WindUpPanel>();
        }
    }
}
