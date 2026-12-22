using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class StaticGravityApporaching : MonoBehaviour
{
    public static float GravitationalConstant = 0.003f;

    [SerializeField] private float _gravityScale;
    [SerializeField] private string _targetTag;
    [SerializeField] private float _deadZone = 0.3f;
    [SerializeField] private float _deadZoneSpeed = 0.5f;
    [SerializeField] private float _dampen = 0.5f;
    [SerializeField] private bool _regularUpdateTarget;
    [SerializeField] private float _updateTime = 0.3f;

    private Transform _target;
    private float _updateTimer;
    private Rigidbody2D _rb;
    private Bullet _bullet;
    private StaticBulletMove _mover;

    private void Awake()
    {
        _rb = Rigidbody2DMotion.Configure(this);
        _bullet = GetComponent<Bullet>();
        _mover = GetComponent<StaticBulletMove>();
    }

    private void OnEnable()
    {
        _target = null;
        _updateTimer = 0f;
    }

    public Vector2 GetMoveDelta(Vector2 position)
    {
        if (_updateTimer <= 0f && !string.IsNullOrEmpty(_targetTag))
        {
            _target = GetNearestTransformWithTag(_targetTag);
            _updateTimer = _updateTime;
        }

        if (_regularUpdateTarget)
            _updateTimer -= Time.fixedDeltaTime;
        
        if (_target == null)
            return Vector2.zero;

        Vector2 direction = (Vector2)Rigidbody2DMotion.PositionOf(_target) - position;
        if (direction.sqrMagnitude <= Mathf.Epsilon)
            return Vector2.zero;
        if (direction.magnitude <= _deadZone)
            return direction * Mathf.Clamp01(_deadZoneSpeed * Time.fixedDeltaTime);

        Vector2 movement = direction.normalized * (GravitationalConstant * _gravityScale / direction.sqrMagnitude)
            * Mathf.Clamp01(_dampen) * Time.fixedDeltaTime;
        return _gravityScale > 0f ? Vector2.ClampMagnitude(movement, direction.magnitude) : movement;
    }

    private void FixedUpdate()
    {
        if ((_bullet != null && _bullet.isActiveAndEnabled) || (_mover != null && _mover.isActiveAndEnabled))
            return;
        _rb.MovePosition(_rb.position + GetMoveDelta(_rb.position));
    }

    private Transform GetNearestTransformWithTag(string targetTag)
    {
        GameObject[] allTargets = GameObject.FindGameObjectsWithTag(targetTag);
        Transform nearestTarget = null;
        float minDistance = 10000f;

        for (int i = 0; i < allTargets.Length; i++)
        {
            float distance = ((Vector2)Rigidbody2DMotion.PositionOf(allTargets[i].transform) - _rb.position).magnitude;
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestTarget = allTargets[i].transform;
            }
        }

        return nearestTarget;
    }
}
