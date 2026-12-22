using UnityEngine;

public class WormAI : EnemyAIRoot
{
    [SerializeField] private bool _useInnerRotation = false;
    [SerializeField] private float _innerSpeedMultiplier = 1f;
    [SerializeField] private AnimationCurve _rotationSpeedProgression;
    [Header("This AI always use RotateToTarget _orientation")]
    [SerializeField] private float _phaseCycleTime;
    [SerializeField][Range(0, 1f)] private float _agressivePhasePercent;
    [SerializeField] private float _agressiveSpeedBoost;
    [Space()]
    [Range(0, 1f)][SerializeField] private float _upperBorderPercent;
    [Range(0, 1f)][SerializeField] private float _downBorderPercent;
    [Space()]
    [SerializeField] private float _timeToReloadTarget;

    private Vector3 _moveDirection;
    private bool _aggresive = false;
    private float _timer = 0f;
    private float _targetingTimer = 0f;
    private float _phaseTime = 0f;
    private float _normalRotationSpeed = 0f;

    public float AgressiveTimePercent
    {
        get {
            return _agressivePhasePercent;
        }
        set{
            _agressivePhasePercent = Mathf.Clamp01(value);
        }
    }

    protected override void Awake() 
    {
        base.Awake();
        _moveDirection = transform.up;
    }

    protected override void Start() 
    {
        _timer = SceneStatics.MultiplyByChaos(_phaseCycleTime * (1f - AgressiveTimePercent));
        SetTarget();
        
        if (_autoStart)
            StartMoving();
    }

    protected override Vector2 GetMoveDelta()
    {
        _timer -= Time.fixedDeltaTime;

        if (_timer < 0f)
        {
            _aggresive = !_aggresive;

            if (_aggresive)
            {
                _timer = SceneStatics.MultiplyByChaos(_phaseCycleTime * AgressiveTimePercent);
                _phaseTime = _timer;
                _normalRotationSpeed = _rotationSpeed * Mobility;
            } else {
                _timer = SceneStatics.MultiplyByChaos(_phaseCycleTime * (1f - AgressiveTimePercent));
                _rotationSpeed = _normalRotationSpeed;
                _targetingTimer = _timeToReloadTarget;
            }
        }

        if (!_aggresive)
        {
            RotateMoveDirection(_targetPosition);
            _targetingTimer -= Time.fixedDeltaTime;
            if (_targetingTimer <= 0)
            {
                SetTarget();
                _targetingTimer = SceneStatics.MultiplyByChaos(_timeToReloadTarget / Mobility);
            }
            return (_useInnerRotation ? _moveDirection : transform.up).normalized * Speed * Time.fixedDeltaTime * Mobility;
        } else {
            RotateMoveDirection(GetActualPlayerPosition());
            _targetPosition = GetActualPlayerPosition();
            float progress = _phaseTime > Mathf.Epsilon ? 1f - _timer / _phaseTime : 1f;
            _rotationSpeed = _normalRotationSpeed * _rotationSpeedProgression.Evaluate(progress);
            return (_useInnerRotation ? _moveDirection : transform.up).normalized * (Speed + _agressiveSpeedBoost) * Time.fixedDeltaTime * _movingProgression.Evaluate(progress) * Mobility;
        }
    }

    private void SetTarget()
    {
        _targetPosition = Arena.GetRandomArenaPosition(_downBorderPercent, _upperBorderPercent, -ARENA_BORDERS_MOVING_OFFSET);
    }

    private void RotateMoveDirection(Vector3 toPosition)
    {
        if (_player != null)
            _moveDirection = SceneStatics.FlatVector(Vector3.RotateTowards(_moveDirection, toPosition - AiPosition, _rotationSpeed * Time.fixedDeltaTime * (Speed) * _innerSpeedMultiplier * Mobility, 0f));
    }

    protected Vector3 GetActualPlayerPosition()
    {
        return Player.GetPlayerPosition(_foresight + MovementForesight);
    }
}
