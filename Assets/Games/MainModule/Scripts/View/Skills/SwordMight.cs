using System;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;

public class SwordMight : MagicObject
{
    private Action _action;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _action = null;
        Module.LoadController<AudioController>().PlaySound(AduioConst.剑声);
    }

    public SwordMight SetClose(Action callback)
    {
        _action = callback;
        return this;
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsCastActive && EnemyBase.TryGetLivingEnemy(other, out var enemy))
        {
            enemy.SetHold(0.2f);
            enemy.TakeDamage(MagicSkillData.skillValue1[ProficiencyIndex]);
        }
    }

    public override void Close()
    {
        var callback = _action;
        _action = null;
        base.Close();
        callback?.Invoke();
    }
}
