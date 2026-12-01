using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class River : MagicObject
{
    public OverlapCircle2D overlapCircle;
    protected override int MagicID => 1013;
    private Timer _holdTimer;


    protected override void Start()
    {
        base.Start();
        overlapCircle.onColliderEnter.AddListener(hitInfo =>
        {
            if (hitInfo.collider.gameObject.CompareTag("Enemy") &&
                hitInfo.collider.TryGetComponent<EnemyBase>(out var enemy))
            {
                enemy.SetHold(MagicSkillData.skillValue1[Proficiency - 1]);
            }
        });
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Module.LoadController<AudioController>().PlaySound(AduioConst.地震);
        _holdTimer = TimerManager.RepeatInvoke(gameObject, TieEnemies, 1f, ignoreTimeScale: false);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Close, MagicSkillData.durations[Proficiency - 1], ignoreTimeScale: false);
        //生成时就束缚一次
        TieEnemies();
    }

    private void TieEnemies()
    {
        //造成束缚
        foreach (var hit in overlapCircle.Results)
        {
            if (hit.collider.gameObject.CompareTag("Enemy") &&
                hit.collider.TryGetComponent<EnemyBase>(out var enemy))
            {
                enemy.SetHold(MagicSkillData.skillValue1[Proficiency - 1]);
            }
        }
    }
    public override void Close()
    {
        _holdTimer?.Abort();
        overlapCircle.Results.Clear();
        base.Close();
    }
}
