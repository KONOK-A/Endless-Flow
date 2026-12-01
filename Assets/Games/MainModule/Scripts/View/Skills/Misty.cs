using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class Misty : MagicObject
{
    public Animator animator;
    public OverlapCircle2D overlapCircle;
    protected override int MagicID => 1005;
    private bool _loaded = false;

    protected override void Start()
    {
        base.Start();
        overlapCircle.onColliderEnter.AddListener(hitInfo =>
        {
            if (hitInfo.collider.gameObject.CompareTag("Enemy") &&
                hitInfo.collider.TryGetComponent<EnemyBase>(out var enemy))
            {
                enemy.AddSlowMoveFactor(MagicSkillData.skillValue1[Proficiency - 1]);
            }
        });
        overlapCircle.onColliderExit.AddListener(hitInfo =>
        {
            if (hitInfo.collider.gameObject.CompareTag("Enemy") &&
                hitInfo.collider.TryGetComponent<EnemyBase>(out var enemy))
            {
                enemy.RemoveSlowMoveFactor(MagicSkillData.skillValue1[Proficiency - 1]);
            }
        });
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        animator.Play("Show");
        Module.LoadController<AudioController>().PlaySound(AduioConst.迷雾);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Hide, MagicSkillData.durations[Proficiency - 1], ignoreTimeScale: false);
        if (_loaded)
        {
            //初始检测减速效果
            foreach (var hit in overlapCircle.Results)
            {
                Debug.Log(hit.collider.gameObject.name + "施加减速");
                if (hit.collider.gameObject.CompareTag("Enemy") &&
                    hit.collider.TryGetComponent<EnemyBase>(out var enemy))
                {
                    enemy.AddSlowMoveFactor(MagicSkillData.skillValue1[Proficiency - 1]);
                }
            }
        }
        else
        {
            _loaded = true;
        }
    }
    
    private void Hide()
    {
        animator.Play("Hide");
        //消失时清除所有减速
        if (overlapCircle != null)
        {
            foreach (var hit in overlapCircle.Results)
            {
                if (hit.collider == null) continue;
                if (hit.collider.gameObject.CompareTag("Enemy") &&
                    hit.collider.TryGetComponent<EnemyBase>(out var enemy))
                {
                    enemy.RemoveSlowMoveFactor(MagicSkillData.skillValue1[Proficiency - 1]);
                }
            }
        }
       
        TimerManager.DelayInvoke(gameObject, Close, 0.45f, ignoreTimeScale: false);
    }

    public override void Close()
    {
        overlapCircle.Results.Clear();
        base.Close();
    }
}
