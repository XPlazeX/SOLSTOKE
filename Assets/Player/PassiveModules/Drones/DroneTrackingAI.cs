using UnityEngine;

public class DroneTrackingAI : TrackingAI
{
    [Space()]
    [SerializeField] private string _targetTag;
    [SerializeField] private bool _targetRefreshing = false;
    [SerializeField] private float _targetReload;

    private float _timerRefresh;

    protected override void Start()
    {
        // base.Start();
        StartMoving();
        _neverTargetToPlayer = true;
        _timerRefresh = _targetReload;
        // _trueOffset = _offset;
    }

    protected override Vector2 GetMoveDelta()
    {
        Vector2 moveDelta = base.GetMoveDelta();

        if (!_targetRefreshing)
            return moveDelta;
            
        _timerRefresh -= Time.fixedDeltaTime;

        if (_timerRefresh <= 0f)
        {
            _timerRefresh = _targetReload;
            FindPlayer();
        }
        return moveDelta;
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

    // protected override void CorrectRotation()
    // {
    //     if (_player == null)
    //         FindPlayer();
    // }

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
