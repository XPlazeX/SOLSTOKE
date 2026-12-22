using UnityEngine;

public class ToCruciblePlaneAI : EnemyAIRoot
{
    [Range(0, 1f)][SerializeField] private float startUpperBorderPercent;
    [SerializeField] private Vector2 minMaxStepRange = new Vector2(1f, 3f);
    [Space()]
    [SerializeField] private float timeToReloadStep = 3f;

    private float PassedWay => (AiPosition - _lastPosition).magnitude;
    private float _distance = 0f;
    private float _timer = 0f;
    private float _passedStepsDistance;
    private Vector3 _lastPosition;

    protected override void Start() 
    {
        SetTarget();

        _distance = (_targetPosition - AiPosition).magnitude;
        _timer = timeToReloadStep;

        base.Start();
    }

    public override void StartMoving()
    {
        _lastPosition = AiPosition;
        base.StartMoving();
        if (!_autoStart)
            Start();
    }

    private void SetTarget()
    {
        _lastPosition = AiPosition;
        _passedStepsDistance += Random.Range(minMaxStepRange.x, minMaxStepRange.y);

        _targetPosition = Arena.GetRandomArenaPosition(startUpperBorderPercent, startUpperBorderPercent, -ARENA_BORDERS_MOVING_OFFSET)
            + Vector3.down * _passedStepsDistance;

        if ((_targetPosition - Crucible.Position).magnitude <= Crucible.EnemyFallRadius
            || _targetPosition.y <= Crucible.Position.y)
        {
            _targetPosition = Crucible.Position;
        }
    }

    protected override Vector2 GetMoveDelta()
    {
        float currentMoving = _movingProgression.Evaluate(PassedWay / Mathf.Max(_distance, Mathf.Epsilon)) * Speed * Time.fixedDeltaTime * Mobility;

        _timer -= Time.fixedDeltaTime;

        if (_timer <= 0f)
        {
            SetTarget();
            _distance = (_targetPosition - AiPosition).magnitude;
            _timer = SceneStatics.MultiplyByChaos(timeToReloadStep / Mobility);
        }

        return (_targetPosition - AiPosition).normalized * currentMoving;
    }
}
