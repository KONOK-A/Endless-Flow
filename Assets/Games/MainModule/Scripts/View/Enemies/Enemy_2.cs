using XFGameFramework.Overlap;

public class Enemy_2 : EnemyBase
{
    public OverlapCircle2D overlapCircle;
    protected override float BaseMoveSpeed => 0.55f;
    
    
    private static readonly (int Health, int Attack)[] StatsByGrade =
    {
        (4, 1), (8, 1), (12, 2), (16, 3),
        (20, 4), (30, 5), (40, 6), (50, 8),
        (60, 11), (70, 15), (100, 20), (160, 25),
        (230, 30), (310, 35), (400, 40), (600, 50),
    };

    protected override void InitializeLevel()
    {
        (Health, AttackPower) = StatsByGrade[PlayerLevel];
    }

    protected override void Attack()
    {
        AttackInRange(overlapCircle);
    }

}
