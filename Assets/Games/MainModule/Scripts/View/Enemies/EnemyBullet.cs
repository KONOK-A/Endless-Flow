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
        if (other.CompareTag("Player") && other.TryGetComponent<MagicTower>(out _))
        {
            Module.LoadController<TowerController>().ReduceTowerHp(_damage);
            Close();
        }
        else if (other.CompareTag("Magic") && other.TryGetComponent<MagicObject>(out var magicObject))
        {
            magicObject?.TakeDamage(_damage);
            Close();
        }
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
