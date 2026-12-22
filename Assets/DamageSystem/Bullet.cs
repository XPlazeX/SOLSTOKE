using UnityEngine;
using DamageSystem;

[RequireComponent(typeof(_ExplosionBullet))]
[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : AttackObject
{
    public const float MAX_INERTION_ADDITIVE_SPEED_MULTIPLIER = 1.33f;
    public const float MIN_INERTION_ADDITIVE_SPEED_MULTIPLIER = 1f;
    public const int parryExplosionID = 11;

    public delegate void stateLife();
    public delegate void interaction(GameObject other);
    public event stateLife Deathed;
    public event stateLife Hitted;
    public event interaction Collided;
    public event System.Action<IDamagable> Killed;

    [SerializeField] private bool _otherDeathResource = false; // если истинно - подразумевается другой источник смерти, lifetime не применяется
    [SerializeField] private float _lifetime;
    [SerializeField] protected float _speed;
    [SerializeField] protected float _acceleration;
    [SerializeField] protected float _accelerationWaitTime = 0f;
    [SerializeField] protected bool _deccelerateBeforeAccelearating = false;
    [SerializeField] protected float _topDeccelearateSpeed = 0f;
    [SerializeField] private float _topAcceleratedSpeed;
    [Space()]
    [SerializeField] private int _piercingTargets = 0;
    [SerializeField] private bool _explodeOnTimer;
    public float Lifetime => _lifetime;
    public float Lifetimer => _lifeTimer;
    public float LifetimeLeftNormalized => _lifetime > 0f ? Mathf.Clamp01(_lifeTimer / _lifetime) : 0f;
    public bool ShouldExplodeOnTimer => _explodeOnTimer;

    public int Pierces
    {
        get { return _piercingTargets; }
        set { _piercingTargets = value; }
    }

    public float Acceleration
    {
        get { return _acceleration; }
        set { _acceleration = value; }
    }

    private TrailRenderer[] _trailRenderers;
    private ExplosionHandler _explosionHandler;
    private Rigidbody2D _rb;
    private StaticGravityApporaching _gravity;
    private OrbitalProjectile _orbit;

    private float _lifeTimer;
    private float _accelerationWaitTimer;
    private float _startSpeed;
    private float _startAcceleration;
    private float _curPierces = 0;
    protected bool _ignoreForce = false;
    private bool _deathed;

    protected virtual void Awake()
    {
        _trailRenderers = GetComponentsInChildren<TrailRenderer>(true);
        _rb = Rigidbody2DMotion.Configure(this);
        _gravity = GetComponent<StaticGravityApporaching>();
        _orbit = GetComponent<OrbitalProjectile>();

        if (!_otherDeathResource)
        {
            _explosionHandler = SceneStatics.CoresFinded ? SceneStatics.SceneCore.GetComponent<ExplosionHandler>() : null;
            if (_explosionHandler == null)
                SceneStatics.CoresLoaded += ResetState;
        }

        _startSpeed = _speed;
        _startAcceleration = _acceleration;

        _speed = _startSpeed;

    }

    private void OnDestroy()
    {
        SceneStatics.CoresLoaded -= ResetState;
    }

    private void FixedUpdate()
    {
        TickSpeed();
        TickMovement();

        if (_otherDeathResource || !IsInUse)
            return;

        TickLifetime();
    }

    private void TickSpeed()
    {
        _accelerationWaitTimer -= Time.fixedDeltaTime;
        if (Acceleration == 0) return;
        if (_accelerationWaitTimer > 0f)
        {
            if (_deccelerateBeforeAccelearating && _accelerationWaitTime > 0f)
            {
                _speed = Mathf.Lerp(_topDeccelearateSpeed, _startSpeed, _accelerationWaitTimer / _accelerationWaitTime);
            }
            else
            {
                return;
            }
        }

        if (_speed < _topAcceleratedSpeed)
        {
            _speed = Mathf.Clamp(_speed + Acceleration * Time.fixedDeltaTime, _speed, _topAcceleratedSpeed);
        }
        else if (_speed > _topAcceleratedSpeed)
        {
            _speed = Mathf.Clamp(_speed + Acceleration * Time.fixedDeltaTime, _topAcceleratedSpeed, _speed); // здесь в инспекторе отрицательное ускорение
        }
    }

    private void TickMovement()
    {
        Vector2 movement =
            ((Vector2)Rigidbody2DMotion.UpOf(_rb) * _speed + (_ignoreForce ? Vector2.zero : (Vector2)PlayerController.DefaultForce))
            * Time.fixedDeltaTime;

        Vector2 nextPosition = _rb.position + movement;
        if (_orbit != null && _orbit.isActiveAndEnabled && !_orbit.TryGetPosition(out nextPosition))
            return;
        if (_gravity != null && _gravity.isActiveAndEnabled)
            nextPosition += _gravity.GetMoveDelta(nextPosition);
        _rb.MovePosition(nextPosition);
    }

    private void TickLifetime()
    {
        _lifeTimer -= Time.fixedDeltaTime;
        if (_lifeTimer <= 0f)
            Death(!_explodeOnTimer);
    }

    public virtual void MultiplySpeedParams(float multiplier = 1f, Vector3 inertionFixedDelta = default(Vector3))
    {
        if (_speed == 0f)
            return;

        float inertionMultiplier = MIN_INERTION_ADDITIVE_SPEED_MULTIPLIER;

        if (inertionFixedDelta.sqrMagnitude > 0.000001f && Time.fixedDeltaTime > Mathf.Epsilon)
        {
            Vector3 inertionVelocity = inertionFixedDelta / Time.fixedDeltaTime;
            float forwardInertionSpeed = Mathf.Max(0f, Vector3.Dot(transform.up, inertionVelocity));
            float speedRatio = forwardInertionSpeed / Mathf.Abs(_speed);

            inertionMultiplier = Mathf.Clamp(
                MIN_INERTION_ADDITIVE_SPEED_MULTIPLIER + speedRatio,
                MIN_INERTION_ADDITIVE_SPEED_MULTIPLIER,
                MAX_INERTION_ADDITIVE_SPEED_MULTIPLIER
            );
        }

        _speed *= multiplier * inertionMultiplier;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<__IgnoreBulletsCollisions__>() != null || other.GetComponent<StaticParryingObject>() != null)
        {
            return;
        }
        
        IDamagable damagable = other.GetComponentInParent<IDamagable>();

        if (damagable == null || !InflictDamage(damagable, out bool killed))
            return;

        if (killed)
        {
            Killed?.Invoke(damagable);
        }
        Pierce(other.gameObject);
    }

    protected override void ResetState()
    {
        base.ResetState();
        Rigidbody2DMotion.Synchronize(_rb);
        _deathed = false;
        _lifeTimer = _lifetime;
        _accelerationWaitTimer = _accelerationWaitTime;

        if (KeyDamage == DamageKey.Enemy)
            _lifeTimer *= RR.Get(RuntimeStat.PlayerShotLifetimeMultiplier);

        _curPierces = Pierces + RR.GetInt(RuntimeStat.PiercesBoost, RR.RoundMode.Floor);
        _acceleration = _startAcceleration;

        if (KeyDamage == DamageKey.Enemy)
        {
            _speed = _startSpeed * RR.Get(RuntimeStat.PlayerShotSpeedMultiplier);
            _acceleration = _startAcceleration + RR.Get(RuntimeStat.FlatPlayerBulletAcceleration);
        }
        else
        {
            _speed = _startSpeed * RR.Get(RuntimeStat.EnemyBulletSpeedMultiplier);
        }
    }

    public virtual void Parrying()
    {
        if (_explosionHandler == null && SceneStatics.SceneCore != null)
            _explosionHandler = SceneStatics.SceneCore.GetComponent<ExplosionHandler>();

        _explosionHandler?.SpawnExplosion(transform.position, parryExplosionID);
        Death(true);
    }

    protected virtual void Death(bool silent = false)
    {
        if (_deathed)
            return;
        _deathed = true;
        if (!silent)
            Deathed?.Invoke();
        Release();
    }

    public virtual void DetonateImmediately()
    {
        Death();
    }

    public virtual void Pierce(GameObject gameObject, int times = 1)
    {
        _curPierces -= times;
        Hitted?.Invoke();
        Collided?.Invoke(gameObject);

        if (_curPierces < 0)
            Death();
    }

    public virtual void Pierce(int times = 1) => Pierce(null, times);

    protected override void OnDisable()
    {
        base.OnDisable();
        if (_trailRenderers == null)
            return;
        foreach (TrailRenderer trailRenderer in _trailRenderers)
        {
            if (trailRenderer != null)
                trailRenderer.Clear();
        }
    }
}
