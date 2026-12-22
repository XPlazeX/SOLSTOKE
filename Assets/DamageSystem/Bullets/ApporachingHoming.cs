using UnityEngine;
using System.Collections;

public class ApporachingHoming : MonoBehaviour
{
    [SerializeField] private string _targetTag;
    [SerializeField] private Transform _rotatingTransform;
    [SerializeField] private float _powerHoming;

    private Transform _trackingTransform;
    private IEnumerator _homingCoroutine;

    private bool _workable;
    private float _homingMultiplier = 1f;
    private Rigidbody2D _rotatingBody;

    private void Awake()
    {
        if (_rotatingTransform != null)
            _rotatingBody = _rotatingTransform.GetComponent<Rigidbody2D>();
    }

    private void OnEnable() {
        _homingMultiplier = ShipStats.GetValue("HomingEfficiencyMultiplier");
        _workable = true;
    }

    private void OnDisable() {
        _workable = false;
    }


    private void OnTriggerEnter2D(Collider2D other) {
        if (!_workable)
            return;
            
        if (other.CompareTag(_targetTag))
        {
            _homingCoroutine = Homing(other.transform);
            StartCoroutine(_homingCoroutine);
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        if (!_workable)
            return;

        if (other.CompareTag(_targetTag) && _homingCoroutine != null)
        {
            StopCoroutine(_homingCoroutine);
        }
    }

    private IEnumerator Homing(Transform target)
    {
        while (target != null)
        {
            Vector3 up = _rotatingBody != null ? Rigidbody2DMotion.UpOf(_rotatingBody) : _rotatingTransform.up;
            Vector3 direction = Rigidbody2DMotion.PositionOf(target) - Rigidbody2DMotion.PositionOf(_rotatingTransform);
            Vector3 nextUp = SceneStatics.FlatVector(Vector3.RotateTowards(up, direction, _powerHoming * Time.fixedDeltaTime * _homingMultiplier, 0f));
            if (_rotatingBody != null)
                Rigidbody2DMotion.MoveUp(_rotatingBody, nextUp);
            else
                _rotatingTransform.up = nextUp;

            yield return new WaitForFixedUpdate();
        }
    }

}
