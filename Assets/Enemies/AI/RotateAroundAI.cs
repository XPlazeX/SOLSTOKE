using UnityEngine;

public class RotateAroundAI : EnemyAIRoot
{
    [Header("This AI always use Lerp function to closing the Player (Moving Progression will not using)")]
    [SerializeField] private float _closingDistance;
    [SerializeField] private float _rotationAroundSpeedMultiplier = 1f;

    private Transform _emptyTarget;
    private float _rotationDirection = -1f;

    protected override void Start() 
    {
        _emptyTarget = new GameObject("Orbit Target").transform;
        _emptyTarget.position = Rigidbody2DMotion.PositionOf(_player) + Vector3.up * _closingDistance;
        _emptyTarget.SetParent(_player, true);
        
        if (Random.Range(0, 2) == 1)
            _rotationDirection = 1f;
        
        _rotationDirection = SceneStatics.MultiplyByChaos(_rotationDirection);

        base.Start();
    }

    protected override Vector2 GetMoveDelta()
    {
        if (_emptyTarget != null)
        {
            _emptyTarget.RotateAround(GetActualPlayerPosition(), Vector3.forward, Speed * _rotationAroundSpeedMultiplier * Time.fixedDeltaTime * _rotationDirection * Mobility);
            _targetPosition = Rigidbody2DMotion.PositionOf(_emptyTarget);
        }

        return Vector3.Lerp(AiPosition, _targetPosition, Speed * Time.fixedDeltaTime * Mobility) - AiPosition;
    }

    private void OnDestroy() {
        if (_emptyTarget != null)
            Destroy(_emptyTarget.gameObject);
    }

    protected Vector3 GetActualPlayerPosition()
    {
        return Player.GetPlayerPosition(_foresight + MovementForesight);
    }
}
