using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class OrbitalProjectile : MonoBehaviour
{
    [SerializeField] private Transform _parent;
    [SerializeField] private float _rotationSpeed;

    private float _nextRotation;
    private Vector3 _startOrientation;
    private float _parentDistance;
    private Rigidbody2D _rb;
    private Bullet _bullet;
    private bool _initialized;

    private void Awake()
    {
        _rb = Rigidbody2DMotion.Configure(this);
        _bullet = GetComponent<Bullet>();
    }

    private void OnEnable()
    {
        _initialized = false;
        _nextRotation = 0f;
    }
    
    public void Initialize(Transform parent, float rotationSpeed)
    {
        _parent = parent;
        _rotationSpeed = rotationSpeed;
        _initialized = false;
        _nextRotation = 0f;
    }

    public bool TryGetPosition(out Vector2 position)
    {
        position = _rb.position;
        if (_parent == null)
        {
            Death();
            return false;
        }
        Vector2 center = Rigidbody2DMotion.PositionOf(_parent);
        if (!_initialized)
        {
            Rigidbody2DMotion.Synchronize(_rb);
            Vector2 offset = _rb.position - center;
            _parentDistance = offset.magnitude;
            _startOrientation = offset.normalized;
            transform.SetParent(null, true);
            _initialized = true;
        }

        _nextRotation += _rotationSpeed * Time.fixedDeltaTime;
        position = center + (Vector2)(Quaternion.Euler(0, 0, _nextRotation) * (_startOrientation * _parentDistance));
        return true;
    }

    private void FixedUpdate()
    {
        if (_bullet != null && _bullet.isActiveAndEnabled)
            return;
        if (TryGetPosition(out Vector2 position))
            _rb.MovePosition(position);
    }

    private void Death()
    {
        PooledObject pooled = GetComponent<PooledObject>();
        if (pooled != null)
            pooled.Release();
        else
            Destroy(gameObject);
    }
}
