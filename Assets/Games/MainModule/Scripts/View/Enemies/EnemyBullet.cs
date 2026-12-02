using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework;

public class EnemyBullet : View
{
    public Rigidbody2D rigidBody;
    /// <summary>
    /// 当前运动方向
    /// </summary>
    private Vector2 _direction;
    private int _damage;
    private bool _isMoving;
    private float _speed;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _isMoving = false;
    }

    private void FixedUpdate()
    {
        if (_isMoving)
        {
            rigidBody.linearVelocity = _direction * _speed;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!_isMoving || !isActiveAndEnabled || !other || !other.isActiveAndEnabled ||
            Module?.LoadController<GameController>().IsBattleActive != true)
            return;

        if (other.CompareTag("Player") && other.TryGetComponent<MagicTower>(out var tower) &&
            tower.isActiveAndEnabled)
        {
            _isMoving = false;
            Module.LoadController<TowerController>().ReduceTowerHp(_damage);
            Close();
        }
        else if (other.TryGetComponent<MagicObject>(out var magicObject) &&
                 magicObject.IsCastActive && magicObject.BlocksEnemyProjectiles)
        {
            _isMoving = false;
            magicObject.TakeDamage(_damage);
            Close();
        }
    }

    public override void Close()
    {
        _isMoving = false;
        base.Close();
    }

    public EnemyBullet InitBullet(Vector2 dir, float speed, int damage)
    {
        _direction = dir.normalized;
        _speed = speed;
        _damage = damage;
        transform.right = _direction;
        _isMoving = true;
        return this;
    }
}
