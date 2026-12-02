using XFGameFramework.Overlap;

public class Enemy_1 : EnemyBase
{
    public OverlapCircle2D overlapCircle;
    protected override float BaseMoveSpeed => 0.75f;

    protected override void Attack()
    {
        AttackInRange(overlapCircle);
    }
    private static readonly (int Health, int Attack)[] StatsByGrade =
    {
        (2, 1), (4, 1), (6, 2), (8, 3),
        (10, 4), (16, 5), (20, 6), (24, 7),
        (28, 8), (32, 9), (40, 10), (60, 12),
        (90, 14), (130, 16), (180, 18), (300, 20),
    };

    protected override void InitializeLevel()
    {
        (Health, AttackPower) = StatsByGrade[PlayerLevel];
    }
    
}
