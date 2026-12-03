using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.UI.ToastPanel;
using UnityEngine;

public class AnchorMagicSkill : BattleSpell
{
    internal override string Commit(MagicTower tower) =>
        tower.Module.LoadController<SaveLoadController>().TrySaveMagicArchive()
            ? null
            : "存档失败。原有存档已保留，请重试。";

    private protected override void Prepare(SpellCast cast)
    {
        var visual = cast.Load<AnchorMagic>();
        if (!visual.TryGetComponent<SpriteRenderer>(out var renderer) || !renderer.enabled || !renderer.sprite)
        {
            cast.Error = "锚点加载失败，本局未保存，请重试。";
            return;
        }

        visual.transform.position = cast.Origin;
        var module = cast.Tower.Module;
        cast.StartWith(() =>
        {
            module.LoadController<GameController>().BeginAnchorEnd();
            visual.ShowSaved();
            module.LoadController<AudioController>().PlaySpellSound(AduioConst.法阵);
            var toast = module.GetView<ToastPanel>() ?? PanelLoadRecovery.TryOpen<ToastPanel>(module);
            if (toast) toast.SetView("法术已保存", 1.25f);
        });
    }
}
