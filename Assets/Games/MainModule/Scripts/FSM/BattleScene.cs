using Games.MainModule.Scripts.Controller;
using Games.MainModule.UI.PausePanel;
using Games.MainModule.UI.SettingPanel;
using XFGameFramework;
using XFGameFramework.SkillSystem;

namespace Games.MainModule.FSM.States
{
    internal static class BattleScene
    {
        internal static void ClearRewardsAndPauses(GameController game)
        {
            game.Module.LoadController<SkillRewardController>().ClearSkillRewards();
            game.ClearBattlePauses();
        }

        internal static void Close(Module module)
        {
            CloseView(module.GetView<SettingPanel>());
            CloseView(module.GetView<PausePanel>());
            CloseView(module.GetView<TeachPanel>());
            PanelLoadRecovery.Discard(module.GetView<GamePanel>());

            foreach (var enemy in module.GetViews<EnemyBase>())
                CloseView(enemy);
            EnemyGenerator.AllEnemiesOnScene.Clear();
            foreach (var bullet in module.GetViews<EnemyBullet>())
                CloseView(bullet);
            foreach (var spell in module.GetViews<MagicObject>())
                CloseView(spell);
            foreach (var explosion in module.GetViews<Explosion>())
                CloseView(explosion);
            foreach (var formation in module.GetViews<SwordFormation>())
                CloseView(formation);
            CloseView(module.GetView<AnchorMagic>());

            var tower = module.GetView<MagicTower>();
            if (tower)
            {
                SkillManager.RemoveSkills(tower);
                tower.Close();
            }
        }

        private static void CloseView(XFGameFramework.View view)
        {
            if (view)
                view.Close();
        }
    }
}
