using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerTargetMovement : MonoBehaviour
{
    [SerializeField] private Transform _targetTransform;
    [SerializeField] private float _lerpSpeed;
    [SerializeField] private bool _fearing;
    [SerializeField] private int _fearingDamage = 40;
    [SerializeField] private Vector2 _backDistanceMinMax;
    [SerializeField] private float _backXoffset;
    [SerializeField] private float _fearTime;

    private float _fearTimer;
    private Vector3 _fearPosition;
    private Rigidbody2D _rb;
    private Rigidbody2D _targetBody;

    private void Awake()
    {
        _rb = Rigidbody2DMotion.Configure(this);
    }

    private void Start() {
        PlayerController.ReplacePlayer(_targetTransform);
        _targetTransform.SetParent(null);
        _targetBody = _targetTransform.GetComponent<Rigidbody2D>();
    }

    private void OnEnable() {
        if (_fearing)
            PlayerShipData.TakeHealthDamage += OnHealthDamageTaken;
    }

    private void OnDisable() {
        if (_fearing)
            PlayerShipData.TakeHealthDamage -= OnHealthDamageTaken;
    }

    private void FixedUpdate() {
        if (!PlayerController.CanControl)
            return;

        if (_fearTimer <= 0)
        {
            Vector2 targetPosition = _targetBody != null ? _targetBody.position : (Vector2)_targetTransform.position;
            _rb.MovePosition(Vector2.Lerp(_rb.position, targetPosition, _lerpSpeed * Time.fixedDeltaTime));
        } 
        else
        {
            _fearTimer -= Time.fixedDeltaTime;
            _rb.MovePosition(Vector2.Lerp(_rb.position, _fearPosition, _lerpSpeed * Time.fixedDeltaTime * 1.5f));
        }
    }

    private void OnHealthDamageTaken(int value)
    {
        if (value >= _fearingDamage)
            Fear();
    }

    private void Fear()
    {
        _fearTimer = _fearTime;
        _fearPosition = (Vector3)_rb.position + new Vector3(Random.Range(-_backXoffset, _backXoffset), -Random.Range(_backDistanceMinMax.x, _backDistanceMinMax.y), 0);
    }
}
