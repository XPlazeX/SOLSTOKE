using UnityEngine;

public class DroneOppositionAI : OppositionAI
{
    [Space()]
    [SerializeField] private string _targetTag;

    protected override void Start()
    {
        // base.Start();
        StartMoving();
        _neverTargetToPlayer = true;
        _trueOffset = _offset;
    }

    public override void FindPlayer()
    {
        _player = GetNearestTransformWithTag(_targetTag);
    }

    protected override void RotateToPlayer()
    {
        if (_player == null)
        {
            FindPlayer();
            return;
        }

        Rigidbody2DMotion.MoveUp(_rb, SceneStatics.FlatVector(Vector3.RotateTowards(Rigidbody2DMotion.UpOf(_rb), (Rigidbody2DMotion.PositionOf(_player) - AiPosition), _rotationSpeed * Time.fixedDeltaTime * (Mathf.Abs(_startSpeed) > Mathf.Epsilon ? Speed / _startSpeed : 1f) * Mobility, 0f)));

        CorrectRotation();
    }

    private Transform GetNearestTransformWithTag(string targetTag)
    {
        GameObject[] allTargets = GameObject.FindGameObjectsWithTag(targetTag);
        Transform nearestTarget = null;
        float minDistance = 10000f;

        for (int i = 0; i < allTargets.Length; i++)
        {
            float distance = (Rigidbody2DMotion.PositionOf(allTargets[i].transform) - Rigidbody2DMotion.PositionOf(transform)).magnitude;
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestTarget = allTargets[i].transform;
            }
        }

        return nearestTarget;
    }
}
