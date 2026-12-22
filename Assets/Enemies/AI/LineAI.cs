using UnityEngine;

public class LineAI : EnemyAIRoot
{
    [Header("Default orientation on camera size")]
    [SerializeField] private float _circleAroundPlayerSizeBoost;
    [SerializeField] private Vector2 _randomCircleSizeMultiplierBorders = Vector2.one;
    [SerializeField] private DeathCaller _callerOnSpawn;
    [SerializeField] private DeathCaller _callerOnDestroy;
    [SerializeField] private bool _handRunValue;
    [SerializeField] private float _run_Distance;

    private float CircleSize => Arena.Height + (_circleAroundPlayerSizeBoost / Mobility);
    private float _passedWay = 0f;
    private float _distance = 0f;

    protected override void Start() 
    {
        ReloadTarget();

        base.Start();
    }

    protected override Vector2 GetMoveDelta()
    {
        float currentMoving = _movingProgression.Evaluate(_passedWay / Mathf.Max(_distance, Mathf.Epsilon)) * Speed * Time.fixedDeltaTime * Mobility;
        _passedWay += currentMoving;

        if (_distance - _passedWay <= 0.1f)
        {
            ReloadTarget();
        }

        return (_targetPosition - AiPosition).normalized * currentMoving;
    }

    private void ReloadTarget()
    {
        Vector3 _startPosition = ((Vector3)Random.insideUnitCircle.normalized) * Random.Range(CircleSize * _randomCircleSizeMultiplierBorders.x, CircleSize * _randomCircleSizeMultiplierBorders.y);

        _targetPosition = new Vector3(-_startPosition.x, -_startPosition.y, 0f);

        Vector3 playerPosition = Rigidbody2DMotion.PositionOf(Player.PlayerTransform);
        _startPosition += playerPosition;
        _targetPosition += playerPosition;

        // if (_callerOnDestroy != null)
        //     _callerOnDestroy.DeathExplosion();

        // if (_callerOnSpawn != null)
        //     _callerOnSpawn.DeathExplosion();

        if (_handRunValue)
            _distance = SceneStatics.MultiplyByChaos(_run_Distance);
        else
            _distance = (_targetPosition - _startPosition).magnitude;

        _passedWay = 0f;
    }
}
