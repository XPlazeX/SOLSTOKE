using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class StaticBulletMove : MonoBehaviour
{
    [SerializeField] protected float _speed;
    [SerializeField] protected float _acceleration;
    [SerializeField] private bool _accelerateToZero = false;
    [SerializeField] private bool _explodeOnTimer = false;
    [SerializeField] private _ExplosionBullet _explosionBullet;
    [SerializeField] private float _lifetime;

    private float _lifeTimer;
    private float _startSpeed;
    private float _startAcceleration;
    private Rigidbody2D _rb;
    private StaticGravityApporaching _gravity;

    private void Awake()
    {
        _rb = Rigidbody2DMotion.Configure(this);
        _gravity = GetComponent<StaticGravityApporaching>();
        _startSpeed = _speed;
        _startAcceleration = _acceleration;
    }

    private void OnEnable() 
    {
        Rigidbody2DMotion.Synchronize(_rb);
        _speed = _startSpeed;
        _acceleration = _startAcceleration;
        _lifeTimer = _lifetime;
    }

    private void FixedUpdate()
    {      
        if (!(_accelerateToZero && (Mathf.Abs(_speed) < 0.1f)))
            _speed += _acceleration * Time.fixedDeltaTime;

        Vector2 nextPosition = _rb.position + (Vector2)(transform.up * _speed + PlayerController.DefaultForce) * Time.fixedDeltaTime;
        if (_gravity != null && _gravity.isActiveAndEnabled)
            nextPosition += _gravity.GetMoveDelta(nextPosition);
        _rb.MovePosition(nextPosition);

        if (!_explodeOnTimer)
            return;

        _lifeTimer -= Time.fixedDeltaTime;
        if (_lifeTimer <= 0)
            Death();
    }

    protected virtual void Death()
    {
        if (_explodeOnTimer && _explosionBullet != null)
            _explosionBullet.SpawnExplosion();

        Destroy(gameObject);
    }
}
