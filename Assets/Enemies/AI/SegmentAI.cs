using UnityEngine;

[RequireComponent(typeof(DeathCaller))]
[RequireComponent(typeof(Rigidbody2D))]
public class SegmentAI : MonoBehaviour
{
    [SerializeField] private Transform _targetFollow;
    [SerializeField] private bool _destroyWithTarget = true;
    [SerializeField] private float _followSpeed;
    [SerializeField] private float _closingDistance;
    [SerializeField] private bool _rotateToTarget;
    [Space()]
    [SerializeField] private bool _offsetBinding;
    [SerializeField] private Vector3 _targetOffset;

    private Transform _target;
    private DeathCaller _deathCaller;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = Rigidbody2DMotion.Configure(this);
        _deathCaller = GetComponent<DeathCaller>();
    }

    private void OnEnable() => Rigidbody2DMotion.Synchronize(_rb);

    private void Start() {
        BindTarget(_targetFollow);
        transform.parent = null;
    }

    public void BindTarget(Transform newTarget)
    {
        _target = newTarget;
    }
    
    private void FixedUpdate() {
        if (_target == null)
        {
            Stop();
            return;
        }

        Vector2 position = _rb.position;
        Vector2 targetPosition = Rigidbody2DMotion.PositionOf(_target);
        Vector2 desiredPosition = _offsetBinding
            ? targetPosition + (Vector2)(_target.rotation * _targetOffset)
            : targetPosition + (position - targetPosition).normalized * _closingDistance;
        _rb.MovePosition(Vector2.Lerp(position, desiredPosition, _followSpeed * Time.fixedDeltaTime));

        if (_rotateToTarget)
            transform.up = targetPosition - position;
    }

    private void Stop()
    {
        if (_destroyWithTarget)
        {
            _deathCaller.DeathExplosion();
            Destroy(gameObject);
        }
    }
}
