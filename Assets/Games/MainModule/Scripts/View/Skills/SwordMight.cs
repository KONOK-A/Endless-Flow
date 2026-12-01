using System;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;

public class SwordMight : MagicObject
{
    private Action _action;
    protected override int MagicID => 1004;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Module.LoadController<AudioController>().PlaySound(AduioConst.剑声);
    }

    public SwordMight SetClose(Action callback)
    {
        _action = callback;
        return this;
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") && other.TryGetComponent<EnemyBase>(out var enemy))
        {
            enemy.SetHold(0.2f);
            enemy?.TakeDamage(MagicSkillData.skillValue1[Proficiency - 1]);
        }
    }

    public override void Close()
    {
        _action?.Invoke();
        _action = null;
        base.Close();
    }
}