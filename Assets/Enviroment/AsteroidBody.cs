using DamageSystem;
using UnityEngine;

[RequireComponent(typeof(DeathCaller))]
[RequireComponent(typeof(Rigidbody2D))]
public class AsteroidBody : DamageBody
{
    // [Tooltip("Если меньше 0, то не уничтожается через время")][SerializeField] protected float _lifetime = -1f;
    [Tooltip("По умолчанию скорость астероида делится на массу, чем больше масса - тем медленее астероид")]
    [SerializeField] private float mass = 1f;
    [SerializeField] private Vector2 _minMaxSpeed;
    // [SerializeField] private bool _explodeOnTimer;
    [SerializeField] private float deadZoneCheckTime = 0.5f;

    // private float _lifeTimer;
    private float _selectedSpeed;
    private float _deadZoneCheckTimer;
    private Vector3 _direction;
    private Rigidbody2D _rb;
    private GravityPlayer _gravity;

    public override bool RamReady => false;

    protected override void Awake() {
        base.Awake();
        OneShotProtection = false;
        _rb = Rigidbody2DMotion.Configure(this);
        _gravity = GetComponent<GravityPlayer>();
    }

    protected override void OnEnable() {
        base.OnEnable();
        Rigidbody2DMotion.Synchronize(_rb);
        // _lifeTimer = _lifetime;
        // _selectedSpeed = Random.Range(_minMaxSpeed.x, _minMaxSpeed.y);
        HitPoints = _startHP;
        //print($"asteroid HP : {HitPoints}");
    }

    public void SetMotion(Vector3 direction, float speed, bool affectMass = true)
    {
        _direction = direction;
        _selectedSpeed = speed / (affectMass ? mass : 1f);
    }

    private void FixedUpdate() {
        Vector2 movement = _direction * _selectedSpeed * Time.fixedDeltaTime;
        if (_gravity != null && _gravity.isActiveAndEnabled)
            movement += _gravity.GetMoveDelta(_rb.position);
        _rb.MovePosition(_rb.position + movement);

        _deadZoneCheckTimer -= Time.fixedDeltaTime;
        if (_deadZoneCheckTimer < 0f)
        {
            CheckDeadZone();
            _deadZoneCheckTimer = deadZoneCheckTime;
        }
    }

    private void CheckDeadZone()
    {
        if (Arena.IsPropsInDeadZone(transform.position))
        {
            Death(new DamageSystem.DamageBundle { damageTag = DamageSystem.DamageTag.DeadZone }, 0);
        }
    }

    protected override void Stun() { }

    private void OnTriggerEnter2D(Collider2D other) 
    {
        // if (_damageKey == DamageSystem.DamageKey.Enemy || other.GetComponent<Hover>() != null)
        //     return;

        // DamageBody damageBody = other.GetComponentInParent<DamageBody>();
        
        // if (damageBody == null)
        //     return;

        // if (damageBody.KeyDamage == DamageSystem.DamageKey.Enemy || damageBody.KeyDamage == DamageSystem.DamageKey.Everything)
        // {
        //     print("y");
        //     int otherHP = damageBody.HitPoints;
        //     damageBody.TakeDamage(HitPoints);
        //     TakeDamage(otherHP);
        // }
    }

    protected override void Death(DamageBundle sourceBundle, int overdmg)
    {
        base.Death(sourceBundle, overdmg);
        ModuleEventBus.RaiseObstacleDestroyed();
    }
}
