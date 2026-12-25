using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAIRoot : MonoBehaviour
{
    public const float ARENA_BORDERS_MOVING_OFFSET = 3f;
    public const float level_borders_moving_offset = ARENA_BORDERS_MOVING_OFFSET;

    [Header("General")]
    [SerializeField] protected bool _autoStart = true;
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float inertionSurmount = 10f;
    [SerializeField] private float startSpeedBoost = 0f;
    [SerializeField] private float startSpeedBoostTime;
    [Tooltip("How fast current movement inertia rotates toward desired movement direction, degrees per second.")]
    [SerializeField] private float inertionRotateSpeed = 360f;
    [SerializeField] protected LookingOrientation _orientation = LookingOrientation.Fixed;
    [SerializeField] protected float _rotationSpeed = 2f;
    [SerializeField] protected AnimationCurve _movingProgression;
    [SerializeField] protected float _foresight;
    [SerializeField] private float _movementForesight = -15f;
    [Space()]
    [SerializeField] private bool stunnable = true;
    [Header("Floating")]
    [SerializeField] private float floatingAmplitude = 1f;
    [SerializeField] private float floatingFrequency = 0.01f; 
    [Header("External Acceleration")]
    [SerializeField] private float externalAccelerationDamping = 12f;
    [SerializeField] private float externalAccelerationStopThreshold = 0.05f;
    [Header("Crucible Behaviour")]
    [SerializeField] private bool fallIntoCrucible = true;
    [SerializeField, Min(0f)] private float fallSpeed = 1f;
    [SerializeField, Min(0f)] private float fallAcceleration = 5f;

    protected float _startSpeed;
    private float _localSpeedMultiplier = 1f;
    private float _speedBoost = 0f;
    private float _speedBoostTimer = 0f;
    private float _localMobility = 1f;
    private Vector3 _inertion = Vector3.zero;
    private Vector3 _floatingOffset = Vector3.zero;
    private Vector3 _aiPosition;
    private float _floatingPhase;
    private Vector2 _floatingDirectionA;
    private Vector2 _floatingDirectionB;
    private Vector2 _externalVelocity;
    private Vector2 _externalForceDirection;
    private float _externalForce;
    private float _externalForceTimer;
    private bool _isFallingIntoCrucible;
    private float _currentFallSpeed;

    protected Vector3 _targetPosition;
    protected Vector3 _bufferDirection;
    protected Transform _player;
    protected Rigidbody2D _rb;
    private DamageBody _damageBody;

    public Vector3 AiPosition => _aiPosition;
    public Vector3 FloatingOffset => _floatingOffset;
    public Vector3 RealPosition => _aiPosition + _floatingOffset;
    public Vector3 Inertion => _inertion;
    public float Speed => _speed + _speedBoost;
    public float Mobility => RR.Get(RuntimeStat.EnemyMobilityMultiplier) * _localMobility;
    public bool Active { get; private set; } = false;
    public bool Stunned { get; private set; } = false;
    public float MovementForesight => _movementForesight + RR.Get(RuntimeStat.EnemyForesightAddition);
    public bool ExternalAccelerationActive =>
        _externalForceTimer > 0f || _externalVelocity.sqrMagnitude > externalAccelerationStopThreshold * externalAccelerationStopThreshold;

    protected virtual void Awake()
    {
        _rb = Rigidbody2DMotion.Configure(this);
        _damageBody = GetComponent<DamageBody>();
        _startSpeed = _speed;
        _aiPosition = _rb.position;

        _floatingPhase = Random.Range(0f, Mathf.PI * 2f);

        float angleA = Random.Range(0f, Mathf.PI * 2f);
        float angleB = angleA + Mathf.PI * 0.5f;

        _floatingDirectionA = new Vector2(Mathf.Cos(angleA), Mathf.Sin(angleA));
        _floatingDirectionB = new Vector2(Mathf.Cos(angleB), Mathf.Sin(angleB));
    }

    private void OnEnable()
    {
        Rigidbody2DMotion.Synchronize(_rb);
        _speed = _startSpeed * Random.Range(0.9f, 1.15f);
        _speedBoostTimer = startSpeedBoostTime;
        _speedBoost = startSpeedBoost;
        _inertion = Vector3.zero;
        _bufferDirection = Vector3.zero;
        _isFallingIntoCrucible = false;
        _currentFallSpeed = 0f;
        ClearExternalAcceleration();
        UpdateFloatingOffset();
        _aiPosition = (Vector3)_rb.position - _floatingOffset;
        Stunned = stunnable && _damageBody != null && _damageBody.IsStunned;

        Player.PlayerChanged += FindPlayer;
        FindPlayer();

        if (stunnable && _damageBody != null)
        {
            _damageBody.Stunned += OnStunned;
            _damageBody.Unstunned += OnUnstunned;
        }
    }

    protected virtual void Start()
    {
        if (_autoStart)
            StartMoving();

    }

    protected virtual void FixedUpdate()
    {
        if (_speedBoostTimer > 0f)
        {
            _speedBoostTimer -= Time.fixedDeltaTime;

            if (_speedBoostTimer <= 0f)
            {
                _speedBoost = 0f;
            }
        }

        if (!Active)
        {
            return;
        }

        bool fallingIntoCrucible = TryStartFallingIntoCrucible();
        if (!fallingIntoCrucible)
            UpdateFloatingOffset();

        if (Stunned && !fallingIntoCrucible)
        {
            ClearExternalAcceleration();

            Vector2 stunMoveDelta = _bufferDirection * (1f - Time.fixedDeltaTime);
            ApplyMovement(stunMoveDelta);
            return;
        }

        if (_orientation == LookingOrientation.RotateToPlayer)
            RotateToPlayer();
        else if (_orientation == LookingOrientation.RotateToTarget)
            RotateToTarget();

        if (fallingIntoCrucible)
        {
            _currentFallSpeed += Mathf.Max(0f, fallAcceleration) * Time.fixedDeltaTime;
            Vector2 nextPosition = Vector2.MoveTowards(
                _aiPosition,
                Crucible.Position,
                _currentFallSpeed * Time.fixedDeltaTime);
            ApplyMoveDelta(nextPosition - (Vector2)_aiPosition);
            return;
        }

        if (TryApplyExternalAcceleration())
        {
            return;
        }

        Vector2 moveDelta = Mobility > 0f ? GetMoveDelta() : Vector2.zero;
        ApplyMovement(moveDelta);
    }

    private bool TryStartFallingIntoCrucible()
    {
        if (!fallIntoCrucible || Crucible.Transform == null)
            return false;

        if (_isFallingIntoCrucible)
            return true;

        float radius = Mathf.Max(0f, Crucible.EnemyFallRadius);
        if ((_rb.position - (Vector2)Crucible.Position).sqrMagnitude > radius * radius)
            return false;

        _isFallingIntoCrucible = true;
        _currentFallSpeed = Mathf.Max(0f, fallSpeed);
        _aiPosition = _rb.position;
        _floatingOffset = Vector3.zero;
        _inertion = Vector3.zero;
        _bufferDirection = Vector3.zero;
        _rb.velocity = Vector2.zero;
        ClearExternalAcceleration();
        return true;
    }

    protected virtual Vector2 GetMoveDelta() // Основной метод наследования движения
    {
        return Vector2.zero;
    }

    protected virtual void ApplyMovement(Vector2 moveDelta) // fixed
    {
        Vector2 finalMoveDelta = UpdateInertionTowards(moveDelta);

        ApplyMoveDelta(finalMoveDelta);
    }

    public bool Accelerate(
        Vector2 direction,
        float force,
        float _duration,
        bool resetCurrentAcceleration = true,
        bool resetInertion = false)
    {
        if (Stunned || _isFallingIntoCrucible)
            return false;

        if (!Active)
            return false;

        if (direction.sqrMagnitude <= 0.0001f)
            return false;

        direction.Normalize();

        if (resetCurrentAcceleration)
            _externalVelocity = Vector2.zero;

        if (resetInertion)
            _inertion = Vector3.zero;

        _externalForceDirection = direction;
        _externalForce = Mathf.Max(0f, force);
        _externalForceTimer = Mathf.Max(0f, _duration);

        return true;
    }

    public void ClearExternalAcceleration()
    {
        _externalVelocity = Vector2.zero;
        _externalForceDirection = Vector2.zero;
        _externalForce = 0f;
        _externalForceTimer = 0f;
    }

    private bool TryApplyExternalAcceleration()
    {
        float dt = Time.fixedDeltaTime;

        if (_externalForceTimer > 0f)
        {
            _externalForceTimer -= dt;
            _externalVelocity += _externalForceDirection * (_externalForce * dt);
        }
        else
        {
            _externalVelocity = Vector2.MoveTowards(
                _externalVelocity,
                Vector2.zero,
                externalAccelerationDamping * dt
            );
        }

        bool externalStillActive =
            _externalForceTimer > 0f ||
            _externalVelocity.sqrMagnitude > externalAccelerationStopThreshold * externalAccelerationStopThreshold;

        if (!externalStillActive)
        {
            _externalVelocity = Vector2.zero;
            _externalForceDirection = Vector2.zero;
            _externalForce = 0f;
            _externalForceTimer = 0f;

            // ВАЖНО:
            // _inertion не сбрасываем.
            // Она остаётся как текущая скорость движения и дальше плавно повернётся к GetMoveDelta().
            return false;
        }

        Vector2 targetMoveDelta = _externalVelocity * dt;
        Vector2 finalMoveDelta = UpdateInertionTowards(targetMoveDelta);

        ApplyMoveDelta(finalMoveDelta);

        return true;
    }

    public virtual void StartMoving() => Active = true;

    public virtual void StopMoving()
    {
        Active = false;
        if (_rb != null)
            _rb.velocity = Vector2.zero;
    }

    private void OnDisable()
    {
        Player.PlayerChanged -= FindPlayer;

        if (_damageBody != null)
        {
            _damageBody.Stunned -= OnStunned;
            _damageBody.Unstunned -= OnUnstunned;
        }
        if (_rb != null)
            _rb.velocity = Vector2.zero;
    }

    protected void RotateToTarget()
    {
        Rigidbody2DMotion.MoveUp(_rb, SceneStatics.FlatVector(
            Vector3.RotateTowards(
                Rigidbody2DMotion.UpOf(_rb),
                _targetPosition - RealPosition,
                _rotationSpeed * Time.fixedDeltaTime * (Mathf.Abs(_startSpeed) > Mathf.Epsilon ? Speed / _startSpeed : 1f) * Mobility,
                0f)));

        CorrectRotation();
    }

    protected virtual void RotateToPlayer()
    {
        if (_player == null)
            return;
        Rigidbody2DMotion.MoveUp(_rb, SceneStatics.FlatVector(
            Vector3.RotateTowards(
                Rigidbody2DMotion.UpOf(_rb),
                Player.GetPlayerPosition(_foresight + MovementForesight) - RealPosition,
                _rotationSpeed * Time.fixedDeltaTime * (Mathf.Abs(_startSpeed) > Mathf.Epsilon ? Speed / _startSpeed : 1f) * Mobility,
                0f)));

        CorrectRotation();
    }

    private void ApplyRealPosition()
    {
        _rb.MovePosition(RealPosition);
    }

    private void ApplyMoveDelta(Vector2 moveDelta)
    {
        if (moveDelta.sqrMagnitude > 0f)
        {
            _aiPosition += (Vector3)moveDelta;
            _bufferDirection = moveDelta;
        }

        ApplyRealPosition();
    }

    private Vector2 UpdateInertionTowards(Vector2 targetMoveDelta)
    {
        float dt = Time.fixedDeltaTime;

        Vector2 current = _inertion;
        float currentMagnitude = current.magnitude;
        float targetMagnitude = targetMoveDelta.magnitude;

        // Если почти стоим — просто начинаем движение в нужную сторону,
        // но magnitude всё равно набираем через inertionSurmount.
        if (currentMagnitude <= 0.0001f)
        {
            float newMagnitude = Mathf.MoveTowards(
                0f,
                targetMagnitude,
                inertionSurmount * dt
            );

            _inertion = targetMoveDelta.sqrMagnitude > 0.00000001f
                ? (Vector3)(targetMoveDelta.normalized * newMagnitude)
                : Vector3.zero;

            return _inertion;
        }

        // Если новая цель почти нулевая — тормозим без попытки повернуть вектор.
        if (targetMagnitude <= 0.0001f)
        {
            float newMagnitude = Mathf.MoveTowards(
                currentMagnitude,
                0f,
                inertionSurmount * dt
            );

            _inertion = current.normalized * newMagnitude;
            return _inertion;
        }

        Vector2 currentDirection = current.normalized;
        Vector2 targetDirection = targetMoveDelta.normalized;

        float maxRadiansDelta = inertionRotateSpeed * Mathf.Deg2Rad * dt;

        Vector2 newDirection = Vector3.RotateTowards(
            currentDirection,
            targetDirection,
            maxRadiansDelta,
            0f
        );

        float newMagnitude2 = Mathf.MoveTowards(
            currentMagnitude,
            targetMagnitude,
            inertionSurmount * dt
        );

        _inertion = newDirection.normalized * newMagnitude2;
        return _inertion;
    }

    private void UpdateFloatingOffset()
    {
        if (floatingAmplitude <= 0f || floatingFrequency <= 0f)
        {
            _floatingOffset = Vector3.zero;
            return;
        }

        float time = Time.time * floatingFrequency * Mathf.PI * 2f + _floatingPhase;

        Vector2 _offset =
            _floatingDirectionA * Mathf.Sin(time) +
            _floatingDirectionB * Mathf.Sin(time * 0.73f + 1.37f) * 0.5f;

        _offset *= floatingAmplitude;

        _floatingOffset = new Vector3(_offset.x, _offset.y, 0f);
    }

    protected virtual void CorrectRotation()
    {
        // MoveUp rotates only around Z, so no Transform correction is needed.
        // Keep this hook for AI subclasses.
    }

    public void LocalMultiplyMobility(float multiplier)
    {
        _localMobility *= multiplier;
    }

    public void Reload()
    {
        OnDisable();
        OnEnable();
    }

    private void OnStunned()
    {
        Stunned = true;
    }

    private void OnUnstunned()
    {
        Stunned = false;
    }

    protected float GetStepSpeed()
    {
        return Speed * Mobility * Time.fixedDeltaTime;
    }

    public virtual void FindPlayer() => _player = Player.PlayerTransform;

    protected enum LookingOrientation
    {
        Fixed,
        RotateToPlayer,
        RotateToTarget
    }
}
