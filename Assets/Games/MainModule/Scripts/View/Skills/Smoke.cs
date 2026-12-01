using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;

public class Smoke : MagicObject
{
    private static readonly int Hide1 = Animator.StringToHash("Hide");
    protected override int MagicID => 1012;
    public Animator animator;
    public OverlapCircle2D overlapCircle;
    private bool _loaded = false;
    

    protected override void Start()
    {
        base.Start();
        overlapCircle.onColliderEnter.AddListener(hitInfo =>
        {
            if (hitInfo.collider.gameObject.CompareTag("Enemy") &&
                hitInfo.collider.TryGetComponent<EnemyBase>(out var enemy))
            {
                enemy.AddSlowMoveFactor(MagicSkillData.skillValue2[Proficiency - 1]);
            }
        });
        overlapCircle.onColliderExit.AddListener(hitInfo =>
        {
            if (hitInfo.collider.gameObject.CompareTag("Enemy") &&
                hitInfo.collider.TryGetComponent<EnemyBase>(out var enemy))
            {
                enemy.RemoveSlowMoveFactor(MagicSkillData.skillValue2[Proficiency - 1]);
            }
        });
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Hide, MagicSkillData.durations[Proficiency - 1], ignoreTimeScale: false);
        if (_loaded)
        {
            //初始检测减速效果
            foreach (var hit in overlapCircle.Results)
            {
                if (hit.collider.gameObject.CompareTag("Enemy") &&
                    hit.collider.TryGetComponent<EnemyBase>(out var enemy))
                {
                    enemy.AddSlowMoveFactor(MagicSkillData.skillValue2[Proficiency - 1]);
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
        animator.SetTrigger(Hide1);
        //消失时清除所有减速
        if (overlapCircle != null)
        {
            foreach (var hit in overlapCircle.Results)
            {
                if (hit.collider == null) continue;
                if (hit.collider.gameObject.CompareTag("Enemy") &&
                    hit.collider.TryGetComponent<EnemyBase>(out var enemy))
                {
                    enemy.RemoveSlowMoveFactor(MagicSkillData.skillValue2[Proficiency - 1]);
                }
            }
        }
       
        TimerManager.DelayInvoke(gameObject, Close, 0.35f, ignoreTimeScale: false);
    }

    public override void Close()
    {
        overlapCircle.Results.Clear();
        base.Close();
    }
}
