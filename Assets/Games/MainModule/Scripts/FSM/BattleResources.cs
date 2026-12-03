using System;
using System.Collections;
using Games.MainModule.Scripts.Const;
using Games.MainModule.UI.PausePanel;
using Games.MainModule.UI.SettingPanel;
using UnityEngine;
using XFABManager;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace Games.MainModule.FSM.States
{
    internal static class BattleResources
    {
        // XFAB resolves each prefab's dependencies. The list includes effects
        // loaded later by a projectile or field, not just the first cast view.
        private static readonly string[] Prefabs =
        {
            nameof(MagicTower), nameof(GamePanel), nameof(MagicItemUI), nameof(Description),
            nameof(EnemyGenerator), nameof(Enemy_1), nameof(Enemy_2), nameof(Enemy_3),
            nameof(EnemyBullet), "EnemyDieFx",
            nameof(TeachPanel), nameof(DrawMagicPanel), nameof(DrawMagicItem), nameof(PausePanel),
            nameof(SettingPanel), nameof(WindUpPanel), nameof(Games.MainModule.UI.ToastPanel.ToastPanel),
            nameof(AnchorMagic), nameof(FireBall), FireBall.ExplosionAsset, nameof(SilverSword),
            nameof(Cirrus), nameof(CobWall), nameof(Misty), nameof(PoisonFlower),
            nameof(FireField), FireFieldSkill.WideField, nameof(RollStone), RollStone.ExplosionAsset,
            nameof(SwordFormation), nameof(FlyingSword), nameof(WaterWave), nameof(Tree),
            nameof(SmokeShell), nameof(SmokeExplosion), nameof(Smoke), nameof(River),
            nameof(SwordType3), nameof(SwordMight), nameof(FireCloud), FireCloudExplosion.AssetNameInBundle
        };

        private static readonly string[] Clips =
        {
            AduioConst.GameBgm, AduioConst.施术, AduioConst.归元, AduioConst.升级,
            AduioConst.怪物弹幕, AduioConst.建筑受伤, AduioConst.岩层拦截, AduioConst.回生,
            AduioConst.法阵, AduioConst.火焰, AduioConst.火焰爆炸, AduioConst.剑声,
            AduioConst.剑击, AduioConst.剑阵, AduioConst.生长, AduioConst.地震,
            AduioConst.石头爆炸, AduioConst.迷雾, AduioConst.毒花放, AduioConst.水浪掀,
            AduioConst.枪声, AduioConst.岩浆流动, AduioConst.岩浆爆炸
        };

        internal static IEnumerator Prepare(Module module)
        {
            // The locked XFAB version cannot resolve dependencies for cold async
            // requests. Let the loading panel render between synchronous batches;
            // one individual XFAB read still has to finish on the current frame.
            var batch = Stopwatch.StartNew();
            foreach (var name in Prefabs)
            {
                try
                {
                    AssetBundleManager.LoadAsset<GameObject>(module.ProjectName, name);
                }
                catch (Exception exception)
                {
                    Debug.LogWarning($"战斗预制体 {name} 未能预加载：{exception.Message}");
                }
                if (batch.Elapsed.TotalMilliseconds < 4) continue;
                yield return null;
                batch.Restart();
            }

            var audio = module.LoadController<AudioController>();
            foreach (var name in Clips)
            {
                audio.PreloadBattleClip(name);
                if (batch.Elapsed.TotalMilliseconds < 4) continue;
                yield return null;
                batch.Restart();
            }
        }
    }
}
