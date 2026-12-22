using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class LeafAI : MonoBehaviour
{
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private Vector3 _targetLocalUp;

    private Transform _targetTransform;
    private Vector3 _targetOffset;
    private Rigidbody2D _rb;
    //private Vector3 _targetUp;

    private void Awake() => _rb = Rigidbody2DMotion.Configure(this);

    private void OnEnable() => Rigidbody2DMotion.Synchronize(_rb);

    private void Start() {
        _targetTransform = transform.parent;
        if (_targetTransform == null)
            return;
        _targetOffset = Rigidbody2DMotion.PositionOf(_targetTransform) - (Vector3)_rb.position;
        //_targetUp = -_targetOffset;

        //print(_targetUp);

        transform.SetParent(null);
    }

    private void FixedUpdate() {
        if (_targetTransform == null)
            return;
            
        _rb.MovePosition(Rigidbody2DMotion.PositionOf(_targetTransform) + (_targetTransform.rotation * _targetOffset));

        RotateToTarget();
    }

    private void RotateToTarget()
    {
        Rigidbody2DMotion.MoveUp(_rb, SceneStatics.FlatVector(Vector3.Lerp(Rigidbody2DMotion.UpOf(_rb), _targetTransform.rotation * _targetLocalUp, _rotationSpeed * Time.fixedDeltaTime)));

        CorrectRotation();
    }

    protected void CorrectRotation()
    {
        // MoveUp already limits the rotation to the 2D plane.
    }
}
