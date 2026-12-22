using UnityEngine;

public class OnePointAI : EnemyAIRoot
{
    [Space()]
    [Range(0f, 40f)][SerializeField] private float _startAngleDeviation;
    [Tooltip("10 - это только самый краешек арены.")]
    [SerializeField] private float _jumpPower = 15f;
    [SerializeField] private bool _noSpreadJumpPower = false;

    private Vector3 _selectedDirection;
    private float _passedWay = 0f;

    protected override void Start() 
    {
        _selectedDirection = Quaternion.Euler(0, 0, Random.Range(-_startAngleDeviation, _startAngleDeviation)) * transform.up;
        if (!_noSpreadJumpPower)
            _jumpPower = SceneStatics.MultiplyByChaos(_jumpPower);
        _targetPosition = AiPosition + (_selectedDirection.normalized * _jumpPower);

        base.Start();
    }

    protected override Vector2 GetMoveDelta()
    {
        if ((_targetPosition - AiPosition).magnitude < 0.05f)
        {
            return Vector2.zero;
        }

        float currentMoving = _movingProgression.Evaluate(_passedWay / _jumpPower) * Speed * Time.fixedDeltaTime * Mobility;
        _passedWay += currentMoving;
        return Vector2.ClampMagnitude(_selectedDirection * currentMoving, (_targetPosition - AiPosition).magnitude);
    }
}
