using System;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework.SkillSystem;

public class AnchorMagicSkill : SkillBase
{
    internal string ReleaseError { get; private set; }

    protected override void OnRelease()
    {
        base.OnRelease();
        ReleaseError = TryStartAnchor((MagicTower)Releaser);
        if (ReleaseError != null)
        {
            // XF marks the skill as releasing before this callback; allow an immediate retry.
            Interrupt();
            IsCooldown = true;
        }
    }

    private static string TryStartAnchor(MagicTower tower)
    {
        AnchorMagic visual;
        try
        {
            visual = tower.Module.LoadView<AnchorMagic>();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return "锚点加载失败，本局未保存，请重试。";
        }
        if (!visual || !visual.TryGetComponent<SpriteRenderer>(out var renderer) || !renderer.enabled || !renderer.sprite)
        {
            if (visual) visual.Close();
            return "锚点加载失败，本局未保存，请重试。";
        }

        visual.transform.position = tower.transform.position;
        if (!tower.Module.LoadController<SaveLoadController>().TrySaveMagicArchive())
        {
            visual.Close();
            return "存档失败。原有存档已保留，请重试。";
        }

        tower.Module.LoadController<GameController>().BeginAnchorEnd();
        tower.Module.LoadController<AudioController>().PlaySound(AduioConst.法阵);
        return null;
    }
}
