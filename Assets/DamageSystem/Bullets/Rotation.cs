using UnityEngine;

public class Rotation : MonoBehaviour
{
    [SerializeField] private bool randomStartRotation = false;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private bool _randomizeDirection = false;
    [SerializeField][Range(1f, 5f)] private float _randomizeSpeed = 1f;
    [Space()]
    [SerializeField] private bool _pingPongRotation;
    [SerializeField] private float _pingPongSpeed;

    private Rigidbody2D _rb;
    private float _targetRotationSpeed;
    private float _timer;

    private void Awake() => _rb = GetComponent<Rigidbody2D>();

    private void OnEnable() {
        
        if (randomStartRotation)
        {
            float angle = Random.Range(0, 360f);
            if (_rb != null)
                _rb.MoveRotation(_rb.rotation + angle);
            else
                transform.Rotate(0, 0, angle);
        }
    }

    public void Setup(float rotationSpeed, bool randomizeDirection = true)
    {
        _rotationSpeed = rotationSpeed;
        _randomizeDirection = randomizeDirection;
    }

    private void Start() {
        

        if (_randomizeDirection && Random.Range(0, 2) == 1)
            _rotationSpeed *= -1f;

        _rotationSpeed *= Random.Range(1f / _randomizeSpeed, _randomizeSpeed);

        _targetRotationSpeed = _rotationSpeed;
    }

    private void FixedUpdate() 
    {
        if (_rb != null)
            _rb.MoveRotation(_rb.rotation + _rotationSpeed * Time.fixedDeltaTime);
        else
            transform.Rotate(0, 0, _rotationSpeed * Time.fixedDeltaTime);

        if (_pingPongRotation)
        {
            _rotationSpeed = _targetRotationSpeed * Mathf.Sin(_timer);

            _timer += Time.deltaTime * _pingPongSpeed;
        }
    }
}
