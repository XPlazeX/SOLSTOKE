using UnityEngine;

public class PlaneAI : EnemyAIRoot
{
    [Range(0, 1f)][SerializeField] private float _upperBorderPercent;
    [Range(0, 1f)][SerializeField] private float _downBorderPercent;
    [Space()]
    [SerializeField] private float _timeToReloadTarget;

    private float _passedWay = 0f;
    private float _distance = 0f;
    private float _timer = 0f;

    protected override void Start() 
    {
        SetTarget();

        _passedWay = 0f;
        _distance = (_targetPosition - AiPosition).magnitude;
        _timer = _timeToReloadTarget;

        base.Start();
    }

    public override void StartMoving()
    {
        base.StartMoving();
        if (!_autoStart)
            Start();
    }

    private void SetTarget()
    {
        _targetPosition = Arena.GetRandomArenaPosition(_downBorderPercent, _upperBorderPercent, -ARENA_BORDERS_MOVING_OFFSET);
    }

    protected override Vector2 GetMoveDelta()
    {
        float currentMoving = _movingProgression.Evaluate(_passedWay / Mathf.Max(_distance, Mathf.Epsilon)) * Speed * Time.fixedDeltaTime * Mobility;
        _passedWay += currentMoving;

        _timer -= Time.fixedDeltaTime;

        if (_timer <= 0f)
        {
            SetTarget();
            _passedWay = 0f;
            _distance = (_targetPosition - AiPosition).magnitude;
            _timer = SceneStatics.MultiplyByChaos(_timeToReloadTarget / Mobility);
        }

        return (_targetPosition - AiPosition).normalized * currentMoving;
    }
}
